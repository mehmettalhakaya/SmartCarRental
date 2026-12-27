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
};
