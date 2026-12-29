'use strict';

const fs = require('node:fs');
const bcrypt = require('bcryptjs');
const havuz = require('./veritabani.cjs');

async function kur() {
  const sifre = process.env.SCR_ADMIN_PASSWORD;
  if (!sifre?.trim() || sifre.length < 8 || Buffer.byteLength(sifre) > 72)
    throw Error('Yönetici parolası geçersiz.');
  const db = havuz();
  const baglanti = await db.getConnection();
  try {
    const dosyalar = fs.readdirSync('database').filter(ad => /^\d{3}_.*\.sql$/.test(ad))
      .sort().map(ad => 'database/' + ad);
    dosyalar.push('site/yerel/hesaplar.sql', 'database/ornek/filo.sql');
    for (const dosya of dosyalar) {
      const sql = fs.readFileSync(dosya, 'utf8');
      for (const komut of sql.split(/;\s*(?:\r?\n|$)/)) {
        if (komut.trim()) await baglanti.query(komut);
      }
    }
    const [yoneticiler] = await baglanti.execute("SELECT id FROM users WHERE role='admin' LIMIT 1");
    if (!yoneticiler.length) {
      await baglanti.execute('INSERT INTO users (username,email,password_hash,role) VALUES (?,?,?,?)',
        ['yonetici', 'yonetici@example.test', await bcrypt.hash(sifre, 12), 'admin']);
      console.log('Yerel yönetici oluşturuldu. Kullanıcı adı yonetici.');
    }
    console.log('Yerel şema ve örnek filo hazır.');
  } finally {
    baglanti.release();
    await db.end();
  }
}

kur().catch(hata => {
  console.error('Kurulum başarısız. MySQL ve .env ayarlarını kontrol edin.', hata.code || '');
  process.exitCode = 1;
});
