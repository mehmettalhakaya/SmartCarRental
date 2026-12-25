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
  return source;
};
