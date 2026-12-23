// 픽셀 배경 생성기 공용 도구: 640x360 캔버스, 도형, 발광, 팔레트 축소, PNG 저장
import fs from 'node:fs';
import zlib from 'node:zlib';

export const W = 640, H = 360, SCALE = 3, COLORS = 112;
export const col = new Float32Array(W * H * 3), glow = new Float32Array(W * H * 3);
// 조명 종류(tag)와 순번(aux)을 픽셀에 남긴다. 앞 물체가 덮으면 같이 지워져 가림이 저절로 맞는다.
export const tag = new Uint8Array(W * H), aux = new Int16Array(W * H);
export const pen = { tag: 0, aux: 0, clip: null };
const cache = {};
export const C = h => cache[h] ??= [1, 3, 5].map(i => parseInt(h.slice(i, i + 2), 16));
export const mix = (a, b, t) => { a = Array.isArray(a) ? a : C(a); b = Array.isArray(b) ? b : C(b); return a.map((v, i) => v + (b[i] - v) * t); };
export const hash = (x, y) => { const s = Math.sin(x * 127.1 + y * 311.7) * 43758.5453; return s - Math.floor(s); };

// e: 발광 세기. 불투명한 픽셀이 덮으면 뒤쪽 발광은 지워진다.
export function px(x, y, c, e = 0) {
  x = Math.round(x); y = Math.round(y);
  if (x < 0 || y < 0 || x >= W || y >= H || (pen.clip && (y < pen.clip[0] || y > pen.clip[1]))) return;
  const a = Array.isArray(c) ? c : C(c), i = (y * W + x) * 3;
  for (let k = 0; k < 3; k++) { col[i + k] = a[k]; glow[i + k] = a[k] * e; }
  tag[i / 3] = pen.tag; aux[i / 3] = pen.aux;
}
export function dark(x, y, f) {
  x = Math.round(x); y = Math.round(y);
  if (x < 0 || y < 0 || x >= W || y >= H) return;
  const i = (y * W + x) * 3;
  for (let k = 0; k < 3; k++) { col[i + k] *= f; glow[i + k] *= f; }
}
export const rect = (x, y, w, h, c, e) => { for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) px(x + i, y + j, c, e); };
export const frame = (x, y, w, h, c, e) => { rect(x, y, w, 1, c, e); rect(x, y + h - 1, w, 1, c, e); rect(x, y, 1, h, c, e); rect(x + w - 1, y, 1, h, c, e); };
export function line(x0, y0, x1, y1, c, e) {
  const n = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0), 1);
  for (let i = 0; i <= n; i++) px(x0 + (x1 - x0) * i / n, y0 + (y1 - y0) * i / n, c, e);
}
export function ell(cx, cy, rx, ry, c, e) {
  for (let y = Math.floor(cy - ry); y <= cy + ry; y++) for (let x = Math.floor(cx - rx); x <= cx + rx; x++) {
    const dx = (x - cx) / (rx + .3), dy = (y - cy) / (ry + .3);
    if (dx * dx + dy * dy <= 1) { const v = typeof c === 'function' ? c(dx, dy, x, y) : c; if (v) px(x, y, v, e); }
  }
}
export function poly(p, c, e) {
  const ys = p.map(q => q[1]);
  for (let y = Math.ceil(Math.min(...ys)); y <= Math.max(...ys); y++) {
    const xs = [];
    p.forEach((a, i) => { const b = p[(i + 1) % p.length]; if ((a[1] <= y) !== (b[1] <= y)) xs.push(a[0] + (y - a[1]) * (b[0] - a[0]) / (b[1] - a[1])); });
    xs.sort((a, b) => a - b);
    for (let i = 0; i + 1 < xs.length; i += 2) for (let x = Math.round(xs[i]); x <= Math.round(xs[i + 1]); x++) px(x, y, typeof c === 'function' ? c(x, y) : c, e);
  }
}

