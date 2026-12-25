'use strict';

// Sadece eski sıfırlama iletisinin HTML alanını değiştirir.
module.exports = function integrateResetMail(source) {
  const marker = "subject: 'Şifre Sıfırlama — mtkaya.me',";
  const call = "      ...require('./smartcar-reset-mail.cjs')(user.username, resetUrl),";
  const parts = source.split(marker);
  if (parts.length !== 2) throw new Error('Tek bir sıfırlama iletisi bekleniyordu.');
  const end = parts[1].search(/\r?\n    \}\);/);
  const old = parts[1].slice(0, end).replace(/\r\n/g, '\n').trimStart();
  if (old === call.trimStart()) return source;
  const digest = require('node:crypto').createHash('sha256').update('      ' + old).digest('hex');
  if (end < 0 || digest !== 'db54abe7cb3cfd468d1b0944ae75ecb234024eb095a7fb389c4265230cd963df')
    throw new Error('E-posta şablonu farklı. Kaynak değiştirilmedi.');
  return parts[0] + marker + (parts[1].startsWith('\r\n') ? '\r\n' : '\n') + call + parts[1].slice(end);
};
