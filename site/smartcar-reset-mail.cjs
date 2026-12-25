'use strict';

function htmlEscape(value) {
  return String(value).replace(/[&<>"']/g, ch => ({
    '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;'
  })[ch]);
}

module.exports = function resetMail(username, resetUrl) {
  const name = htmlEscape(username);
  const href = htmlEscape(resetUrl);
  const text = `Merhaba ${username},

mtkaya.me hesabınız için bir şifre sıfırlama isteği aldık.

Yeni şifre belirlemek için bu bağlantıyı açın:
${resetUrl}

Bağlantı 1 saat geçerlidir ve yalnızca bir kez kullanılabilir.
Bu isteği siz yapmadıysanız e-postayı yok sayabilirsiniz. Şifreniz değişmez.`;

  const html = `<!doctype html>
<html lang="tr">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <meta name="x-apple-disable-message-reformatting">
  <title>Şifrenizi sıfırlayın – mtkaya.me</title>
  <style>
    table,td { mso-table-lspace:0pt; mso-table-rspace:0pt }
    @media only screen and (max-width:560px) {
      .frame { padding:16px 10px !important }
      .heading { padding:24px 0 25px 22px !important }
      .title { font-size:27px !important; line-height:31px !important; letter-spacing:-1px !important; margin-top:18px !important }
      .art { width:35% !important }
      .content { padding:26px 22px 24px !important }
      .notice { padding:20px 22px 22px !important }
      .meta { font-size:13px !important; line-height:20px !important }
      .brand { display:none !important }
    }
  </style>
</head>
<body style="margin:0;padding:0;background:#f2f4f1;font-family:Arial,Helvetica,sans-serif;-webkit-text-size-adjust:100%">
  <div style="display:none;font-size:1px;color:#f2f4f1;line-height:1px;max-height:0;max-width:0;opacity:0;overflow:hidden;mso-hide:all">Yeni şifrenizi belirleyin. Tek kullanımlık bağlantınız 1 saat geçerli.</div>
  <table role="presentation" width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#f2f4f1">
    <tr><td class="frame" align="center" style="padding:32px 16px">
      <!--[if mso]><table role="presentation" width="600" cellspacing="0" cellpadding="0"><tr><td><![endif]-->
      <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" bgcolor="#ffffff"
        style="width:100%;max-width:600px;background:#ffffff;border-radius:20px;overflow:hidden;font-family:Arial,Helvetica,sans-serif">
        <tr><td bgcolor="#101211" style="border-radius:20px 20px 0 0">
          <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0">
            <tr>
              <td class="heading" align="left" valign="middle" style="padding:28px 0 32px 40px;color:#ffffff">
                <div style="font:700 33px/36px Georgia,'Times New Roman',serif;color:#ffffff;letter-spacing:-1.6px">mtk<span style="color:#c9f06b">.</span><span class="brand" style="font:normal 11px/15px Arial,Helvetica,sans-serif;letter-spacing:1.6px;color:#c5ccc6;vertical-align:middle">&nbsp;&nbsp;&nbsp; HESAP GÜVENLİĞİ</span></div>
                <h1 class="title" style="font:700 35px/41px Arial,Helvetica,sans-serif;letter-spacing:-1.35px;margin:27px 0 0;color:#ffffff">Şifrenizi sıfırlayın</h1>
              </td>
              <td class="art" align="right" valign="middle" width="36%" style="width:36%;font-size:0;line-height:0">
                <img src="https://mtkaya.me/mtk-key.png" width="216" alt="" style="display:block;width:100%;height:auto;max-width:216px;border:0;border-radius:0 20px 0 0">
              </td>
            </tr>
          </table>
        </td></tr>
        <tr><td class="content" align="left" style="padding:32px 40px 30px">
          <p style="font-size:18px;line-height:26px;margin:0 0 10px;color:#171c19;overflow-wrap:anywhere;word-break:break-word">Merhaba <strong>${name}</strong>,</p>
          <p style="font-size:16px;line-height:25px;color:#444d49;margin:0 0 24px">Hesabınız için bir şifre sıfırlama isteği aldık.<br>Yeni şifrenizi bu bağlantıyla belirleyebilirsiniz.</p>
          <table role="presentation" border="0" cellpadding="0" cellspacing="0" width="100%">
            <tr><td align="center" bgcolor="#c9f06b" style="border-radius:12px;background:#c9f06b;mso-padding-alt:17px 12px">
              <a href="${href}" style="display:block;padding:17px 12px;color:#101610;font:700 16px/22px Arial,Helvetica,sans-serif;text-decoration:none;border-radius:12px">Yeni şifre belirle &nbsp;&nbsp;<span aria-hidden="true" style="font-size:20px;line-height:18px">&#8594;</span></a>
            </td></tr>
          </table>
          <p class="meta" style="text-align:center;font-size:14px;line-height:22px;margin:14px 0 0;color:#546059">Tek kullanımlık bağlantı <strong style="color:#222e26">1 saat</strong> geçerlidir.</p>
        </td></tr>
        <tr><td class="notice" bgcolor="#fafbf9" align="left" style="padding:22px 40px 25px;border-top:1px solid #e6eae4;border-radius:0 0 20px 20px">
          <p style="margin:0 0 4px;color:#242b27;font-size:15px;line-height:22px;font-weight:bold">İsteği siz yapmadınız mı?</p>
          <p style="margin:0;color:#545e58;font-size:14px;line-height:22px">Bu e-postayı yok sayabilirsiniz. Şifreniz değişmez.</p>
        </td></tr>
      </table>
      <!--[if mso]></td></tr></table><![endif]-->
      <p style="margin:20px 0 0;font:13px/20px Arial,Helvetica,sans-serif;color:#67726b">mtkaya.me &nbsp;·&nbsp; Otomatik hesap bildirimi</p>
    </td></tr>
  </table>
</body>
</html>`;
  return { html, text };
};
