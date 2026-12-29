'use strict';

const fs = require('node:fs');
const { randomBytes } = require('node:crypto');

// Her kurulum kendi parolalarını oluşturur. Var olan dosyanın üzerine yazma.
const ayarlar = fs.readFileSync('yerel.env.ornek', 'utf8')
  .replace(/=$/gm, () => '=' + randomBytes(18).toString('hex'));
fs.writeFileSync('.env', ayarlar, { flag: 'wx', mode: 0o600 });
console.log('Yerel ayarlar .env dosyasına yazıldı. Bu dosyayı paylaşmayın.');
