'use strict';

const root = '/api/rental/admin/';
const queries = {
  vehicles: `SELECT id, plaka, marka, model, gunluk_bedel AS gunlukBedel
    FROM arac_kiralama.araclar ORDER BY plaka`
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
