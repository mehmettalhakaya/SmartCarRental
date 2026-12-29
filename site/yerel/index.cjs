'use strict';

const express = require('express');
const bcrypt = require('bcryptjs');
const { randomBytes } = require('node:crypto');
const havuz = require('./veritabani.cjs');
const profil = require('../smartcar-profile.cjs');
const yonetim = require('../smartcar-admin.cjs');
const kiralama = require('../rental/index.cjs');

function uygulama(db) {
  const app = express();
  const oturumlar = new Map();
  app.disable('x-powered-by');
  app.use((req, res, next) => {
    res.set('Cache-Control', 'no-store');
    if (!['localhost', '127.0.0.1'].includes(req.hostname)) return res.sendStatus(403);
    next();
  });
  app.use(express.json({ limit: '16kb' }));

  function oturumAc(res, hesap) {
    const { id, username, email, role, token_version } = hesap;
    const token = randomBytes(32).toString('hex');
    oturumlar.set(token, { id, versiyon: token_version });
    setTimeout(() => oturumlar.delete(token), 60 * 60 * 1000).unref();
    res.json({ token, user: { id, username, email, role } });
  }

  async function dogrula(req, res, next) {
    const eslesme = /^Bearer ([a-f0-9]{64})$/.exec(req.get('Authorization') || '');
    const kayit = eslesme && oturumlar.get(eslesme[1]);
    if (!kayit) return res.sendStatus(401);
    const [[hesap]] = await db.execute(
      'SELECT id, username, email, role FROM users WHERE id=? AND token_version=? AND is_active=1',
      [kayit.id, kayit.versiyon]);
    if (!hesap) return res.sendStatus(403);
    req.user = hesap;
    req.authVersion = kayit.versiyon;
    next();
  }

  app.post('/api/register', async (req, res) => {
    const { username, email, password } = req.body ?? {};
    if (typeof username !== 'string' || !/^[a-zA-Z0-9_]{3,50}$/.test(username.trim()) ||
        typeof email !== 'string' || email.trim().length > 255 || !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.trim()) ||
        typeof password !== 'string' || !password.trim() || password.length < 8 || Buffer.byteLength(password) > 72)
      return res.sendStatus(400);
    const ad = username.trim().toLowerCase();
    const posta = email.trim().toLowerCase();
    const hash = await bcrypt.hash(password, 12);
    const [sonuc] = await db.execute('INSERT INTO users (username,email,password_hash) VALUES (?,?,?)',
      [ad, posta, hash]);
    oturumAc(res.status(201), { id: sonuc.insertId, username: ad, email: posta, role: 'user', token_version: 0 });
  });

  app.post('/api/login', async (req, res) => {
    const { login, password } = req.body ?? {};
    if (typeof login !== 'string' || !login.trim() || typeof password !== 'string' ||
        !password || Buffer.byteLength(password) > 72) return res.sendStatus(400);
    const ad = login.trim().toLowerCase();
    const [[hesap]] = await db.execute(
      'SELECT id, username, email, password_hash, role, token_version FROM users ' +
      'WHERE (username=? OR email=?) AND is_active=1', [ad, ad]);
    if (!hesap || !await bcrypt.compare(password, hesap.password_hash)) return res.sendStatus(401);
    oturumAc(res, hesap);
  });

  app.get('/api/me', dogrula, (req, res) => res.json({ user: req.user }));
  app.patch('/api/me', dogrula, profil(db, bcrypt));
  app.post('/api/forgot-password', (req, res) => res.status(503).json({ code: 'mail_disabled' }));
  yonetim(app, db, dogrula, (req, res, next) =>
    req.user.role === 'admin' ? next() : res.sendStatus(403));
  kiralama(app, db, dogrula);
  app.use((hata, req, res, next) => {
    if (hata.code === 'ER_DUP_ENTRY') return res.sendStatus(409);
    if (hata.type === 'entity.parse.failed') return res.sendStatus(400);
    if (hata.type === 'entity.too.large') return res.sendStatus(413);
    res.sendStatus(500);
  });
  return app;
}

if (require.main === module) {
  const db = havuz();
  db.query('SELECT id FROM users LIMIT 1').then(() => {
    uygulama(db).listen(5138, '127.0.0.1', () =>
      console.log('Yerel API http://127.0.0.1:5138/api/ adresinde hazır. E-posta kapalı.'));
  }).catch(async hata => {
    console.error('Yerel MySQL bağlantısını ve npm run kur adımını kontrol edin.', hata.code);
    await db.end();
    process.exitCode = 1;
  });
}

module.exports = uygulama;
