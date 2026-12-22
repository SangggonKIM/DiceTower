// 카지노 배경 생성기: node Tools/Art/casino-bg.mjs <출력.png> [--dark]
// 640x360으로 그린 뒤 정수 3배 확대해야 1920x1080에서 픽셀 크기가 균일하다.
import fs from 'node:fs';
import zlib from 'node:zlib';

const W = 640, H = 360, SCALE = 3, COLORS = 112, DARK = process.argv.includes('--dark');
const col = new Float32Array(W * H * 3), glow = new Float32Array(W * H * 3);
const cache = {};
const C = h => cache[h] ??= [1, 3, 5].map(i => parseInt(h.slice(i, i + 2), 16));
const mix = (a, b, t) => { a = Array.isArray(a) ? a : C(a); b = Array.isArray(b) ? b : C(b); return a.map((v, i) => v + (b[i] - v) * t); };
let seed = 7;
const rnd = () => ((seed = (seed * 1103515245 + 12345) & 0x7fffffff) / 0x7fffffff);
const hash = (x, y) => { const s = Math.sin(x * 127.1 + y * 311.7) * 43758.5453; return s - Math.floor(s); };

// e: 발광 세기. 불투명한 픽셀이 덮으면 뒤쪽 발광은 지워진다.
function px(x, y, c, e = 0) {
  x = Math.round(x); y = Math.round(y);
  if (x < 0 || y < 0 || x >= W || y >= H) return;
  const a = Array.isArray(c) ? c : C(c), i = (y * W + x) * 3;
  for (let k = 0; k < 3; k++) { col[i + k] = a[k]; glow[i + k] = a[k] * e; }
}
function dark(x, y, f) {
  x = Math.round(x); y = Math.round(y);
  if (x < 0 || y < 0 || x >= W || y >= H) return;
  const i = (y * W + x) * 3;
  for (let k = 0; k < 3; k++) { col[i + k] *= f; glow[i + k] *= f; }
}
const rect = (x, y, w, h, c, e) => { for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) px(x + i, y + j, c, e); };
const frame = (x, y, w, h, c, e) => { rect(x, y, w, 1, c, e); rect(x, y + h - 1, w, 1, c, e); rect(x, y, 1, h, c, e); rect(x + w - 1, y, 1, h, c, e); };
function line(x0, y0, x1, y1, c, e) {
  const n = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0), 1);
  for (let i = 0; i <= n; i++) px(x0 + (x1 - x0) * i / n, y0 + (y1 - y0) * i / n, c, e);
}
function ell(cx, cy, rx, ry, c, e) {
  for (let y = Math.floor(cy - ry); y <= cy + ry; y++) for (let x = Math.floor(cx - rx); x <= cx + rx; x++) {
    const dx = (x - cx) / (rx + .3), dy = (y - cy) / (ry + .3);
    if (dx * dx + dy * dy <= 1) { const v = typeof c === 'function' ? c(dx, dy, x, y) : c; if (v) px(x, y, v, e); }
  }
}
function poly(p, c, e) {
  const ys = p.map(q => q[1]);
  for (let y = Math.ceil(Math.min(...ys)); y <= Math.max(...ys); y++) {
    const xs = [];
    p.forEach((a, i) => { const b = p[(i + 1) % p.length]; if ((a[1] <= y) !== (b[1] <= y)) xs.push(a[0] + (y - a[1]) * (b[0] - a[0]) / (b[1] - a[1])); });
    xs.sort((a, b) => a - b);
    for (let i = 0; i + 1 < xs.length; i += 2) for (let x = Math.round(xs[i]); x <= Math.round(xs[i + 1]); x++) px(x, y, typeof c === 'function' ? c(x, y) : c, e);
  }
}

