'use strict';

module.exports = function integrateAdmin(source) {
  const anchor = "app.get('/api/admin/users', authenticateToken, requireAdmin,";
  if (source.includes('smartcar-admin.cjs') || source.split(anchor).length !== 2)
    throw new Error('Site sürümünü kontrol edin.');
  const register = "require('./smartcar-admin.cjs')(app, pool, authenticateToken, requireAdmin);";
  return source.replace(anchor, register + '\n\n' + anchor);
};
