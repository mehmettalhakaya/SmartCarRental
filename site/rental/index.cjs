'use strict';

const root = '/api/rental/me';
const db = 'arac_kiralama.';
const tr = new Intl.DateTimeFormat('sv-SE', { timeZone: 'Europe/Istanbul' });
const today = () => tr.format(new Date());
const day = 86400000;
const validDate = s => typeof s === 'string' && /^\d{4}-\d{2}-\d{2}$/.test(s) &&
  Number.isFinite(Date.parse(s)) && new Date(s).toISOString().startsWith(s);
const validId = id => Number.isSafeInteger(id) && id > 0;

class Problem extends Error {
  constructor(status, code) { super(code); this.status = status; }
}
function check(ok, status = 400, code = 'invalid') {
  if (!ok) throw new Problem(status, code);
}
function dates({ alis, iade }) {
  check(validDate(alis) && validDate(iade) && alis >= today() && alis < iade, 400, 'dates');
  return (Date.parse(iade) - Date.parse(alis)) / day;
}
function customer(req, res, next) {
  res.set('Cache-Control', 'no-store');
  if (req.user?.role !== 'user' || !validId(req.user.id))
    return res.status(403).json({ code: 'forbidden' });
  next();
}
function route(action) {
  return async (req, res) => {
    try {
      const result = await action(req, req.user.id);
      res.status(req.method === 'POST' ? 201 : 200).json(result);
    } catch (err) {
      if (err instanceof Problem) return res.status(err.status).json({ code: err.message });
      res.status(500).json({ code: 'unavailable' });
    }
  };
}

async function transaction(pool, action) {
  const conn = await pool.getConnection();
  try {
    await conn.beginTransaction();
    const result = await action(conn);
    await conn.commit();
    return result;
  } catch (error) {
    await conn.rollback();
    throw error;
  } finally { conn.release(); }
}

// Tüm parasal karşılaştırmalar kuruş üzerinden yapılır.
function cents(amount) {
  const [lira, fraction = ''] = String(amount).split('.');
  return BigInt(lira) * 100n + BigInt(fraction.padEnd(2, '0'));
}