const F5 = {
  D: '11110100011000110001100011000111110', I: '11111001000010000100001000010011111', C: '01111100001000010000100001000001111', E: '11111100001000011110100001000011111',
  T: '11111001000010000100001000010000100', O: '01110100011000110001100011000101110', W: '10001100011000110101101011101110001', R: '11110100011000111110101001001010001',
};
const F3 = {
  A: '010101111101101', B: '110101110101110', C: '011100100100011', D: '110101101101110', E: '111100110100111', G: '011100101101011', I: '111010010010111', J: '001001001101010', K: '101101110101101',
  L: '100100100100111', N: '110101101101101', O: '111101101101111', P: '110101110100100', S: '011100010001110', T: '111010010010010', R: '110101110101101', U: '101101101101111', Y: '101101010010010', Q: '010101101110011',
  0: '111101101101111', 1: '010110010010111', 2: '111001111100111', 3: '111001011001111', 4: '101101111001001', 5: '111100111001111', 6: '111100111101111', 7: '111001010010010', 8: '111101111101111', 9: '111101111001111', ',': '000000000010100', ' ': '000000000000000', '-': '000000111000000', X: '101101010101101',
};
function small(s, x, y, c, e, dy = () => 0) {
  [...s].forEach((ch, n) => { const g = F3[ch]; for (let i = 0; i < 15; i++) if (g[i] === '1') px(x + n * 4 + i % 3, y + (i / 3 | 0) + dy(n), c, e); });
}
function scale2(g) { // EPX: 큰 글자의 계단을 정리한다
  const h = g.length, w = g[0].length, at = (y, x) => g[y]?.[x] ?? 0, o = Array.from({ length: h * 2 }, () => Array(w * 2).fill(0));
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
    const p = at(y, x), a = at(y - 1, x), b = at(y, x + 1), c = at(y, x - 1), d = at(y + 1, x);
    o[y * 2][x * 2] = c === a && c !== d && a !== b ? a : p; o[y * 2][x * 2 + 1] = a === b && a !== c && b !== d ? b : p;
    o[y * 2 + 1][x * 2] = d === c && d !== b && c !== a ? c : p; o[y * 2 + 1][x * 2 + 1] = b === d && b !== a && d !== c ? d : p;
  }
  return o;
}
function big(s, cx, y, times, face) {
  const k = 2 ** times, adv = 6 * k, x0 = Math.round(cx - (s.length * adv - k) / 2);
  const gs = [...s].map(ch => { let g = Array.from({ length: 7 }, (_, r) => [...F5[ch].slice(r * 5, r * 5 + 5)].map(Number)); for (let i = 0; i < times; i++) g = scale2(g); return g; });
  const each = f => gs.forEach((g, n) => g.forEach((r, j) => r.forEach((v, i) => v && f(x0 + n * adv + i, y + j, j / g.length))));
  each((x, yy) => { for (let a = -2; a <= 2; a++) for (let b = -2; b <= 4; b++) px(x + a, yy + b, '#2a0830'); });
  each((x, yy) => { px(x, yy + 2, '#a8380c'); px(x, yy + 1, '#d8661a'); });
  each((x, yy, t) => px(x, yy, face(t), .55));
}

const HZ = 150, CEIL = 60, FLOOR = 232;

function ceiling() {
  for (let y = 0; y < CEIL; y++) for (let x = 0; x < W; x++) {
    const z = (HZ - CEIL) / (HZ - y), X = (x - 320) * z;
    const u = (((X + 32) % 64) + 64) % 64, v = ((z * 7.4 + .12) % 1) * 64;
    const du = Math.min(u, 64 - u), dv = Math.min(v, 64 - v);
    if (du < 5 || dv < 8) px(x, y, du < 1 ? '#6a2238' : dv < 8 && dv > 5 ? '#b8482e' : du > 3.6 ? '#d0603a' : '#8e3036');
    else if (du < 7 || dv < 13) px(x, y, '#2b1560');
    else if (du < 8.6 || dv < 18) px(x, y, '#35dcf6', .5);
    else px(x, y, mix('#4a30c8', '#a22cc0', Math.max(0, 1 - Math.abs(X) / 210) * .8 + (hash(x >> 1, y >> 1) - .5) * .12), .1);
  }
  rect(0, CEIL - 2, W, 2, '#5c1c34'); rect(0, CEIL, W, 4, '#d8653a'); rect(0, CEIL, W, 1, '#ff9a5c'); rect(0, CEIL + 4, W, 2, '#7c2834');
}

function wall() {
  for (let y = CEIL + 6; y < FLOOR; y++) for (let x = 0; x < W; x++) {
    const bx = x >> 1, by = y >> 1, mx = ((x + (Math.floor(y / 22) % 2) * 14) % 28) - 14, my = (y % 22) - 11;
    let c = mix('#122a86', '#1c44b4', hash(bx, by) * .8);
    const d = Math.abs(mx) + Math.abs(my);
    if (d === 5 || d === 1 || (d < 8 && (mx === 0 || my === 0) && d > 5)) c = C('#3472dc');
    px(x, y, mix(c, '#180c50', Math.max(0, (y - 150) / 160)));
  }
  rect(0, FLOOR - 12, W, 12, '#4a1a30'); rect(0, FLOOR - 13, W, 2, '#c8583a'); rect(0, FLOOR - 3, W, 1, '#7c2c38');
}

function floor() {
  for (let y = FLOOR; y < H; y++) for (let x = 0; x < W; x++) {
    const z = (FLOOR - HZ) / (y - HZ), u = (x - 320) * z / 34, v = z * 10;
    const r = Math.floor(v), fu = Math.abs(((u + (r % 2) * .5) % 1 + 1) % 1 - .5) * 2, fv = Math.abs(v - r - .5) * 2, d = fu + fv;
    let c = mix('#a01428', '#c42026', hash(x >> 1, y >> 1));
    if (d > .92 && d < 1.08) c = C('#f08030');
    else if (d < .92 && d > .74) c = C('#7c0e2c');
    else if (d < .42 && d > .28) c = C('#ffb43c');
    else if (d < .13) c = C('#ffd860');
    else if (d > 1.62) c = C('#5c1048');
    px(x, y, mix(c, '#30082c', Math.max(0, .5 - (y - FLOOR) / 90) + Math.abs(x - 320) / 1500));
  }
}

