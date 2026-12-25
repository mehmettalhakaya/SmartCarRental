'use strict';
const test = require('node:test');
const assert = require('node:assert/strict');
const mail = require('./smartcar-reset-mail.cjs');
const integrate = require('./integrate-reset-mail.cjs');
const link = 'https://mtkaya.me/reset-password.html#token=ornek';

test('İki biçimde aynı tek kullanımlık bağlantı var', () => {
  const {html, text} = mail('Deniz', link);
  assert.deepEqual([...html.matchAll(/href="([^"]+)"/g)].map(m => m[1]), [link]);
  assert.equal(text.split(link).length, 2);
  for (const body of [html, text]) {
    assert.match(body, /Deniz/);
    assert.match(body, /1 saat/);
  }
  assert.doesNotMatch(html.match(/<img[^>]*>/)[0], /token/);
});

test('Kullanıcı adı HTML etiketine dönüşmez', () => {
  const {html} = mail('A&B <test>', link);
  assert.ok(html.includes('A&amp;B &lt;test&gt;'));
  assert.ok(!html.includes('<test>'));
});

test('Görsel kapalıyken de eylem ve güvenlik bilgisi metinde kalır', () => {
  const {html} = mail('Örnek', link);
  const metin = html.replace(/<[^>]+>/g, '');
  assert.match(metin, /Yeni şifre belirle/);
  assert.match(metin, /Şifreniz değişmez/);
  assert.match(metin, /Tek kullanımlık bağlantı/);
});

test('Beklenmeyen site sürümü üzerinde değişiklik yapmaz', () => {
  assert.throws(() => integrate(''));
  assert.throws(() => integrate("subject: 'Şifre Sıfırlama — mtkaya.me',\n      html: 'diğer',\n    });"));
});

const preview = require('./preview-reset-mail.cjs');
const source = "subject: 'Şifre Sıfırlama — mtkaya.me',\n      ...require('./smartcar-reset-mail.cjs')(user.username, resetUrl),";

test('Test konusu Türkçe karakterleri ve uzun çizgiyi korur', () => {
  const result = preview(source);
  assert.equal(result.subject, '[TEST] \u015eifre S\u0131f\u0131rlama \u2014 mtkaya.me');
  assert.doesNotMatch(result.html + result.text, /#token=/);
});

test('Bozuk veya belirsiz e-posta konusu gönderime hazırlanmaz', () => {
  assert.throws(() => preview(source.replace('Ş', '\ufffd')));
  assert.throws(() => preview(source + source));
  assert.throws(() => preview(''));
});
