// Downloads free CC0 assets from polyhaven.com at 2K and checks every file against the site's own checksum.
// Usage: node tools/fetch-polyhaven.js <name> [<name> ...]   (textures and models at 2K, skies at 4K)
const fs = require('fs'), path = require('path'), crypto = require('crypto');
const out = path.join(__dirname, '..', 'Downloads_Fab', 'PolyHaven'), H = { headers: { 'User-Agent': 'asset-fetch/1.0' } };
const safe = p => { const f = path.resolve(p); if (!f.startsWith(path.resolve(out) + path.sep)) throw new Error('bad path ' + p); return f; };
async function save(f, file) {
  if (new URL(f.url).hostname !== 'dl.polyhaven.org') throw new Error('unexpected host ' + f.url);
  file = safe(file); const md5 = b => crypto.createHash('md5').update(b).digest('hex');
  if (fs.existsSync(file) && md5(fs.readFileSync(file)) === f.md5) return f.size;
  const r = await fetch(f.url, H); if (!r.ok) throw new Error(r.status + ' ' + f.url);
  const b = Buffer.from(await r.arrayBuffer()); if (md5(b) !== f.md5) throw new Error('checksum differs: ' + f.url);
  fs.mkdirSync(path.dirname(file), { recursive: true }); fs.writeFileSync(file, b); return b.length;
}
async function one(name) {
  if (!/^[a-z0-9_-]+$/i.test(name)) throw new Error('bad name');
  const files = await (await fetch('https://api.polyhaven.com/files/' + name, H)).json();
  const info = await (await fetch('https://api.polyhaven.com/info/' + name, H)).json(); let n = 0; const dir = path.join(out, name);
  if (files.hdri) { n += await save(files.hdri['4k'].hdr, path.join(dir, name + '.hdr')); }
  else if (files.fbx) { const m = files.fbx['2k'].fbx; n += await save(m, path.join(dir, name + '.fbx')); for (const [p, f] of Object.entries(m.include || {})) n += await save(f, path.join(dir, p)); }
  else for (const k of ['Diffuse', 'nor_gl', 'Rough', 'AO', 'Displacement', 'arm']) { const f = files[k]?.['2k']; if (f) { const x = f.jpg || f.png; n += await save(x, path.join(dir, k + path.extname(new URL(x.url).pathname))); } }
  console.log(name, (n / 1e6).toFixed(1) + ' MB', 'size mm', JSON.stringify(info.dimensions), 'by', Object.keys(info.authors || {}).join(', '));
}
Promise.all(process.argv.slice(2).map(one)).catch(e => { console.error('FAILED', e.message); process.exit(1); });