function column(x, w) {
  for (let y = CEIL + 6; y < FLOOR + 6; y++) for (let i = 0; i < w; i++) {
    const t = i / w, l = Math.sin(Math.min(1, t * 1.25) * Math.PI);
    const c = mix('#0c1c68', '#2e66e0', l * .75 + (hash(i >> 1, (y >> 1) + x) - .5) * .35);
    px(x + i, y, hash((i >> 2) + x, y >> 2) > .94 ? C('#58b4f4') : c);
  }
  [[CEIL + 6, 5, 6], [CEIL + 11, 3, 4], [CEIL + 15, 1, 3], [FLOOR - 9, 2, 5], [FLOOR - 4, 4, 5], [FLOOR + 1, 6, 6]].forEach(([y, o, h]) => {
    for (let i = -o; i < w + o; i++) rect(x + i, y, 1, h, mix('#e47a4c', '#7a2a38', Math.abs(i / w - .35) * 1.3));
    rect(x - o, y, w + o * 2, 1, '#ffae78'); rect(x - o, y + h - 1, w + o * 2, 1, '#662030');
  });
}

function balcony(x, w) {
  for (let ax = x + 8; ax + 26 < x + w; ax += 38) { // 2층 아치
    for (let j = 0; j < 36; j++) for (let i = 0; i < 26; i++) {
      const dx = i - 12.5, inside = j > 12 || dx * dx + (j - 13) * (j - 13) < 169;
      if (inside) px(ax + i, 70 + j, mix('#ffb84a', '#a02a58', j / 40), .22);
    }
    ell(ax + 13, 84, 3, 4, '#fff0a0', .7);
  }
  rect(x, 106, w, 11, '#c4583a'); rect(x, 106, w, 2, '#ffa468'); rect(x, 114, w, 3, '#742636'); rect(x, 117, w, 2, '#35dcf6', .7); rect(x, 119, w, 4, '#1a0c40');
  for (let i = x; i < x + w; i += 6) rect(i, 90, 1, 16, '#241440');
  rect(x, 88, w, 2, '#48306c'); rect(x, 88, w, 1, '#9068b8');
  for (let i = x; i < x + w; i++) px(i, 97 + Math.round(Math.sin(i / 3.8) * 3), '#35dcf6', .5);
}

function lantern(x, y, top, s = 1) {
  rect(x, top, 1, y - top, '#e8b070');
  const w = Math.round(9 * s), h = Math.round(20 * s), l = x - (w >> 1);
  for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) px(l + i, y + j, mix('#fff29a', '#f08a1c', Math.abs(i / (w - 1) - .4) * 1.5 + (j % 4 === 3 ? .25 : 0)), .75);
  rect(l - 1, y - 1, w + 2, 2, '#8a3c24'); rect(l - 1, y + h, w + 2, 2, '#8a3c24'); rect(l + 1, y + h + 2, w - 2, 1, '#fffbe0', 1);
}

const WHEEL = ['#e8283c', '#ffd23c', '#28b84c', '#2a80f0', '#c038d8', '#ff7c24'];
function slot(x, y, th) {
  const w = 34, m = x + 17;
  rect(x - 2, y + 86, w + 4, 12, '#5a2420'); rect(x - 2, y + 86, w + 4, 1, '#a04a30');
  rect(x, y + 20, w, 66, '#2c2240'); rect(x, y + 20, 2, 66, '#54446c'); rect(x + w - 2, y + 20, 2, 66, '#181028');
  ell(m, y + 22, 16, 17, '#2c2240'); ell(m, y + 22, 15, 16, (dx, dy, a, b) => (a + b) % 4 < 1 ? '#ffffff' : th.edge, .5); ell(m, y + 22, 14, 15, th.dark);
  rect(x + 2, y + 24, 30, 22, th.dark);
  for (let j = 24; j < 46; j += 2) { px(x + 2, y + j, '#ffffff', .8); px(x + 31, y + j, '#ffffff', .8); }
  ell(m, y + 22, 12, 12, '#fff2b0', .3);
  ell(m, y + 22, 11, 11, (dx, dy) => WHEEL[Math.floor((Math.atan2(dy, dx) / Math.PI + 1) * 6) % 6], .35);
  ell(m, y + 22, 4, 4, '#ffe88a', .4); ell(m, y + 22, 2, 2, th.face, .5);
  poly([[m - 3, y + 6], [m + 3, y + 6], [m, y + 12]], '#ffe03c', .8);
  rect(m - 13, y + 37, 26, 7, '#200610'); small('77,777', m - 11, y + 38, '#ff4038', .9);
  rect(x + 1, y + 47, w - 2, 17, '#141024'); // 릴
  for (let r = 0; r < 3; r++) {
    const rx = x + 3 + r * 10; rect(rx, y + 49, 8, 13, '#fff8e4', .28); rect(rx, y + 49, 8, 2, '#b8a8c0'); rect(rx, y + 60, 8, 2, '#b8a8c0');
    if ((r + th.n) % 3 === 0) { rect(rx + 2, y + 53, 4, 1, '#e01c34'); px(rx + 5, y + 54, '#e01c34'); px(rx + 4, y + 55, '#e01c34'); px(rx + 4, y + 56, '#e01c34'); px(rx + 3, y + 57, '#e01c34'); px(rx + 3, y + 58, '#e01c34'); }
    else if ((r + th.n) % 3 === 1) { ell(rx + 2, y + 57, 1, 1, '#d8203c'); ell(rx + 5, y + 57, 1, 1, '#d8203c'); line(rx + 2, y + 55, rx + 4, y + 52, '#209040'); }
    else { ell(rx + 3.5, y + 55.5, 2.6, 2, '#f8b81c'); px(rx + 3, y + 55, '#fff4a0'); }
  }
  rect(x - 2, y + 65, w + 4, 5, '#4c3c60'); rect(x - 2, y + 65, w + 4, 1, '#8c78a4');
  ['#ff4048', '#ffe03c', '#40e860', '#35dcf6'].forEach((c, i) => rect(x + 3 + i * 7, y + 66, 4, 2, c, .7));
  rect(x + 3, y + 72, w - 6, 12, th.dark); frame(x + 3, y + 72, w - 6, 12, th.edge, .5); small(th.name, m - th.name.length * 2 + 1, y + 76, '#fff6c0', .5);
  rect(x + w + 1, y + 50, 2, 14, '#9a8cac'); ell(x + w + 1.5, y + 48, 2, 2, '#ff3448', .3);
}

