'use strict';
const test = require('node:test');
const assert = require('node:assert/strict');
const handler = require('./smartcar-profile.cjs');

async function simulate(changes = {}, failure = '') {
  const events = [];
  const db = {
    beginTransaction: async () => events.push('begin'),
    commit: async () => events.push('commit'),
    rollback: async () => events.push('rollback'),
    release: () => events.push('release'),
    async execute(sql, params) {
      if (sql.startsWith('UPDATE users')) {
        assert.deepEqual(params.slice(3), [7, 3, 'once', 'once@example.org']);
        if (failure === 'duplicate') throw Object.assign(new Error(), {code:'ER_DUP_ENTRY'});
        events.push(params.slice(0, 3));
        return [{affectedRows: failure === 'stale' ? 0 : 1}];
      }
      assert.match(sql, /^UPDATE password_resets/);
      assert.deepEqual(params, [7]);
      if (failure === 'reset') throw new Error();
      events.push('invalidate');
    }
  };
  const pool = {
    async execute(sql, params) {
      assert.deepEqual(params, [7, 3]);
      return [[{password_hash: 'oldHash'}]];
    },
    getConnection: async () => db
  };
  const bcrypt = {compare: async p => p === 'valid', hash: async () => 'newHash'};
  const req = {
    user: {id: 7, username: 'once', email: 'once@example.org'}, authVersion: 3,
    body: {username: 'Yeni', email: 'Yeni@example.org', currentPassword: 'valid', ...changes}
  };
  const res = {
    code: 200, status(c) {this.code = c; return this;},
    json(value) {return {code: this.code, value, events};}
  };
  return handler(pool, bcrypt)(req, res);
}

for (const [field, value] of Object.entries({role:'admin', id:8, username:'-', email:'q',
  newPassword:'kısa', currentPassword:23})) {
  test('Geçersiz alan reddedilir ' + field, async () => {
    const r = await simulate({[field]:value});
    assert.equal(r.code, 400);
    assert.deepEqual(r.events, []);
  });
}
test('Yanlış şifre işlem başlatmaz', async () => {
  const r = await simulate({currentPassword:'wrong'});
  assert.equal(r.code, 401);
  assert.deepEqual(r.events, []);
});
for (const [failure, code] of [['duplicate',409],['stale',403],['reset',500]]) {
  test('İşlem geri alınır ' + failure, async () => {
    const r = await simulate({}, failure);
    assert.equal(r.code, code);
    assert.deepEqual(r.events.slice(-2), ['rollback','release']);
  });
}
for (const [changes, hash] of [[{},'oldHash'],[{newPassword:'new value'},'newHash']]) {
  test('Kaydet ve eski bağlantıları kapat ' + hash, async () => {
    const r = await simulate(changes);
    assert.equal(r.code, 200);
    assert.deepEqual(r.value, {updated:true});
    assert.deepEqual(r.events, ['begin',['yeni','yeni@example.org',hash],'invalidate','commit','release']);
  });
}