export const F3 = {
  A: '010101111101101', B: '110101110101110', C: '011100100100011', D: '110101101101110', E: '111100110100111', G: '011100101101011', I: '111010010010111', J: '001001001101010', K: '101101110101101',
  L: '100100100100111', N: '110101101101101', O: '111101101101111', P: '110101110100100', S: '011100010001110', T: '111010010010010', R: '110101110101101', U: '101101101101111', Y: '101101010010010', Q: '010101101110011',
  0: '111101101101111', 1: '010110010010111', 2: '111001111100111', 3: '111001011001111', 4: '101101111001001', 5: '111100111001111', 6: '111100111101111', 7: '111001010010010', 8: '111101111101111', 9: '111101111001111', ',': '000000000010100', ' ': '000000000000000', '-': '000000111000000', X: '101101010101101',
};
export function small(s, x, y, c, e, dy = () => 0) {
  [...s].forEach((ch, n) => { const g = F3[ch]; for (let i = 0; i < 15; i++) if (g[i] === '1') px(x + n * 4 + i % 3, y + (i / 3 | 0) + dy(n), c, e); });
}

export function blur(src, r) {
  let a = src; const t = 2 * r + 1;
  for (let pass = 0; pass < 2; pass++) for (const [st, len, lines, ls] of [[3, W, H, W * 3], [W * 3, H, W, 3]]) {
    const o = new Float32Array(a.length);
    for (let l = 0; l < lines; l++) for (let k = 0; k < 3; k++) {
      const b = l * ls + k; let s = 0;
      for (let i = -r; i <= r; i++) if (i >= 0 && i < len) s += a[b + i * st];
      for (let i = 0; i < len; i++) { o[b + i * st] = s / t; if (i - r >= 0) s -= a[b + (i - r) * st]; if (i + r + 1 < len) s += a[b + (i + r + 1) * st]; }
    }
    a = o;
  }
  return a;
}

export function bloom() {
  const n = blur(glow, 2), f = blur(glow, 12);
  for (let i = 0; i < col.length; i++) {
    const y = (i / 3 / W | 0) / H, x = (i / 3 | 0) % W / W, vig = 1 - .28 * Math.min(1, ((x - .5) * 1.7) ** 4 + ((y - .5) * 1.5) ** 4);
    const g = n[i] * .42 + f[i] * .85; col[i] = Math.min(255, (col[i] + g * (1 - col[i] / 340)) * vig);
  }
}

export function palette(s, COLORS) {
  let boxes = [s];
  const span = b => { let best = [0, 0]; for (let k = 0; k < 3; k++) { let lo = 1e9, hi = -1; for (const p of b) { if (p[k] < lo) lo = p[k]; if (p[k] > hi) hi = p[k]; } if (hi - lo > best[0]) best = [hi - lo, k]; } return best; };
  while (boxes.length < COLORS) {
    let bi = 0, bs = -1, bk = 0; boxes.forEach((b, i) => { const [r, k] = span(b), v = r * Math.pow(b.length, .35); if (v > bs && b.length > 1) { bs = v; bi = i; bk = k; } });
    const b = boxes[bi].sort((p, q) => p[bk] - q[bk]), m = b.length >> 1; boxes.splice(bi, 1, b.slice(0, m), b.slice(m));
  }
  return boxes.map(b => [0, 1, 2].map(k => Math.round(b.reduce((a, p) => a + p[k], 0) / b.length)));
}

export function quantize(dither = 9) {
  const s = []; for (let i = 0; i < W * H; i += 3) s.push([col[i * 3], col[i * 3 + 1], col[i * 3 + 2]]);
  const pal = palette(s, COLORS);
  const B = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5], idx = new Uint8Array(W * H);
  for (let i = 0; i < W * H; i++) {
    const t = (B[(i / W & 3) * 4 + (i % W & 3)] / 15 - .5) * dither; let bd = 1e9;
    for (let j = 0; j < pal.length; j++) { const p = pal[j], a = col[i * 3] + t - p[0], b = col[i * 3 + 1] + t - p[1], c = col[i * 3 + 2] + t - p[2], d = a * a * .9 + b * b * 1.3 + c * c * .8; if (d < bd) { bd = d; idx[i] = j; } }
  }
  return { pal, idx };
}