function stool(x, y, k = 1) {
  const w = Math.round(13 * k);
  rect(x - 1, y + 4, 3, Math.round(24 * k), '#8a7088'); rect(x - 1, y + 4, 1, Math.round(24 * k), '#d8b8c0');
  ell(x, y + 28 * k, w * .75, 2.4, '#3c2438'); ell(x, y + 27 * k, w * .7, 1.8, '#a88898');
  ell(x, y + 17 * k, w * .5, 2, '#b898a4'); ell(x, y + 16.4 * k, w * .38, 1.2, '#3c1430');
  ell(x, y + 3, w, 4, '#123c80'); ell(x, y + 1, w, 4, '#2474d4'); ell(x - 2, y, w * .7, 2, '#54a8f4');
}

function stairs() {
  // 계단 위 커튼 문
  rect(278, 146, 84, 34, '#d8653a'); for (let j = 0; j < 31; j++) rect(281, 149 + j, 78, 1, mix('#ffdc84', '#b0405c', j / 26), .12);
  rect(319, 149, 2, 7, '#8a3c24'); ell(320, 159, 7, 3, '#fff8c8', .8); rect(312, 159, 17, 1, '#c8742c'); for (const s of [-1, 1]) { rect(320 + s * 14 - 1, 166, 3, 10, '#8c3048'); ell(320 + s * 14, 165, 2, 2, '#ffe890', .5); }
  for (let i = 0; i < 78; i++) { const c = Math.abs(i - 39); if (c > 10) for (let j = 0; j < 31; j++) if (c > 12 + Math.sin(j / 31 * Math.PI) * 9) px(281 + i, 149 + j, mix('#6c0c28', '#e02c3c', (Math.sin(i * 1.1) + 1) / 2)); }
  for (let i = 0; i < 78; i++) rect(281 + i, 149, 1, 4 + Math.round(Math.abs(Math.sin(i / 6)) * 3), i % 3 ? '#c4202e' : '#ffc440');
  for (let s = 0; s < 8; s++) {
    const hw = 42 + s * 5, y = 176 + s * 7.2 | 0;
    rect(320 - hw, y, hw * 2, 8, mix('#7a0e24', '#b01c2c', s / 8)); rect(320 - hw, y, hw * 2, 2, '#e8483c'); rect(320 - hw + 4, y + 2, hw * 2 - 8, 1, '#35dcf6', .55);
  }
  for (const s of [-1, 1]) {
    for (let i = 0; i < 9; i++) { const X = 320 + s * (45 + i * 4.8), Y = 160 + i * 6.8; rect(X | 0, Y | 0, 1, 18, '#ffc050'); }
    for (let k = 0; k < 3; k++) line(320 + s * 43, 158 + k, 320 + s * 86, 218 + k, k ? '#b86428' : '#ffe08c', .1);
    rect(320 + s * 87 - 4, 210, 8, 26, '#c85c38'); rect(320 + s * 87 - 5, 208, 10, 3, '#ffae78'); ell(320 + s * 87, 203, 4, 4, '#fff2a8', .9);
  }
}

function sign() {
  const L = 240, T = 86, w = 160, h = 58;
  for (const s of [-1, 1]) for (let r = 0; r < 5; r++) for (let d = 0; d < 15; d += 4) { // 퍼지는 전구 줄
    const a = -.75 + r * .3; ell(320 + s * (80 + d * Math.cos(a)), 104 + d * Math.sin(a) * 1.1 + r * 4 - 8, .8, .8, d % 8 ? '#ffb02c' : '#fff6b0', 1);
  }
  ell(320, 88, 38, 26, '#ffc83c', .3); ell(320, 88, 36, 24, '#4a0c30');
  ell(320, 88, 34, 22, (dx, dy) => { const s = Math.floor((Math.atan2(dy, dx) / Math.PI + 1) * 10); const r = Math.hypot(dx, dy); return r < .48 ? '#fff0c8' : WHEEL[s % 6]; }, .3);
  small('JACKPOT', 307, 79, '#b0142c', .1, n => Math.round((n - 3) ** 2 / 4));
  rect(L - 3, T - 2 + 4, w + 6, h + 2, '#2a0830'); rect(L - 2, T + 3, w + 4, h, '#ffc83c', .3);
  for (let j = 0; j < h - 4; j++) for (let i = 0; i < w; i++) px(L + i, T + 5 + j, (i + j) % 4 === 0 && (i - j) % 4 === 0 ? '#ff5a4c' : mix('#a01030', '#5c0838', j / h), .12);
  for (let i = 0; i <= w; i += 5) { px(L + i, T + 4, '#ffffff', 1); px(L + i, T + h + 1, '#ffffff', 1); }
  for (let j = 0; j < h; j += 5) { px(L - 1, T + 4 + j, '#ffffff', 1); px(L + w, T + 4 + j, '#ffffff', 1); }
  const face = t => mix(mix('#fffbd0', '#ffd838', Math.min(1, t * 2)), '#ff9420', Math.max(0, t * 2 - 1));
  big('DICE', 320, 93, 1, face); big('TOWER', 320, 111, 2, face);
}

