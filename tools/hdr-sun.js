// Finds the sun in a Radiance .hdr sky. Usage: node tools/hdr-sun.js <file.hdr>
const b = require('fs').readFileSync(process.argv[2]); let o = 0, line = '';
const next = () => { let s = ''; while (b[o] !== 10) s += String.fromCharCode(b[o++]); o++; return s; };
do line = next(); while (!/^-Y/.test(line));
const [, H, W] = line.match(/-Y (\d+) \+X (\d+)/).map(Number), px = new Float32Array(W * H);
const band = new Float64Array(H * 3), row = new Uint8Array(W * 4); let best = 0, bx = 0, by = 0;
for (let y = 0; y < H; y++) {
  if (b[o] !== 2 || b[o + 1] !== 2) throw new Error('old format'); o += 4;
  for (let c = 0; c < 4; c++) for (let x = 0; x < W;) { let n = b[o++]; if (n > 128) { n -= 128; row.fill(b[o++], c * W + x, c * W + x + n); x += n; } else { for (let i = 0; i < n; i++) row[c * W + x++] = b[o++]; } }
  for (let x = 0; x < W; x++) { const e = 2 ** (row[3 * W + x] - 136), l = (row[x] * .2126 + row[W + x] * .7152 + row[2 * W + x] * .0722) * e; if (l > best) { best = l; bx = x; by = y; } if (l < 20) for (let c = 0; c < 3; c++) band[y * 3 + c] += row[c * W + x] * e / W; }
}
console.log('size', W, H, 'brightest', best.toFixed(0), 'at', (bx / W).toFixed(4), (by / H).toFixed(4), 'height above horizon', (90 - by / H * 180).toFixed(1), 'degrees');
for (const deg of [80, 45, 20, 8, 2, -5, -30, -70]) { const y = Math.round((90 - deg) / 180 * H); console.log(deg, [0, 1, 2].map(c => band[Math.min(H - 1, y) * 3 + c].toFixed(2)).join(' ')); }
