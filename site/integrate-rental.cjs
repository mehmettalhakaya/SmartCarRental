'use strict';

module.exports = function integrate(source) {
  const anchor = "require('./smartcar-admin.cjs')(app, pool, authenticateToken, requireAdmin);";
  if (source.includes('rental/index.cjs') || source.split(anchor).length !== 2)
    throw new Error('Beklenmeyen site sürümü.');
  return source.replace(anchor, anchor + "\nrequire('./rental/index.cjs')(app, pool, authenticateToken);");
};