const SUITS = {
  heart: ['.XX...XX.', 'XXXX.XXXX', 'XXXXXXXXX', 'XXXXXXXXX', '.XXXXXXX.', '..XXXXX..', '...XXX...', '....X....'],
  diamond: ['....X....', '...XXX...', '..XXXXX..', '.XXXXXXX.', '..XXXXX..', '...XXX...', '....X....'],
  spade: ['....X....', '...XXX...', '..XXXXX..', '.XXXXXXX.', 'XXXXXXXXX', 'XXX.X.XXX', '....X....', '...XXX...'],
  club: ['...XXX...', '...XXX...', '.XX.X.XX.', 'XXXXXXXXX', 'XXXXXXXXX', '.XX.X.XX.', '....X....', '...XXX...'],
};
function neonSuit(k, x, y, c) {
  const g = SUITS[k], S = 2, on = (i, j) => g[Math.floor(j / S)]?.[Math.floor(i / S)] === 'X';
  for (let j = -1; j <= g.length * S; j++) for (let i = -1; i <= 9 * S; i++) if (!on(i, j) && (on(i - 1, j) || on(i + 1, j) || on(i, j - 1) || on(i, j + 1))) px(x + i, y + j, c, 1);
}

const SUIT4 = { h: ['X.X', 'XXX', '.X.'], d: ['.X.', 'XXX', '.X.'], s: ['.X.', 'XXX', 'X.X'], c: ['.X.', 'X.X', '.X.'] };
function card(x, y, r, s) {
  rect(x + 1, y + 1, 12, 15, '#06281c'); rect(x, y, 12, 15, '#fffdf4'); rect(x, y + 14, 12, 1, '#c0b4c8');
  if (!r) { rect(x + 1, y + 1, 10, 12, '#c01c34'); for (let j = 0; j < 10; j++) for (let i = 0; i < 8; i++) if ((i + j) % 3 === 0) px(x + 2 + i, y + 2 + j, '#ffb0a0'); return; }
  const c = s === 'h' || s === 'd' ? '#d81430' : '#181428';
  small(r, x + 1, y + 1, c); SUIT4[s].forEach((l, j) => [...l].forEach((v, i) => v === 'X' && rect(x + 5 + i * 2, y + 7 + j * 2, 2, 2, c)));
}
function chips(x, y, n, c) {
  for (let i = 0; i < n; i++) { ell(x, y - i * 2, 4, 1.6, mix(c, '#000000', .45)); ell(x, y - i * 2 - 1, 4, 1.6, c); px(x - 3, y - i * 2, '#fff8e8'); px(x, y - i * 2 + 1, '#fff8e8'); px(x + 3, y - i * 2, '#fff8e8'); }
  ell(x, y - n * 2 + 1, 2, .6, '#fff8e8');
}
function die(x, y, s, front, top) {
  const h = Math.round(s * .45), k = Math.round(s * .25);
  poly([[x, y], [x + k, y - h], [x + s + k - 1, y - h], [x + s - 1, y]], '#ffffff', .12);
  poly([[x + s, y], [x + s + k - 1, y - h], [x + s + k - 1, y + s - h], [x + s, y + s]], '#a890c4');
  rect(x, y, s, s, '#ece4f4', .06); rect(x, y + s - 1, s, 1, '#b8a4cc'); rect(x, y, s, 1, '#ffffff');
  const P = { 1: [[1, 1]], 2: [[0, 0], [2, 2]], 5: [[0, 0], [2, 0], [1, 1], [0, 2], [2, 2]], 6: [[0, 0], [2, 0], [0, 1], [2, 1], [0, 2], [2, 2]], 4: [[0, 0], [2, 0], [0, 2], [2, 2]], 3: [[0, 0], [1, 1], [2, 2]] };
  const c = front === 1 ? '#e01c34' : '#241838', st = (s - 5) / 2;
  P[front].forEach(([a, b]) => rect(Math.round(x + 1.5 + a * st), Math.round(y + 1.5 + b * st), 2, 2, c));
  P[top].forEach(([a, b]) => rect(Math.round(x + 3 + a * st + (2 - b) * k / 3), Math.round(y - 2 - (2 - b) * (h - 3) / 2), 2, 1, c));
}
function shadow(cx, cy, rx, ry) {
  for (let y = cy - ry; y <= cy + ry; y++) for (let x = cx - rx; x <= cx + rx; x++) { const d = ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2; if (d < 1) dark(x, y, d < .6 ? .38 : .62); }
}
function pedestal(cx, y, w, c) {
  poly([[cx - w, y], [cx + w, y], [cx + w * .7, y + 18], [cx - w * .7, y + 18]], (x) => mix('#7c3424', '#34121c', Math.abs((x - cx) / w + .25)));
  rect(cx - w * .8 | 0, y + 18, w * 1.6 | 0, 5, '#4c1c20'); rect(cx - w * .8 | 0, y + 18, w * 1.6 | 0, 1, '#d87840');
  rect(cx - w * .6 | 0, y + 9, w * 1.2 | 0, 1, c, .7);
}