module.exports = function register(app, pool, authenticateToken) {
  const guards = [authenticateToken, customer];
  app.get(root + '/available', ...guards, route(async req => {
    dates(req.query);
    const { alis, iade } = req.query;
    const [araclar] = await pool.execute(`SELECT id,plaka,marka,model,gunluk_bedel AS gunlukBedel
      FROM ${db}araclar a WHERE NOT EXISTS (
        SELECT 1 FROM ${db}rezervasyonlar r WHERE r.arac_id=a.id AND r.iptal_zamani IS NULL
        AND r.baslangic < ? AND r.bitis > ?) ORDER BY gunluk_bedel,plaka`, [iade, alis]);
    const [hizmetler] = await pool.execute(`SELECT id,ad,bedel FROM ${db}ek_hizmetler ORDER BY ad`);
    return { araclar, hizmetler };
  }));

  app.post(root + '/bookings', ...guards, route(async (req, uid) => {
    const body = req.body || {};
    const days = dates(body);
    const { aracId, alis, iade, hizmetler, toplam } = body;
    check(validId(aracId) && Array.isArray(hizmetler) && hizmetler.every(validId) &&
      hizmetler.length === new Set(hizmetler).size && hizmetler.length <= 100 &&
      typeof toplam === 'number' && /^\d+(\.\d{1,2})?$/.test(String(toplam)));
    return transaction(pool, async conn => {
      const [[car]] = await conn.execute(`SELECT gunluk_bedel FROM ${db}araclar WHERE id=? FOR UPDATE`, [aracId]);
      check(car, 404, 'missing');
      const [busy] = await conn.execute(`SELECT id FROM ${db}rezervasyonlar WHERE arac_id=?
        AND iptal_zamani IS NULL AND baslangic < ? AND bitis > ? LIMIT 1 FOR UPDATE`, [aracId, iade, alis]);
      check(!busy.length, 409, 'busy');
      let extras = [];
      if (hizmetler.length) {
        const args = hizmetler.map(() => '?').join(',');
        [extras] = await conn.execute(`SELECT id,bedel FROM ${db}ek_hizmetler
          WHERE id IN (${args}) ORDER BY id FOR SHARE`, hizmetler);
      }
      const price = extras.reduce((sum, x) => sum + cents(x.bedel), cents(car.gunluk_bedel) * BigInt(days));
      check(extras.length === hizmetler.length && price === cents(toplam), 409, 'price');
      await conn.execute(`INSERT INTO ${db}musteriler(site_kullanici_id) VALUES (?)
        ON DUPLICATE KEY UPDATE site_kullanici_id=?`, [uid, uid]);
      const [result] = await conn.execute(`INSERT INTO ${db}rezervasyonlar
        (musteri_id,arac_id,baslangic,bitis,gunluk_bedel)
        SELECT id,?,?,?,? FROM ${db}musteriler WHERE site_kullanici_id=?`,
        [aracId, alis, iade, car.gunluk_bedel, uid]);
      for (const extra of extras)
        await conn.execute(`INSERT INTO ${db}rezervasyon_hizmetleri (rezervasyon_id,hizmet_id,bedel)
          VALUES (?,?,?)`, [result.insertId, extra.id, extra.bedel]);
      return { id: result.insertId };
    });
  }));

  app.get(root + '/bookings', ...guards, route(async (_, uid) => {
    const [rows] = await pool.execute(`SELECT r.id, a.plaka, CONCAT(a.marka,' ',a.model) AS arac,
      DATE_FORMAT(r.baslangic,'%Y-%m-%d') AS alis, DATE_FORMAT(r.bitis,'%Y-%m-%d') AS iade,
      DATEDIFF(r.bitis,r.baslangic)*r.gunluk_bedel + COALESCE(h.tutar,0) AS toplam,
      COALESCE(h.adlar,'—') AS hizmetler, COALESCE(k.adet,0) AS hasar,
      CASE WHEN r.iptal_zamani IS NOT NULL THEN 'İptal' WHEN r.bitis <= ? THEN 'Tamamlandı'
        WHEN r.baslangic > ? THEN 'Yaklaşan' ELSE 'Aktif' END AS durum
      FROM ${db}rezervasyonlar r JOIN ${db}musteriler m ON r.musteri_id=m.id
      JOIN ${db}araclar a ON r.arac_id=a.id
      LEFT JOIN (SELECT rh.rezervasyon_id,SUM(rh.bedel) AS tutar,
        GROUP_CONCAT(e.ad ORDER BY e.ad SEPARATOR ', ') AS adlar
        FROM ${db}rezervasyon_hizmetleri rh JOIN ${db}ek_hizmetler e ON e.id=rh.hizmet_id
        GROUP BY rh.rezervasyon_id) h ON h.rezervasyon_id=r.id
      LEFT JOIN (SELECT rezervasyon_id, COUNT(*) AS adet FROM ${db}kazalar
        GROUP BY rezervasyon_id) k ON k.rezervasyon_id=r.id
      WHERE m.site_kullanici_id=? ORDER BY r.id DESC`, [today(), today(), uid]);
    return rows;
  }));

  async function owned(conn, req, uid) {
    const id = Number(req.params.id);
    check(validId(id) && String(id) === req.params.id);
    const [[row]] = await conn.execute(`SELECT r.id, r.iptal_zamani,
      DATE_FORMAT(r.baslangic,'%Y-%m-%d') AS alis, DATE_FORMAT(r.bitis,'%Y-%m-%d') AS iade
      FROM ${db}rezervasyonlar r JOIN ${db}musteriler m ON m.id=r.musteri_id
      WHERE r.id=? AND m.site_kullanici_id=? FOR UPDATE OF r`, [id, uid]);
    check(row, 404, 'missing');
    check(!row.iptal_zamani, 409, 'cancelled');
    return row;
  }

  app.post(root + '/bookings/:id/cancel', ...guards, route((req, uid) =>
    transaction(pool, async conn => {
      const row = await owned(conn, req, uid);
      const [damage] = await conn.execute(`SELECT id FROM ${db}kazalar WHERE rezervasyon_id=? LIMIT 1`, [row.id]);
      check(today() <= row.alis && !damage.length, 409, 'cancel');
      await conn.execute(`UPDATE ${db}rezervasyonlar SET iptal_zamani=CURRENT_TIMESTAMP WHERE id=?`, [row.id]);
      return { id: row.id };
    })));

  const { parseReport, maxPhoto } = require('./photo.cjs');
  const raw = require('express').raw({ type: 'application/octet-stream', limit: maxPhoto + 16385, inflate: false });
  app.post(root + '/bookings/:id/damage', ...guards, (req, res, next) => {
    raw(req, res, err => err ? res.status(err.status === 413 ? 413 : 400).json({ code: 'photo' }) : next());
  }, route(async (req, uid) => {
    const report = await parseReport(req.body);
    check(report, 400, 'photo');
    return transaction(pool, async conn => {
      const row = await owned(conn, req, uid);
      const date = tr.format(report.time);
      check(date >= row.alis && date < row.iade && report.time.getTime() <= Date.now(), 400, 'time');
      const [event] = await conn.execute(`INSERT INTO ${db}kazalar
        (rezervasyon_id,olay_zamani_utc,aciklama) VALUES (?,?,?)`,
        [row.id, report.time.toISOString().slice(0,19).replace('T',' '), report.description]);
      await conn.execute(`INSERT INTO ${db}hasar_fotograflari(kaza_id,tur,icerik)
        VALUES (?,'image/jpeg',?)`, [event.insertId, report.photo]);
      return { id: event.insertId };
    });
  }));
};