export function writeIndexed(file, w, h, raw, pal, clear) {
  const chunk = (t, d) => { const b = Buffer.concat([Buffer.from(t), d]), o = Buffer.alloc(8 + b.length); o.writeUInt32BE(d.length); b.copy(o, 4); o.writeUInt32BE(zlib.crc32(b), 4 + b.length); return o; };
  const ih = Buffer.alloc(13); ih.writeUInt32BE(w); ih.writeUInt32BE(h, 4); ih[8] = 8; ih[9] = 3;
  fs.writeFileSync(file, Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', ih), chunk('PLTE', Buffer.from(pal.flat())), ...(clear ? [chunk('tRNS', Buffer.from([0]))] : []), chunk('IDAT', zlib.deflateSync(raw, { level: 9 })), chunk('IEND', Buffer.alloc(0))]));
}

export function writePng(file, { pal, idx }) {
  const w = W * SCALE, h = H * SCALE, raw = Buffer.alloc((w + 1) * h);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) raw[y * (w + 1) + 1 + x] = idx[(y / SCALE | 0) * W + (x / SCALE | 0)];
  writeIndexed(file, w, h, raw, pal, false);
}

// 정지 배경과 달라진 픽셀(on)만 남긴 프레임들을 한 장으로 묶는다. 0번 색은 투명.
export function writeSheet(file, s, frames) {
  const B = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5], sample = []; let c = 0;
  frames.forEach(({ out, on }) => on.forEach((v, o) => { if (v && c++ % 23 === 0) sample.push([out[o * 3], out[o * 3 + 1], out[o * 3 + 2]]); }));
  const pal = [[0, 0, 0], ...palette(sample, 200)], rows = s.n / s.cols, w = s.w * s.cols, h = s.h * rows, raw = Buffer.alloc((w + 1) * h), memo = new Map();
  frames.forEach(({ out, on }, f) => on.forEach((v, o) => {
    if (!v) return;
    const x = o % s.w, y = o / s.w | 0, t = (B[(y & 3) * 4 + (x & 3)] / 15 - .5) * 5, p = [0, 1, 2].map(k => Math.max(0, Math.min(255, Math.round(out[o * 3 + k] + t)))), key = (p[0] >> 1) << 14 | (p[1] >> 1) << 7 | p[2] >> 1;
    let q = memo.get(key);
    if (!q) { let bd = 1e9; for (let j = 1; j < pal.length; j++) { const d = (p[0] - pal[j][0]) ** 2 * .9 + (p[1] - pal[j][1]) ** 2 * 1.3 + (p[2] - pal[j][2]) ** 2 * .8; if (d < bd) { bd = d; q = j; } } memo.set(key, q); }
    raw[((f / s.cols | 0) * s.h + y) * (w + 1) + 1 + (f % s.cols) * s.w + x] = q;
  }));
  writeIndexed(file, w, h, raw, pal, true);
  return { name: s.name, x: s.x, y: s.y, w: s.w, h: s.h, frames: s.n, cols: s.cols, sheetW: w, sheetH: h };
}

export function writeRgba(file, w, h, data) {
  const chunk = (t, d) => { const b = Buffer.concat([Buffer.from(t), d]), o = Buffer.alloc(8 + b.length); o.writeUInt32BE(d.length); b.copy(o, 4); o.writeUInt32BE(zlib.crc32(b), 4 + b.length); return o; };
  const raw = Buffer.alloc((w * 4 + 1) * h);
  for (let y = 0; y < h; y++) data.copy(raw, y * (w * 4 + 1) + 1, y * w * 4, (y + 1) * w * 4);
  const ih = Buffer.alloc(13); ih.writeUInt32BE(w); ih.writeUInt32BE(h, 4); ih[8] = 8; ih[9] = 6;
  fs.writeFileSync(file, Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', ih), chunk('IDAT', zlib.deflateSync(raw, { level: 9 })), chunk('IEND', Buffer.alloc(0))]));
}
