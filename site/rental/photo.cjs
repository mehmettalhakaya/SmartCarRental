'use strict';

const sharp = require('sharp');
const maxPhoto = 5 * 1024 * 1024;

// İlk satır UTF-8 JSON, sonraki baytlar tek bir fotoğraf.
async function parseReport(buffer) {
  if (!Buffer.isBuffer(buffer)) return null;
  const split = buffer.indexOf(10);
  if (split < 1 || split > 16384) return null;
  const bytes = buffer.subarray(split + 1);
  if (!bytes.length || bytes.length > maxPhoto) return null;
  try {
    const { aciklama, zaman } = JSON.parse(buffer.toString('utf8', 0, split));
    if (typeof aciklama !== 'string' || !aciklama.trim() || aciklama.trim().length > 2000 ||
        typeof zaman !== 'string' || !/^\d{4}-\d{2}-\d{2}T\d\d:\d\d:\d\dZ$/.test(zaman) ||
        new Date(zaman).toISOString() !== zaman.replace('Z', '.000Z')) return null;
    const image = sharp(bytes, { limitInputPixels: 25000000, failOn: 'warning' });
    const info = await image.metadata();
    if (!['jpeg', 'png'].includes(info.format) || info.pages > 1) return null;
    const photo = await image.rotate().resize({ width: 2048, height: 2048, fit: 'inside',
      withoutEnlargement: true }).flatten({ background: '#fff' }).jpeg({ quality: 88 }).toBuffer();
    if (photo.length > maxPhoto) return null;
    return { description: aciklama.trim(), time: new Date(zaman), photo };
  } catch { return null; }
}

module.exports = { parseReport, maxPhoto };