function blackjack(cx) {
  const y = 262; shadow(cx, 342, 92, 11); pedestal(cx, 312, 44, '#39ff7c');
  const half = (o, rx, ry, c, e) => { for (let j = 0; j <= ry; j++) { const w = rx * Math.sqrt(1 - (j / (ry + .5)) ** 2); for (let x = Math.round(cx - w); x <= cx + w; x++) px(x, y + o + j, typeof c === 'function' ? c(x, j) : c, e); } };
  half(13, 97, 46, x => mix('#8c3c28', '#3c1420', Math.abs((x - cx) / 97 + .2))); half(11, 97, 46, '#39ff7c', .55); half(9, 98, 46, '#4a1a20');
  half(5, 98, 46, '#50181c'); half(0, 98, 46, x => mix('#c8683c', '#7c3028', Math.abs((x - cx) / 98 + .2))); half(0, 95, 43, '#ffb468'); half(1, 94, 41, '#5c1c24');
  half(1, 91, 39, (x, j) => mix('#0c7c4c', '#14a05c', hash(x >> 1, j >> 1) * .5 + .4 - Math.abs(x - cx) / 260));
  rect(cx - 98, y - 3, 197, 4, '#b0563a'); rect(cx - 98, y - 3, 197, 1, '#ffb878');
  small('BLACKJACK', cx - 17, y + 18, '#ffe070', .2, n => -Math.round((n - 4) ** 2 / 9));
  rect(cx - 26, y + 1, 52, 6, '#241830'); ['#e02c3c', '#fff0d8', '#2a80f0', '#28b84c', '#241420', '#c038d8'].forEach((c, i) => { rect(cx - 24 + i * 8, y + 2, 7, 4, c); rect(cx - 24 + i * 8, y + 3, 7, 1, mix(c, '#ffffff', .5)); });
  rect(cx + 50, y - 7, 18, 13, '#2c2240'); rect(cx + 50, y - 7, 18, 2, '#786890'); rect(cx + 52, y, 11, 5, '#fff8f0');
  card(cx - 46, y + 1, 'K', 's'); card(cx - 37, y + 3); 
  card(cx - 71, y + 13, 'A', 'h'); card(cx - 63, y + 15, 'J', 's');
  card(cx - 12, y + 24, 'Q', 'd'); card(cx - 3, y + 24, 'A', 'c');
  card(cx + 38, y + 14, '9', 'h'); card(cx + 46, y + 12, '2', 'd');
  chips(cx - 38, y + 32, 5, '#e02c3c'); chips(cx - 28, y + 34, 3, '#2a80f0'); chips(cx + 24, y + 35, 4, '#c038d8'); chips(cx + 34, y + 33, 6, '#ffb81c'); chips(cx + 72, y + 18, 4, '#28b84c');
}

function tableTop(cx, y, back, front, d, rim, felt, neon) {
  shadow(cx, 342, front - 4, 11); pedestal(cx - front * .5, y + d + 14, 22, neon); pedestal(cx + front * .5, y + d + 14, 22, neon);
  poly([[cx - front, y + d], [cx + front, y + d], [cx + front - 5, y + d + 17], [cx - front + 5, y + d + 17]], (x, j) => mix(rim[0], rim[2], Math.abs((x - cx) / front + .2)));
  for (let i = -3; i <= 3; i++) { const x = cx + i * (front * .27) - 11 | 0; frame(x, y + d + 5, 23, 8, rim[1]); }
  rect(cx - front + 5, y + d + 16, front * 2 - 10, 2, neon, .8);
  poly([[cx - back, y - 3], [cx + back, y - 3], [cx + front, y + d], [cx - front, y + d]], rim[1]);
  rect(cx - front, y + d - 1, front * 2, 4, rim[0]); rect(cx - front, y + d - 1, front * 2, 1, rim[3]); rect(cx - back, y - 4, back * 2, 1, rim[3]);
  poly([[cx - back + 5, y], [cx + back - 5, y], [cx + front - 6, y + d - 4], [cx - front + 6, y + d - 4]], (x, j) => mix(felt[0], felt[1], hash(x >> 1, j >> 1) * .5 + .4 - Math.abs(x - cx) / 300));
}

