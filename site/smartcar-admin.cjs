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
  services: `SELECT id, ad, bedel FROM arac_kiralama.ek_hizmetler ORDER BY ad`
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

module.exports = function register(app, pool, authenticateToken, requireAdmin) {
  const guards = [authenticateToken, requireAdmin];
  for (const [name, sql] of Object.entries(queries)) {
    app.get(root + name, ...guards, handle(async (_, res) => {
      const [rows] = await pool.execute(sql);
      res.json(rows);
    }));
  }
};
