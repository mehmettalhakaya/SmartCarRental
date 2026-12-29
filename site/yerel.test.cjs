'use strict';

const assert = require('node:assert/strict');
const test = require('node:test');
const { once } = require('node:events');
const { randomBytes } = require('node:crypto');
const uygulama = require('./yerel/index.cjs');

async function baslat(t, db) {
  const sunucu = uygulama(db).listen(0, '127.0.0.1');
  await once(sunucu, 'listening');
  t.after(() => sunucu.close());
  const adres = 'http://127.0.0.1:' + sunucu.address().port + '/api/';
  return (yol, veri, token) => fetch(adres + yol, {
    method: veri ? 'POST' : 'GET',
    headers: { 'Content-Type': 'application/json', Authorization: token ? 'Bearer ' + token : '' },
    body: JSON.stringify(veri)
  });
}

test('Yerel API oturumsuz isteği reddeder ve sıfırlama e-postası göndermez', async t => {
  const istek = await baslat(t, {});
  for (const yol of ['me', 'rental/admin/vehicles', 'rental/me/bookings'])
    assert.equal((await istek(yol)).status, 401);
  assert.equal((await istek('forgot-password', {login:'ornek'})).status, 503);
});

test('Geçersiz yerel kayıt veritabanına ulaşmaz', async t => {
  const istek = await baslat(t, {});
  const veri = {username:'deniz', email:'deniz@example.test', password:randomBytes(12).toString('hex')};
  for (const alan of [{username:'??'}, {email:'eksik'}, {password:' '}, {password:'ş'.repeat(37)}])
    assert.equal((await istek('register', {...veri, ...alan})).status, 400);
});

test('Yerel kayıtta rol yükseltilemez, şifre özeti dönmez ve eski oturum reddedilir', async t => {
  const kisi = {id: 14, username:'deniz', email:'deniz@example.test', role:'user'};
  const password = randomBytes(12).toString('hex');
  let versiyon = 0;
  let hash;
  const istek = await baslat(t, {
    async execute(sql, degerler) {
      if (sql.startsWith('INSERT INTO users')) {
        assert.doesNotMatch(sql, /role/);
        hash = degerler[2];
        return [{insertId:kisi.id}];
      }
      if (sql.includes('password_hash')) return [[{...kisi, password_hash:hash, token_version:versiyon}]];
      assert.match(sql, /token_version=\? AND is_active=1/);
      return [degerler[1] === versiyon ? [kisi] : []];
    }
  });
  const kayit = await istek('register', {username:kisi.username, email:kisi.email, password, role:'admin'});
  assert.equal(kayit.status, 201);
  assert.deepEqual((await kayit.json()).user, kisi);
  assert.notEqual(hash, password);
  const giris = await istek('login', {login:kisi.email, password});
  assert.equal(giris.status, 200);
  assert.equal(giris.headers.get('cache-control'), 'no-store');
  const {token, user} = await giris.json();
  assert.deepEqual(user, kisi);
  assert.equal((await istek('me', undefined, token)).status, 200);
  assert.equal((await istek('rental/admin/vehicles', undefined, token)).status, 403);
  versiyon++;
  assert.equal((await istek('me', undefined, token)).status, 403);
});