function roulette(cx) {
  const y = 262, d = 44, back = 92, front = 106;
  tableTop(cx, y, back, front, d, ['#94402a', '#c8683c', '#40161e', '#ffb878'], ['#0a6c50', '#109868'], '#ffe600');
  // 배팅판: (u,v) 평면을 사다리꼴에 투영
  const at = (u, v) => { const yy = y + 4 + v * (d - 12), hw = back + (front - back) * ((yy - y) / d); return [cx + u * hw, yy]; };
  const quad = (a, b, c0, d0, c) => poly([at(a, c0), at(b, c0), at(b, d0), at(a, d0)], c);
  const U0 = .07, U1 = .88, n = 11;
  quad(U0 - .09, U1 + .015, -.02, 1.02, '#f4ecc8'); quad(U0 - .08, U0 - .008, 0, 1, '#18a850');
  for (let r = 0; r < 4; r++) for (let i = 0; i < n; i++) {
    const a = U0 + (U1 - U0) * i / n, b = U0 + (U1 - U0) * (i + 1) / n - .012;
    quad(a, b, r / 4 + .015, (r + 1) / 4 - .03, (i + r) % 2 ? '#d01c34' : '#1c1428');
  }
  const wx = cx - 49, wy = y + 16, seg = 26;
  ell(wx, wy + 7, 41, 18, '#083c34'); ell(wx, wy + 4, 40, 17, '#4c1a1c'); ell(wx, wy + 1, 40, 17, (dx) => mix('#e08848', '#7c3424', Math.abs(dx + .3))); ell(wx, wy, 37, 15, '#ffd88c'); ell(wx, wy, 36, 14.4, '#5c2420');
  ell(wx, wy, 34, 13.2, (dx, dy) => { const s = Math.floor((Math.atan2(dy, dx) / Math.PI + 1) * seg / 2); return s === 7 ? '#20c45c' : s % 2 ? '#e02038' : '#1c1428'; }, .06);
  ell(wx, wy, 26, 9.6, '#ffd060'); ell(wx, wy, 25, 9, (dx, dy) => mix('#a8542c', '#5c2420', (dy + 1) / 2 + (Math.floor((Math.atan2(dy, dx) / Math.PI + 1) * 4) % 2) * .25));
  line(wx - 14, wy - 1, wx + 14, wy - 1, '#ffe08c'); line(wx - 8, wy + 4, wx + 8, wy - 6, '#ffe08c'); line(wx + 8, wy + 4, wx - 8, wy - 6, '#ffe08c');
  ell(wx, wy, 6, 3, '#c87c2c'); rect(wx - 2, wy - 9, 5, 9, '#ffc850'); rect(wx - 1, wy - 9, 1, 9, '#fff4b8'); ell(wx, wy - 11, 3, 3, '#ffe890', .4);
  ell(wx + 23, wy + 7, 1.6, 1.4, '#ffffff', .7);
  chips(cx + 24, y + 20, 4, '#2a80f0'); chips(cx + 52, y + 32, 6, '#ffb81c'); chips(cx + 74, y + 17, 3, '#c038d8'); chips(cx + 6, y + 37, 3, '#fff0d8');
}

function craps(cx) {
  const y = 262, d = 44, back = 86, front = 98;
  tableTop(cx, y, back, front, d, ['#542878', '#8c48b8', '#28123c', '#e0a0ff'], ['#1838a0', '#2858d0'], '#ff2bd6');
  const g = '#ffe070', p = (u, v) => { const yy = y + 3 + v * (d - 10), hw = back - 5 + (front - back) * ((yy - y) / d); return [cx + u * hw, yy]; };
  const seg = (a, b, c, e) => { const [x0, y0] = p(a, b), [x1, y1] = p(c, e); line(x0, y0, x1, y1, g, .1); };
  seg(-.95, .05, .95, .05); seg(-.95, .97, .95, .97); seg(-.95, .05, -.95, .97); seg(.95, .05, .95, .97); seg(-.95, .34, .95, .34); seg(-.95, .7, .95, .7);
  for (let i = -2; i <= 2; i++) seg(i * .317, .05, i * .317, .34);
  ['4', '5', '6', '8', '9', '10'].forEach((s, i) => small(s, Math.round(p(-.79 + i * .317, 0)[0]) - 2 * s.length + 1, y + 7, '#ffffff', .1));
  small('PASS LINE', cx - 74, y + 30, '#ff9ae8', .3);
  die(cx - 22, y + 13, 17, 5, 6); die(cx + 8, y + 18, 17, 1, 4);
  chips(cx - 62, y + 23, 5, '#e02c3c'); chips(cx - 50, y + 24, 3, '#28b84c'); chips(cx + 48, y + 24, 7, '#ffb81c'); chips(cx + 59, y + 26, 4, '#e02c3c'); chips(cx + 70, y + 34, 5, '#fff0d8'); chips(cx + 42, y + 35, 2, '#c038d8');
}

function plant(x, y) {
  for (let i = 0; i < 15; i++) { const a = -Math.PI * (i + .5) / 15, l = 15 + rnd() * 9; for (let t = 0; t < l; t++) { const X = x + Math.cos(a) * t, Y = y + Math.sin(a) * t + t * t / 60; rect(X, Y, 2, 1, i % 3 ? (t > l * .6 ? '#38c074' : '#188058') : '#0c4c48'); } }
  poly([[x - 7, y], [x + 8, y], [x + 5, y + 12], [x - 4, y + 12]], '#c8743c'); rect(x - 8, y - 1, 17, 3, '#ffb468');
}

function bloom() {
  const blur = (src, r) => {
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
  };
  const n = blur(glow, 2), f = blur(glow, 12);
  for (let i = 0; i < col.length; i++) {
    const y = (i / 3 / W | 0) / H, x = (i / 3 | 0) % W / W, vig = 1 - .28 * Math.min(1, ((x - .5) * 1.7) ** 4 + ((y - .5) * 1.5) ** 4);
    const g = n[i] * .42 + f[i] * .85; col[i] = Math.min(255, (col[i] + g * (1 - col[i] / 340)) * vig);
  }
}

