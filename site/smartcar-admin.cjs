'use strict';

const root = '/api/rental/admin/';
const queries = {
  vehicles: `SELECT id, plaka, marka, model, gunluk_bedel AS gunlukBedel
    FROM arac_kiralama.araclar ORDER BY plaka`,
  customers: `SELECT u.id, u.username AS kullaniciAdi, u.email AS eposta,
           IF(u.is_active, 'Aktif', 'Pasif') AS durum,
           COUNT(r.id) AS rezervasyonSayisi
    FROM users u LEFT JOIN arac_kiralama.musteriler m ON m.site_kullanici_id=u.id
    LEFT JOIN arac_kiralama.rezervasyonlar r ON r.musteri_id=m.id
    WHERE u.role='user'
    GROUP BY u.id, u.username, u.email, u.is_active ORDER BY u.username`,
  services: `SELECT id, ad, bedel FROM arac_kiralama.ek_hizmetler ORDER BY ad`,
  reservations: `SELECT r.id, COALESCE(u.username, 'Silinmiş hesap') AS musteri, a.plaka,
           DATE_FORMAT(r.baslangic,'%Y-%m-%d') AS baslangic,
           DATE_FORMAT(r.bitis,'%Y-%m-%d') AS bitis,
           DATEDIFF(r.bitis, r.baslangic)*r.gunluk_bedel +
             COALESCE((SELECT SUM(h.bedel) FROM arac_kiralama.rezervasyon_hizmetleri h
                       WHERE h.rezervasyon_id=r.id),0) AS toplam,
           IF(r.iptal_zamani IS NULL, 'Onaylı', 'İptal') AS durum
    FROM arac_kiralama.rezervasyonlar r
    JOIN arac_kiralama.musteriler m ON m.id=r.musteri_id
    LEFT JOIN users u ON u.id=m.site_kullanici_id
    JOIN arac_kiralama.araclar a ON a.id=r.arac_id ORDER BY r.id DESC`,
  accidents: `SELECT k.id, r.id AS rezervasyonNo, a.plaka,
           COALESCE(u.username, 'Silinmiş hesap') AS musteri,
           DATE_FORMAT(k.olay_zamani_utc,'%Y-%m-%dT%H:%i:%sZ') AS zaman,
           k.aciklama, (SELECT COUNT(f.id) FROM arac_kiralama.hasar_fotograflari f
                        WHERE f.kaza_id=k.id) AS fotografSayisi
    FROM arac_kiralama.kazalar k
    JOIN arac_kiralama.rezervasyonlar r ON r.id=k.rezervasyon_id
    JOIN arac_kiralama.musteriler m ON m.id=r.musteri_id
    LEFT JOIN users u ON u.id=m.site_kullanici_id
    JOIN arac_kiralama.araclar a ON a.id=r.arac_id ORDER BY k.olay_zamani_utc DESC`
};

function handle(action) {
  return async (req, res) => {
    res.set('Cache-Control', 'no-store');
    try {
      await action(req, res);
    } catch (error) {
      if (error.code === 'ER_DUP_ENTRY') return res.status(409).json({ code: 'duplicate' });
      if (error.code === 'ER_ROW_IS_REFERENCED_2') return res.status(409).json({ code: 'linked' });
      res.status(500).json({ code: 'unavailable' });
    }
  };
}

function readId(value) {
  const id = Number(value);
  return Number.isSafeInteger(id) && id > 0 && String(id) === value ? id : null;
}

function vehicle(body) {
  const clean = v => typeof v === 'string' ? v.trim() : '';
  const plate = clean(body?.plaka).toUpperCase().replace(/ /g, '');
  const brand = clean(body?.marka);
  const model = clean(body?.model);
  const rate = body?.gunlukBedel;
  if (!/^[A-Z0-9]{2,15}$/.test(plate) || !brand || brand.length > 50 ||
      !model || model.length > 80 || /[\u0000-\u001f]/.test(brand + model) ||
      typeof rate !== 'number' || !/^\d{1,10}(\.\d{1,2})?$/.test(String(rate)) || rate <= 0)
    return null;
  return [plate, brand, model, rate.toFixed(2)];
}

function service(body) {
  const name = body?.ad;
  const price = body?.bedel;
  if (typeof name !== 'string' || /[\u0000-\u001f\u007f-\u009f]/.test(name)) return null;
  const trimmed = name.trim();
  if (!trimmed || [...trimmed].length > 100 || typeof price !== 'number' ||
      !/^\d{1,10}(\.\d{1,2})?$/.test(String(price))) return null;
  return [trimmed, price.toFixed(2)];
}

module.exports = function register(app, pool, authenticateToken, requireAdmin) {
  const guards = [authenticateToken, requireAdmin];
  for (const [name, sql] of Object.entries(queries)) {
    app.get(root + name, ...guards, handle(async (_, res) => {
      const [rows] = await pool.execute(sql);
      res.json(rows);
    }));
  }

  app.get(root + 'accidents/:id/photo', ...guards, handle(async (req, res) => {
    const id = readId(req.params.id);
    if (!id) return res.status(400).json({ code: 'invalid' });
    const [[photo]] = await pool.execute(
      'SELECT icerik FROM arac_kiralama.hasar_fotograflari WHERE kaza_id=? ORDER BY id ASC LIMIT 1', [id]);
    if (!photo) return res.status(404).json({ code: 'missing' });
    res.set('Content-Type', 'image/jpeg');
    res.set('X-Content-Type-Options', 'nosniff');
    res.send(photo.icerik);
  }));

  app.post(root + 'vehicles', ...guards, handle(async (req, res) => {
    const values = vehicle(req.body);
    if (!values) return res.status(400).json({ code: 'invalid' });
    const [row] = await pool.execute(
      'INSERT INTO arac_kiralama.araclar (plaka, marka, model, gunluk_bedel) VALUES (?, ?, ?, ?)', values);
    res.status(201).json({ id: row.insertId });
  }));

  function byId(action) {
    return handle(async (req, res) => {
      const id = readId(req.params.id);
      if (!id) return res.status(400).json({ code: 'invalid' });
      const result = await action(req, id);
      if (!result) return res.status(400).json({ code: 'invalid' });
      if (!result[0].affectedRows) return res.status(404).json({ code: 'missing' });
      res.json({ id });
    });
  }

  app.put(root + 'vehicles/:id', ...guards, byId((req, id) => {
    const values = vehicle(req.body);
    return values && pool.execute(
      'UPDATE arac_kiralama.araclar SET plaka=?, marka=?, model=?, gunluk_bedel=? WHERE id=?',
      [...values, id]);
  }));

  app.delete(root + 'vehicles/:id', ...guards, byId((_, id) =>
    pool.execute('DELETE FROM arac_kiralama.araclar WHERE id=?', [id])));

  app.post(root + 'services', ...guards, handle(async (req, res) => {
    const values = service(req.body);
    if (!values) return res.status(400).json({ code: 'invalid' });
    const [row] = await pool.execute(
      'INSERT INTO arac_kiralama.ek_hizmetler (ad, bedel) VALUES (?, ?)', values);
    res.status(201).json({ id: row.insertId });
  }));

  app.put(root + 'services/:id', ...guards, byId((req, id) => {
    const values = service(req.body);
    return values && pool.execute(
      'UPDATE arac_kiralama.ek_hizmetler SET ad=?, bedel=? WHERE id=?', [...values, id]);
  }));

  app.delete(root + 'services/:id', ...guards, byId((_, id) =>
    pool.execute('DELETE FROM arac_kiralama.ek_hizmetler WHERE id=?', [id])));
};
