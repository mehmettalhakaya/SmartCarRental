'use strict';
const render = require('./smartcar-reset-mail.cjs');

// Konuyu terminalden alma. Gönderim kodundaki UTF-8 başlığı aynen kullan.
module.exports = function previewResetMail(source) {
  const pattern = /subject:\s*'([^'\r\n]+)',\s*\.\.\.require\('\.\/smartcar-reset-mail\.cjs'\)/g;
  const matches = [...source.matchAll(pattern)];
  if (matches.length !== 1 || /[\u0000-\u001f\ufffd]/.test(matches[0][1]))
    throw new Error('Geçerli bir şifre sıfırlama başlığı bulunamadı.');

  return {
    subject: '[TEST] ' + matches[0][1],
    ...render('test', 'https://mtkaya.me/loginregister.html')
  };
};
