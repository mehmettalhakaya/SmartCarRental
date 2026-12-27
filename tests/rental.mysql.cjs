'use strict';

// Yalnızca boş ve geçici yerel MySQL örneğinde çalıştırılır.
const assert = require('node:assert/strict');
const express = require('express');
const mysql = require('mysql2/promise');
const sharp = require('sharp');
const register = require('../site/rental/index.cjs');
const fmt = new Intl.DateTimeFormat('sv-SE', {timeZone:'Europe/Istanbul'});
const date = offset => fmt.format(new Date(Date.now() + offset * 86400000));

async function main() {
  if (!process.env.SCR_TEST_PORT || !process.env.SCR_TEST_PASSWORD) throw Error('Geçici yerel MySQL gerekli.');
  const pool = mysql.createPool({host:'127.0.0.1', port:Number(process.env.SCR_TEST_PORT),
    user:'root', password:process.env.SCR_TEST_PASSWORD, database:'arac_kiralama', connectionLimit:5});
  const app = express();
  app.use(express.json());
  register(app, pool, (req, res, next) => {
    req.user = {id:Number(req.headers['x-test-user']), role:'user'};
    next();
  });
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
  try {
    const [[counts]] = await pool.query('SELECT (SELECT COUNT(*) FROM musteriler) AS m, (SELECT COUNT(*) FROM rezervasyonlar) AS r');
    assert.equal(counts.m+counts.r,0,'Test için boş kiralama veritabanı gerekli');
    const path = 'available?alis='+date(0)+'&iade='+date(3);
    const initial = await request(101,path);
    assert.equal(initial.status,200);
    const {araclar,hizmetler} = initial.data;
    assert.equal(araclar.length,6);
    assert.equal(hizmetler.length,3);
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
    assert.equal((await request(other.uid,target,report(new Date()))).status,201);
    assert.equal((await request(other.uid,'bookings/'+current.data.id+'/cancel',{})).status,409);
    const [[saved]] = await pool.query('SELECT icerik FROM hasar_fotograflari');
    assert.equal((await sharp(saved.icerik).metadata()).format,'jpeg');
    console.log('OK price, ownership, adjacent, cancellation, damage, JPEG');
  } finally { server.close(); await pool.end(); }
}
main().catch(e=>{console.error(e.message,e.stack);process.exitCode=1;});
