// Downloads CC0 scans from polyhaven.com into Downloads_Fab/PolyHaven at 2K. Usage: node tools/polyhaven.js model:rock_09 surface:snow_02 card:fir_tree_01
// card = only the small texture files of a heavy model, without the model itself
const fs = require('fs'), path = require('path'), home = path.join(__dirname, '../Downloads_Fab/PolyHaven'), agent = { 'User-Agent': 'game-asset-fetch' };
async function save(url, to, size) {
  if (!url.startsWith('https://dl.polyhaven.org/')) throw new Error('unexpected address ' + url);
  if (fs.existsSync(to) && fs.statSync(to).size === size) return 0;
  fs.mkdirSync(path.dirname(to), { recursive: true });
  const r = await fetch(url, { headers: agent }); if (!r.ok) throw new Error(r.status + ' ' + url);
  fs.writeFileSync(to, Buffer.from(await r.arrayBuffer())); return size;
}
async function one(item) {
  const [kind, name] = item.split(':'), j = await (await fetch('https://api.polyhaven.com/files/' + name, { headers: agent })).json(); let bytes = 0;
  if (kind === 'surface') for (const map of ['Diffuse', 'nor_gl', 'arm', 'Displacement']) { const f = j[map]['2k'].jpg || j[map]['2k'].png; bytes += await save(f.url, path.join(home, name, map + path.extname(f.url)), f.size); }
  else {
    const f = j.fbx['2k'].fbx;
    if (kind === 'model') bytes += await save(f.url, path.join(home, name, name + '.fbx'), f.size);
    for (const [k, v] of Object.entries(f.include)) if (!/_disp_|_spec_/.test(k)) bytes += await save(v.url, path.join(home, name, 'textures', path.basename(k)), v.size);
  }
  console.log(`${name} ${(bytes / 1e6).toFixed(1)} MB`);
}
(async () => { const list = process.argv.slice(2); let next = 0; await Promise.all([0, 1, 2, 3].map(async () => { while (next < list.length) { const i = list[next++]; try { await one(i); } catch (e) { console.log('FAILED', i, e.message); } } })); })();
