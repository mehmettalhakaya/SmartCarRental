'use strict';
const test = require('node:test');
const assert = require('node:assert/strict');
const register = require('./smartcar-admin.cjs');
const integrate = require('./integrate-admin.cjs');

function setup(execute = () => { throw Error('Beklenmeyen sorgu'); }) {
  const routes = new Map();
  const app = {};
  const session = () => {};
  const admin = () => {};
  for (const method of ['get', 'post', 'put', 'delete']) {
    app[method] = (url, ...handlers) => {
      assert.equal(handlers[0], session);
      assert.equal(handlers[1], admin);
      assert.equal(handlers.length, 3);
      routes.set(method + ' ' + url, handlers[2]);
    };
  }
  register(app, { execute }, session, admin);
  return routes;
}

async function send(routes, method, body, id, resource = 'vehicles') {
  const path = '/api/rental/admin/' + resource + (id === undefined ? '' : '/:id');
  const res = {
    statusCode: 200,
    status(code) { this.statusCode = code; return this; },
    set(name, value) { assert.equal(name, 'Cache-Control'); assert.equal(value, 'no-store'); },
    json(value) { this.body = value; }
  };
  await routes.get(method + ' ' + path)({ body, params: { id } }, res);
  return res;
}

const car = { plaka: ' 34 abc 56 ', marka: ' Marka ', model: 'Model', gunlukBedel: 15.25 };

test('Beş liste ve altı değişiklik için önce oturum, sonra yönetici denetlenir', () => {
  const routes = setup();
  assert.equal(routes.size, 11);
  for (const name of ['vehicles', 'customers', 'reservations', 'accidents', 'services'])
    assert.ok(routes.has('get /api/rental/admin/' + name));
});

const service = { ad: '  Ek sürücü  ', bedel: 0 };
const requestService = (routes, method, body, id) => send(routes, method, body, id, 'services');

test('Ücretsiz hizmet eklenir, adı ve ücreti güncellenir, kullanılmadığında silinir', async () => {
  const calls = [];
  const routes = setup((sql, values) => {
    calls.push([sql, values]);
    return [{ insertId: 12, affectedRows: 1 }];
  });
  const added = await requestService(routes, 'post', service);
  assert.equal(added.statusCode, 201);
  assert.deepEqual(added.body, { id: 12 });
  const name = 'Ç'.repeat(100);
  const edited = await requestService(routes, 'put', { ad: name, bedel: 9999999999.99 }, '12');
  assert.equal(edited.statusCode, 200);
  assert.deepEqual(edited.body, { id: 12 });
  const deleted = await requestService(routes, 'delete', null, '12');
  assert.equal(deleted.statusCode, 200);
  assert.deepEqual(deleted.body, { id: 12 });
  assert.match(calls[0][0], /^INSERT INTO arac_kiralama\.ek_hizmetler .+VALUES \(\?, \?\)$/);
  assert.match(calls[1][0], /^UPDATE arac_kiralama\.ek_hizmetler SET ad=\?, bedel=\? WHERE id=\?$/);
  assert.match(calls[2][0], /^DELETE FROM arac_kiralama\.ek_hizmetler WHERE id=\?$/);
  assert.deepEqual(calls.map(c => c[1]), [['Ek sürücü', '0.00'], [name, '9999999999.99', 12], [12]]);
});

test('Geçersiz hizmet adı, bedeli ve kimliği SQL çalıştırmaz', async () => {
  let count = 0;
  const routes = setup(() => { count++; });
  const invalid = [
    null, {}, ...['', '  ', 3, null, 'x'.repeat(101), 'x\ny', '\tAd', 'Ad\u007f'].map(ad => ({ ...service, ad })),
    ...[-1, 0.001, 1e10, '10', null, NaN, Infinity].map(bedel => ({ ...service, bedel }))
  ];
  for (const body of invalid) {
    assert.equal((await requestService(routes, 'post', body)).statusCode, 400);
    assert.equal((await requestService(routes, 'put', body, '1')).statusCode, 400);
  }
  for (const id of ['0', '-1', '1.5', '01', '9007199254740993']) {
    assert.equal((await requestService(routes, 'put', service, id)).statusCode, 400);
    assert.equal((await requestService(routes, 'delete', null, id)).statusCode, 400);
  }
  assert.equal(count, 0);
});

test('Mükerrer ad ve rezervasyonda kullanılan ek hizmet farklı 409 yanıtları verir', async () => {
  for (const method of ['post', 'put', 'delete']) {
    const used = method === 'delete';
    const code = used ? 'ER_ROW_IS_REFERENCED_2' : 'ER_DUP_ENTRY';
    const routes = setup(() => { throw Object.assign(Error('internal'), { code }); });
    const res = await requestService(routes, method, service, method === 'post' ? undefined : '5');
    assert.equal(res.statusCode, 409);
    assert.deepEqual(res.body, { code: used ? 'linked' : 'duplicate' });
  }
  const empty = setup(() => [{ affectedRows: 0 }]);
  for (const method of ['put', 'delete'])
    assert.equal((await requestService(empty, method, service, '5')).statusCode, 404);
});

test('Express bağlantısı yalnızca beklenen sürüme ve bir kez uygulanır', () => {
  const code = integrate("app.get('/api/admin/users', authenticateToken, requireAdmin, list);");
  assert.match(code, /smartcar-admin/);
  assert.throws(() => integrate(code));
  assert.throws(() => integrate(''));
});

test('Geçersiz plakalar, ücretler ve kimlikler SQL çalıştırmaz', async () => {
  let count = 0;
  const routes = setup(() => { count++; });
  for (const data of [{}, { ...car, plaka: '???' }, { ...car, marka: ' ' },
      { ...car, model: 'x'.repeat(81) }, ...[0, -1, 0.001, 1e10, '12'].map(gunlukBedel => ({ ...car, gunlukBedel }))])
    assert.equal((await send(routes, 'post', data)).statusCode, 400);
  for (const id of ['0', '1.0', '1x', '-5', '9007199254740993'])
    assert.equal((await send(routes, 'delete', null, id)).statusCode, 400);
  assert.equal(count, 0);
});

test('Araç verileri ayrı parametrelerle gider ve kimlik doğrulanır', async () => {
  const calls = [];
  const routes = setup((sql, values) => {
    calls.push(values);
    return [{ insertId: 7, affectedRows: 1 }];
  });
  assert.equal((await send(routes, 'post', car)).statusCode, 201);
  assert.deepEqual((await send(routes, 'put', car, '7')).body, { id: 7 });
  assert.equal((await send(routes, 'delete', null, '7')).statusCode, 200);
  const values = ['34ABC56', 'Marka', 'Model', '15.25'];
  assert.deepEqual(calls, [values, [...values, 7], [7]]);
});

test('Bağlı araç, mükerrer plaka, eksik kayıt ve beklenmeyen hata ayrılır', async () => {
  for (const [code, status, message] of [
    ['ER_DUP_ENTRY', 409, 'duplicate'], ['ER_ROW_IS_REFERENCED_2', 409, 'linked'],
    ['UNKNOWN', 500, 'unavailable']
  ]) {
    const routes = setup(() => { throw Object.assign(Error('internal'), { code }); });
    const res = await send(routes, 'delete', null, '8');
    assert.equal(res.statusCode, status);
    assert.deepEqual(res.body, { code: message });
  }
  const empty = setup(() => [{ affectedRows: 0 }]);
  assert.equal((await send(empty, 'put', car, '8')).statusCode, 404);
});
