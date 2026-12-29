'use strict';

// Kurulu MySQL Windows hizmetinden bağımsız, yalnızca bu kopyaya ait örnek.
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync, spawn } = require('node:child_process');
const { SCR_ROOT_PASSWORD: root, SCR_DB_PASSWORD: parola } = process.env;
const bin = path.join(process.env.ProgramFiles, 'MySQL', 'MySQL Server 8.4', 'bin');
const mysqld = path.join(bin, 'mysqld.exe');
const dizin = path.resolve('.mysql-yerel');
const veri = path.join(dizin, 'data');
const hazir = path.join(dizin, 'kuruldu');
const ayarlar = ['--no-defaults', '--datadir=' + veri, '--bind-address=127.0.0.1',
  '--port=33078', '--mysqlx=OFF', '--skip-log-bin', '--console'];

if (!fs.existsSync(mysqld)) throw Error('MySQL Server 8.4 kurulum dizini bulunamadı.');
if (!fs.existsSync(veri)) {
  if (![root, parola].every(s => typeof s === 'string' && /^[a-f0-9]{36}$/.test(s)))
    throw Error('İlk kurulumda npm run ayar ile üretilen parolaları kullanın.');
  fs.mkdirSync(dizin, { recursive: true });
  const ilk = path.join(dizin, 'ilk.sql');
  fs.writeFileSync(ilk, [
    "ALTER USER 'root'@'localhost' IDENTIFIED BY '" + root + "';",
    "CREATE DATABASE arac_kiralama CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci;",
    "CREATE USER 'smartcar'@'127.0.0.1' IDENTIFIED BY '" + parola + "';",
    "GRANT ALL ON arac_kiralama.* TO 'smartcar'@'127.0.0.1';"
  ].join('\n') + '\n', { flag: 'wx', mode: 0o600 });
  try {
    execFileSync(mysqld, [...ayarlar, '--initialize-insecure', '--init-file=' + ilk],
      { windowsHide: true, stdio: 'inherit' });
    fs.writeFileSync(hazir, 'MySQL 8.4\n');
  } finally { fs.unlinkSync(ilk); }
}

if (!fs.existsSync(hazir)) throw Error('Yerel MySQL ilk kurulumu tamamlanmamış.');
const sunucu = spawn(mysqld, ayarlar, { windowsHide: true, stdio: 'inherit' });
sunucu.on('exit', kod => { process.exitCode = kod ?? 1; });
process.on('SIGINT', () => {
  if (sunucu.exitCode !== null) return;
  spawn(path.join(bin, 'mysqladmin.exe'), ['--no-defaults', '-h127.0.0.1', '-P33078', '-uroot', 'shutdown'],
    { windowsHide: true, env: { ...process.env, MYSQL_PWD: root } });
});
