'use strict';

// Yalnızca beklenen Express kaynak metnini dönüştürür. Sunucu ortamını okumaz.
module.exports = function integrate(source) {
  function change(before, after) {
    if (source.split(before).length !== 2) throw new Error('Site sürümü beklenenden farklı.');
    source = source.replace(before, () => after);
  }
  change('    req.user = {', '    req.authVersion = user.token_version;\n    req.user = {');
  const route = "app.get('/api/me', authenticateToken,";
  change(route,
    "app.patch('/api/me', authLimiter, authenticateToken, require('./smartcar-profile.cjs')(pool, bcrypt));\n\n" + route);
  change("from: 'mtkaya.me <admin@mtkaya.me>'", "from: 'mtkaya.me <noreply@mtkaya.me>'");
  // Sıfırlama isteği hazırlanırken profil değişirse eski adrese bağlantı gönderme.
  change('SELECT id, email, username FROM users WHERE (email = ? OR username = ?)',
    'SELECT id, email, username, token_version FROM users WHERE (email = ? OR username = ?)');
  change("await pool.execute(\n      'INSERT INTO password_resets (user_id, token, expires_at) VALUES (?, ?, ?)',\n      [user.id, tokenHash, expiresAt]\n    );",
    "const [created] = await pool.execute(\n" +
    "      'INSERT INTO password_resets (user_id, token, expires_at) SELECT id, ?, ? FROM users WHERE id = ? AND token_version = ? AND email = ? AND is_active = 1',\n" +
    "      [tokenHash, expiresAt, user.id, user.token_version, user.email]\n" +
    "    );\n    if (!created.affectedRows) return res.json({ message: 'Eğer bu hesap mevcutsa, e-posta adresine sıfırlama bağlantısı gönderildi.' });");
  return source;
};