// 인게임용: 주사위와 숫자가 묻히지 않게 바탕을 #0a0a1a 쪽으로 누르고 네온만 남긴다.
// 주사위 통이 놓이는 중앙 59%는 한 단계 더 어둡다.
function darken() {
  const base = C('#0a0a1a');
  for (let i = 0; i < W * H; i++) {
    const x = (i % W) / W, edge = Math.min(1, Math.max(0, (Math.abs(x - .495) - .25) / .09));
    const keep = .2 + .1 * edge, neon = .16 + .16 * edge, j = i * 3;
    const l = col[j] * .3 + col[j + 1] * .59 + col[j + 2] * .11;
    for (let k = 0; k < 3; k++) {
      const v = l + (col[j + k] - l) * .8;
      col[j + k] = Math.min(255, base[k] * (1 - keep) + v * keep * (k === 2 ? 1.15 : .95) + Math.min(255, glow[j + k]) * neon);
    }
  }
}

function quantize() {
  const s = []; for (let i = 0; i < W * H; i += 3) s.push([col[i * 3], col[i * 3 + 1], col[i * 3 + 2]]);
  let boxes = [s];
  const span = b => { let best = [0, 0]; for (let k = 0; k < 3; k++) { let lo = 1e9, hi = -1; for (const p of b) { if (p[k] < lo) lo = p[k]; if (p[k] > hi) hi = p[k]; } if (hi - lo > best[0]) best = [hi - lo, k]; } return best; };
  while (boxes.length < COLORS) {
    let bi = 0, bs = -1, bk = 0; boxes.forEach((b, i) => { const [r, k] = span(b), v = r * Math.pow(b.length, .35); if (v > bs && b.length > 1) { bs = v; bi = i; bk = k; } });
    const b = boxes[bi].sort((p, q) => p[bk] - q[bk]), m = b.length >> 1; boxes.splice(bi, 1, b.slice(0, m), b.slice(m));
  }
  const pal = boxes.map(b => [0, 1, 2].map(k => Math.round(b.reduce((a, p) => a + p[k], 0) / b.length)));
  const B = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5], idx = new Uint8Array(W * H);
  for (let i = 0; i < W * H; i++) {
    const t = (B[(i / W & 3) * 4 + (i % W & 3)] / 15 - .5) * (DARK ? 3 : 9); let bd = 1e9;
    for (let j = 0; j < pal.length; j++) { const p = pal[j], a = col[i * 3] + t - p[0], b = col[i * 3 + 1] + t - p[1], c = col[i * 3 + 2] + t - p[2], d = a * a * .9 + b * b * 1.3 + c * c * .8; if (d < bd) { bd = d; idx[i] = j; } }
  }
  return { pal, idx };
}

function writePng(file, { pal, idx }) {
  const w = W * SCALE, h = H * SCALE, raw = Buffer.alloc((w + 1) * h);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) raw[y * (w + 1) + 1 + x] = idx[(y / SCALE | 0) * W + (x / SCALE | 0)];
  const chunk = (t, d) => { const b = Buffer.concat([Buffer.from(t), d]), o = Buffer.alloc(8 + b.length); o.writeUInt32BE(d.length); b.copy(o, 4); o.writeUInt32BE(zlib.crc32(b), 4 + b.length); return o; };
  const ih = Buffer.alloc(13); ih.writeUInt32BE(w); ih.writeUInt32BE(h, 4); ih[8] = 8; ih[9] = 3;
  fs.writeFileSync(file, Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', ih), chunk('PLTE', Buffer.from(pal.flat())), chunk('IDAT', zlib.deflateSync(raw, { level: 9 })), chunk('IEND', Buffer.alloc(0))]));
}

const ICE = { edge: '#35dcf6', dark: '#103c90', face: '#35dcf6', name: 'DICE', n: 0 }, RED = { edge: '#ffc83c', dark: '#8c1030', face: '#ff4048', name: 'LUCKY', n: 1 }, PINK = { edge: '#ff5ce0', dark: '#581078', face: '#ff2bd6', name: 'BONUS', n: 2 };
ceiling(); wall(); floor();
balcony(0, 190); balcony(450, 190);
sign(); stairs();
neonSuit('spade', 205, 92, '#35dcf6'); neonSuit('heart', 205, 126, '#ff3c8c'); neonSuit('diamond', 417, 92, '#ff3c8c'); neonSuit('club', 417, 126, '#39ff7c');
[14, 172, 442, 600].forEach(x => column(x, 26));
[[48, ICE], [90, RED], [132, PINK], [474, PINK], [516, RED], [558, ICE]].forEach(([x, t]) => slot(x, 140, t));
[[212, 222], [428, 222]].forEach(([x, y]) => plant(x, y));
[[250, 30], [285, 18], [320, 34], [355, 18], [390, 30]].forEach(([x, y]) => lantern(x, y, 0, 1));
[[108, 22], [532, 22]].forEach(([x, y]) => lantern(x, y, 0, 1.2));
blackjack(107); roulette(320); craps(533);
[[52, 322], [162, 322], [264, 324], [376, 324], [478, 324], [588, 324]].forEach(([x, y]) => stool(x, y));
bloom();
if (DARK) darken();
writePng(process.argv[2], quantize());
