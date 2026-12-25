'use strict';

// Sadece mevcut kimlik doğrulama katmanından geçen istekler için.
module.exports = function profileHandler(pool, bcrypt) {
  return async function changeProfile(req, res) {
    const body = req.body ?? {};
    const allowed = ['username', 'email', 'currentPassword', 'newPassword'];
    const { currentPassword, newPassword } = body;
    if (Object.keys(body).some(k => !allowed.includes(k)) ||
        typeof body.username !== 'string' || typeof body.email !== 'string' ||
        typeof currentPassword !== 'string' || !currentPassword ||
        (newPassword !== undefined && (typeof newPassword !== 'string' ||
          newPassword.length < 8 || Buffer.byteLength(newPassword) > 72))) {
      return res.status(400).json({ error: 'Hesap bilgileri geçersiz.' });
    }
    const username = body.username.trim().toLowerCase();
    const email = body.email.trim().toLowerCase();
    if (!/^[a-z0-9_]{3,50}$/.test(username) || email.length > 255 ||
        !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
      return res.status(400).json({ error: 'Geçersiz kullanıcı adı veya e-posta.' });
    }

    const id = req.user.id;
    const version = req.authVersion;
    let db;
    try {
      const [[account]] = await pool.execute(
        'SELECT password_hash FROM users WHERE id = ? AND token_version = ? AND is_active = 1',
        [id, version]);
      if (!account) return res.status(403).json({ error: 'Yeniden giriş yapın.' });
      if (!await bcrypt.compare(currentPassword, account.password_hash)) {
        return res.status(401).json({ error: 'Mevcut şifre hatalı.' });
      }

      // Pahalı parola işlemlerinde satır kilidini açık tutma.
      const hash = newPassword === undefined ? account.password_hash : await bcrypt.hash(newPassword, 12);
      db = await pool.getConnection();
      await db.beginTransaction();
      const [result] = await db.execute(
        'UPDATE users SET username = ?, email = ?, password_hash = ?, token_version = token_version + 1 ' +
        'WHERE id = ? AND token_version = ? AND is_active = 1 AND username = ? AND email = ?',
        [username, email, hash, id, version, req.user.username, req.user.email]);
      if (result.affectedRows !== 1) {
        await db.rollback();
        return res.status(403).json({ error: 'Hesap değişti. Yeniden giriş yapın.' });
      }
      await db.execute('UPDATE password_resets SET used = 1 WHERE user_id = ? AND used = 0', [id]);
      await db.commit();
      return res.json({ updated: true });
    } catch (error) {
      if (db) await db.rollback().catch(() => {});
      if (error.code === 'ER_DUP_ENTRY') {
        return res.status(409).json({ error: 'Kullanıcı adı veya e-posta kullanımda.' });
      }
      return res.status(500).json({ error: 'Hesap güncellenemedi.' });
    } finally {
      if (db) db.release();
    }
  };
};
