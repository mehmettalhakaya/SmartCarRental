'use strict';

// Yalnızca boş ve geçici yerel MySQL örneğinde çalıştırılır.
const assert = require('node:assert/strict');
const express = require('express');
const mysql = require('mysql2/promise');
const sharp = require('sharp');
const register = require('../site/rental/index.cjs');
const registerAdmin = require('../site/smartcar-admin.cjs');
const fmt = new Intl.DateTimeFormat('sv-SE', {timeZone:'Europe/Istanbul'});
const date = offset => fmt.format(new Date(Date.now() + offset * 86400000));

function testPool() {
  if (process.argv.includes('--yerel')) return require('../site/yerel/veritabani.cjs')();
  if (!process.env.SCR_TEST_PORT || !process.env.SCR_TEST_PASSWORD) throw Error('Geçici yerel MySQL gerekli.');
  return mysql.createPool({host:'127.0.0.1', port:Number(process.env.SCR_TEST_PORT),
    user:'root', password:process.env.SCR_TEST_PASSWORD,
    database:'arac_kiralama', connectionLimit:5, allowPublicKeyRetrieval:true});
}

async function main() {
  const pool = testPool();
  const app = express();
  app.use(express.json());
  function testSession(req, res, next) {
    const id = Number(req.headers['x-test-user']);
    req.user = { id, role: id === 100 ? 'admin' : 'user' };
    next();
  }
  register(app, pool, testSession);
  registerAdmin(app, pool, testSession, (req, res, next) =>
    req.user.role === 'admin' ? next() : res.status(403).json({code:'forbidden'}));
  const server = app.listen(0,'127.0.0.1');
  await new Promise(resolve=>server.once('listening',resolve));
  async function request(uid, path, data) {
    const binary = Buffer.isBuffer(data);
    const res = await fetch('http://127.0.0.1:'+server.address().port+'/api/rental/me/'+path,{
      headers:{'X-Test-User':String(uid),'Content-Type':binary?'application/octet-stream':'application/json'},
      method:data?'POST':'GET', body:binary?data:JSON.stringify(data)
    });
    return { status:res.status, data:await res.json(), uid };
  }
  async function service(method, id, body, uid = 100) {
    const url = 'http://127.0.0.1:' + server.address().port + '/api/rental/admin/services';
    const res = await fetch(id ? url + '/' + id : url, {
      method, headers: {'X-Test-User':String(uid),'Content-Type':'application/json'},
      body: JSON.stringify(body)
    });
    return { status:res.status, data:await res.json() };
  }
  try {
    const [[counts]] = await pool.query('SELECT (SELECT COUNT(*) FROM musteriler) AS m, (SELECT COUNT(*) FROM rezervasyonlar) AS r');
    assert.equal(counts.m+counts.r,0,'Test için boş kiralama veritabanı gerekli');
    const path = 'available?alis='+date(0)+'&iade='+date(3);
    const initial = await request(101,path);
    assert.equal(initial.status,200);
    const {araclar,hizmetler} = initial.data;
    assert.equal(araclar.length,6);
    assert.equal(hizmetler.length,3);
    const sample = { ad:'Test hizmeti', bedel:0 };
    assert.equal((await service('POST', null, sample, 101)).status, 403);
    const added = await service('POST', null, sample);
    assert.equal(added.status, 201);
    const id = added.data.id;
    assert.ok(id > 0);
    assert.deepEqual(await service('POST', null, sample), {status:409, data:{code:'duplicate'}});
    assert.equal((await service('PUT', id, {ad:'Test güncel', bedel:123.45})).status, 200);
    const savedService = (await service('GET')).data.find(h => h.id === id);
    assert.equal(savedService.ad, 'Test güncel');
    assert.equal(Number(savedService.bedel), 123.45);
    assert.equal((await service('DELETE', id)).status, 200);
    assert.equal((await service('DELETE', id)).status, 404);
    const car = araclar[0], extra = hizmetler.slice(0,2);
    const amount = n=>Number(car.gunlukBedel)*n+extra.reduce((s,h)=>s+Number(h.bedel),0);
    const body = {aracId:car.id,alis:date(0),iade:date(3),toplam:amount(3),hizmetler:extra.map(h=>h.id)};
    assert.equal((await request(101,'bookings',{...body,toplam:1})).data.code,'price');
    assert.equal((await request(101,'bookings',{...body,iade:date(0)})).status,400);
    assert.equal((await request(101,'bookings',{...body,hizmetler:[1,1]})).status,400);
    const race = await Promise.all([101,102].map(uid=>request(uid,'bookings',body)));
    console.log('Concurrent',race.map(x=>x.status));
    assert.deepEqual(race.map(x=>x.status).sort(),[201,409]);
    const winner = race.find(x=>x.status===201), other = race.find(x=>x.status===409);
    const base = 'bookings/'+winner.data.id;
    const history = await request(winner.uid,'bookings');
    assert.equal(Number(history.data[0].toplam),body.toplam);
    const used = extra[0];
    assert.deepEqual(await service('DELETE', used.id), {status:409, data:{code:'linked'}});
    const oldPrice = Number(used.bedel);
    assert.equal((await service('PUT', used.id, {ad:'Güncellenen hizmet', bedel:oldPrice + 10})).status, 200);
    const changed = (await request(101,path)).data.hizmetler.find(h => h.id === used.id);
    assert.equal(changed.ad, 'Güncellenen hizmet');
    assert.equal(Number(changed.bedel), oldPrice + 10);
    const after = (await request(winner.uid,'bookings')).data[0];
    assert.ok(history.data[0].hizmetler.split(', ').includes(used.ad));
    assert.equal(after.hizmetler, history.data[0].hizmetler);
    assert.equal(Number(after.toplam), body.toplam);
    assert.equal((await service('PUT', used.id, {ad:used.ad, bedel:oldPrice})).status, 200);
    console.log('OK service CRUD, duplicate, linked, historical name, price change', oldPrice, '->', oldPrice + 10,
      'booking', history.data[0].toplam, '->', after.toplam);
    assert.equal((await request(other.uid,'bookings')).data.length,0);
    assert.equal((await request(other.uid,base+'/cancel',{})).status,404);
    assert.equal((await request(101,path)).data.araclar.length,5);
    const adjacent = await request(other.uid,'bookings',{...body,alis:date(3),iade:date(5),toplam:amount(2)});
    assert.equal(adjacent.status,201);
    assert.equal((await request(winner.uid,base+'/cancel',{})).status,201);
    assert.equal((await request(101,path)).data.araclar.length,6);
    const current = await request(other.uid,'bookings',body);
    assert.equal(current.status,201);
    const target = 'bookings/'+current.data.id+'/damage';
    const png = await sharp({create:{width:40,height:30,channels:3,background:'#4567ab'}}).png().toBuffer();
    const report = time=>Buffer.concat([Buffer.from(JSON.stringify({aciklama:'Ön kapı', zaman:time.toISOString().slice(0,19)+'Z'})+'\n'),png]);
    assert.equal((await request(other.uid,target,Buffer.from('abc'))).status,400);
    assert.equal((await request(winner.uid,target,report(new Date()))).status,404);
    assert.equal((await request(other.uid,target,report(new Date(Date.now()-86400000)))).status,400);
    const damage = await request(other.uid,target,report(new Date()));
    assert.equal(damage.status,201);
    assert.equal((await request(other.uid,'bookings/'+current.data.id+'/cancel',{})).status,409);
    const [[saved]] = await pool.query('SELECT icerik FROM hasar_fotograflari');
    assert.equal((await sharp(saved.icerik).metadata()).format,'jpeg');
    const second = await sharp(png).negate().jpeg().toBuffer();
    await pool.execute('INSERT INTO hasar_fotograflari(kaza_id,tur,icerik) VALUES (?,?,?)',
      [damage.data.id, 'image/jpeg', second]);
    const photos = 'http://127.0.0.1:' + server.address().port + '/api/rental/admin/accidents/';
    const photo = (id, uid = 100) => fetch(photos + id + '/photo', {headers: {'X-Test-User': String(uid)}});
    assert.equal((await photo(damage.data.id, other.uid)).status, 403);
    assert.equal((await photo('01')).status, 400);
    assert.equal((await photo(damage.data.id + 1)).status, 404);
    const result = await photo(damage.data.id);
    assert.equal(result.status, 200);
    assert.equal(result.headers.get('content-type'), 'image/jpeg');
    assert.equal(result.headers.get('cache-control'), 'no-store');
    assert.equal(result.headers.get('x-content-type-options'), 'nosniff');
    assert.deepEqual(Buffer.from(await result.arrayBuffer()), saved.icerik);
    console.log('OK first photo, JPEG headers, 200, 403, 400, 404');
    console.log('OK price, ownership, adjacent, cancellation, damage, JPEG');
  } finally { server.close(); await pool.end(); }
}
main().catch(e=>{console.error(e.message,e.stack);process.exitCode=1;});
