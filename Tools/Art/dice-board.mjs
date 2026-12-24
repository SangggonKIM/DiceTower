// 보유 주사위 패널(점수판, 유리 전시대, 컨베이어 벨트, 보물 상자, 배수 코인): node Tools/Art/dice-board.mjs <출력 폴더>
// 실제 크기(1/2)로 그린다. 한 칸이 기준 해상도 2px이다.
import path from 'node:path';
import { C, mix, writeRgba } from './pixel-canvas.mjs';

const OUT = process.argv[2];
const BAYER = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];

class Sheet {
  constructor(name, w, h, cols = 1, rows = 1) { Object.assign(this, { name, w, h, cols, rows, data: Buffer.alloc(w * cols * h * rows * 4), ox: 0, oy: 0 }); }
  cell(index) { this.ox = (index % this.cols) * this.w; this.oy = Math.floor(index / this.cols) * this.h; return this; }
  px(x, y, c, a = 1) {
    x = Math.round(x); y = Math.round(y);
    if (x < 0 || y < 0 || x >= this.w || y >= this.h || a <= 0) return;
    const i = ((y + this.oy) * this.w * this.cols + x + this.ox) * 4, rgb = Array.isArray(c) ? c : C(c), under = this.data[i + 3] / 255, alpha = a + under * (1 - a);
    for (let k = 0; k < 3; k++) this.data[i + k] = Math.round((rgb[k] * a + this.data[i + k] * under * (1 - a)) / alpha);
    this.data[i + 3] = Math.round(alpha * 255);
  }
  rect(x, y, w, h, c, a) { for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) this.px(x + i, y + j, typeof c === 'function' ? c(i, j) : c, typeof a === 'function' ? a(i, j) : a); }
  box(x, y, w, h, c, a) { this.rect(x, y, w, 1, c, a); this.rect(x, y + h - 1, w, 1, c, a); this.rect(x, y + 1, 1, h - 2, c, a); this.rect(x + w - 1, y + 1, 1, h - 2, c, a); }
  ell(cx, cy, rx, ry, c, a) {
    for (let y = Math.floor(cy - ry); y <= cy + ry; y++) for (let x = Math.floor(cx - rx); x <= cx + rx; x++) {
      const dx = (x - cx) / (rx + .3), dy = (y - cy) / (ry + .3);
      if (dx * dx + dy * dy <= 1) this.px(x, y, typeof c === 'function' ? c(dx, dy, x, y) : c, a);
    }
  }
  art(x, y, rows, ink) { rows.forEach((row, j) => [...row].forEach((ch, i) => { if (ink[ch]) this.px(x + i, y + j, ink[ch]); })); }
  save() { writeRgba(path.join(OUT, `${this.name}.png`), this.w * this.cols, this.h * this.rows, this.data); console.log(this.name, `${this.w}x${this.h}`, `${this.cols * this.rows}장`); }
}
const dither = (x, y, v) => v * 16 > BAYER[(y & 3) * 4 + (x & 3)] + .5;
const steps = (v, n) => Math.round(v * n) / n;

// ── 점수판 ──
const SEGMENTS = ['abcdef', 'bc', 'abged', 'abgcd', 'fgbc', 'afgcd', 'afgedc', 'abc', 'abcdefg', 'abcdfg'];
function digit(s, value, x, y, w, h, t, ink, shade) {
  const mid = (h - t) >> 1, on = SEGMENTS[value], put = (i, j, ww, hh) => s.rect(x + i, y + j, ww, hh, (a, b) => (b + j > h * .55 ? shade : ink));
  if (value === 1) { const c = (w - t) >> 1; put(c, 0, t, h); put(c - t + 1, 2, t, t); put(c - t, h - t, t * 3, t); return; }
  if (on.includes('a')) put(1, 0, w - 2, t);
  if (on.includes('g')) put(1, mid, w - 2, t);
  if (on.includes('d')) put(1, h - t, w - 2, t);
  if (on.includes('f')) put(0, 1, t, mid + 1);
  if (on.includes('b')) put(w - t, 1, t, mid + 1);
  if (on.includes('e')) put(0, mid + 1, t, h - mid - 2);
  if (on.includes('c')) put(w - t, mid + 1, t, h - mid - 2);
}
function cards(name, w, h, dw, dh, t, ink, shade) {
  const s = new Sheet(name, w, h, 11);
  for (let v = 0; v <= 10; v++) {
    s.cell(v);
    s.rect(0, h - 4, w, 4, (i, j) => ['#8c8c9c', '#4a4a58', '#a8a8b8', '#3a3a46'][j]);
    s.rect(0, 0, w, h - 3, (i, j) => mix('#30303e', '#14141c', j / h));
    s.rect(0, 0, w, 1, '#55556a'); s.rect(0, 1, 1, h - 4, '#444456'); s.rect(w - 1, 1, 1, h - 4, '#0b0b11');
    for (const [cx, cy] of [[0, 0], [w - 1, 0], [0, h - 1], [w - 1, h - 1]]) s.data.fill(0, ((cy + s.oy) * s.w * s.cols + cx + s.ox) * 4, ((cy + s.oy) * s.w * s.cols + cx + s.ox) * 4 + 4);
    if (v < 10) digit(s, v, (w - dw) >> 1, h - 4 - dh - ((h - 7 - dh) >> 1), dw, dh, t, ink, shade);
    else s.rect(2, 3, w - 4, h - 9, '#23232e');
  }
  s.save();
}
cards('board_card_big', 19, 27, 11, 17, 3, '#ffe600', '#ffb400');
cards('board_card_small', 12, 20, 8, 12, 2, '#ffffff', '#a8f4ff');
{
  const s = new Sheet('board_frame', 180, 37);
  s.rect(3, 3, 174, 34, (i, j) => mix('#1d1d28', '#0a0a10', j / 34));
  s.box(3, 3, 174, 34, '#3b3b4e'); s.rect(4, 35, 172, 1, '#07070b');
  s.rect(6, 9, 168, 25, (i, j) => (j === 0 || i === 0 ? '#05050a' : '#0e0e16'));
  s.rect(3, 4, 174, 4, (i, j) => ['#6c6c84', '#454558', '#2b2b38', '#101018'][j]);
  for (const cx of [3.5, 176.5 - 1]) { s.ell(cx, 5.5, 3.2, 3.2, (dx, dy) => (dx + dy < -.5 ? '#f4f4ff' : dx + dy < .4 ? '#a0a0b4' : '#4a4a5c')); s.px(cx, 5, '#23232e'); }
  for (const x of [72, 108]) for (const y of [16, 24]) { s.rect(x - 1, y, 2, 2, '#00f0ff'); s.px(x - 1, y, '#d8fdff'); }
  s.save();
}
{
  const s = new Sheet('board_clip', 4, 10);
  s.rect(0, 0, 4, 10, (i, j) => (i === 0 ? '#5c5c72' : i === 3 ? '#08080c' : '#20202b')); s.rect(0, 0, 4, 1, '#8c8ca6'); s.rect(1, 2, 1, 3, '#b8b8d0');
  s.save();
}

// ── 전시대 ── 유리 0~29, 받침 29~65
const SW = 34, SH = 66, GLASS = 29;
{
  const s = new Sheet('showcase_stand', SW, SH);
  s.rect(3, 3, 28, GLASS - 3, (i, j) => mix('#1a2740', '#0c1222', j / GLASS), .62);
  s.box(5, 5, 24, 21, '#7fa8c8', .3);
  s.rect(1, GLASS, 32, 1, '#ffffff'); s.rect(0, GLASS + 1, 34, 3, (i, j) => ['#f6f8ff', '#cfd6ea', '#8f98b8'][j]);
  s.rect(3, GLASS + 4, 28, 28, (i, j) => (i < 2 ? '#f2f5ff' : i > 25 ? '#8b93b2' : mix('#dfe5f5', '#aab2ce', j / 28)));
  s.rect(3, GLASS + 4, 28, 1, '#6a7290');
  s.rect(5, GLASS + 6, 24, 24, (i, j) => (j === 0 || i === 0 ? '#05060c' : j === 23 || i === 23 ? '#2c3350' : '#0b0e1a'));
  s.rect(1, SH - 5, 32, 4, (i, j) => ['#34384c', '#1a1c28', '#101119', '#0a0a10'][j]); s.rect(0, SH - 2, 34, 2, (i, j) => ['#15161f', '#050508'][j]);
  s.save();
}
{ // 주사위 색을 입히는 빛: 받침 아래에서 위로 옅어지는 그라데이션, 받침대 줄, 유리 바닥.
  const s = new Sheet('showcase_tint', SW, SH), up = GLASS + 5;
  for (let y = up; y < SH - 5; y++) for (let x = 3; x < 31; x++) {
    const t = (y - up) / (SH - 5 - up), inside = x >= 6 && x < 28 && y > GLASS + 6 && y < GLASS + 29;
    s.px(x, y, '#ffffff', steps(t * t * (inside ? .5 : .95), 8));
  }
  s.rect(1, SH - 5, 32, 1, '#ffffff', 1); s.rect(2, SH - 4, 30, 1, '#ffffff', .55); s.rect(4, SH - 3, 26, 1, '#ffffff', .25);
  s.rect(4, GLASS, 26, 1, '#ffffff', .9); s.rect(6, GLASS + 1, 22, 1, '#ffffff', .4);
  s.save();
}
{ // 유리 바닥 조명에서 위로 퍼지는 빛
  const s = new Sheet('showcase_light', 28, 27);
  for (let y = 0; y < 27; y++) for (let x = 0; x < 28; x++) {
    const up = (26 - y) / 26, half = 5 + up * 9, off = Math.abs(x - 13.5) / half;
    if (off < 1) s.px(x, y, '#ffffff', steps(Math.pow(1 - up, .8) * (1 - off * off) * .85, 7));
  }
  s.save();
}
{
  const s = new Sheet('showcase_glass', SW, GLASS + 1);
  s.rect(4, 0, 26, 3, (i, j) => (j === 0 ? '#eafaff' : '#9fd4ea'), (i, j) => (j === 0 ? .85 : .28));
  for (const [x, y] of [[3, 1], [2, 2], [30, 1], [31, 2]]) s.px(x, y, '#eafaff', .7);
  s.rect(2, 3, 30, 1, '#ffffff', .75);
  s.rect(2, 3, 1, GLASS - 3, '#ffffff', .8); s.rect(31, 3, 1, GLASS - 3, '#c8ecff', .6); s.rect(3, 4, 1, GLASS - 4, '#a8e0ff', .2);
  for (let j = 0; j < 13; j++) { s.px(6 + ((13 - j) >> 1), 6 + j, '#ffffff', .5); s.px(7 + ((13 - j) >> 1), 6 + j, '#ffffff', .22); }
  for (let j = 0; j < 6; j++) s.px(25 + ((6 - j) >> 1), 18 + j, '#ffffff', .3);
  s.save();
}
{
  const s = new Sheet('showcase_sheen', 20, 27);
  for (let y = 0; y < 27; y++) for (let x = 0; x < 20; x++) { const d = x - (13 - y * .5); if (d >= 0 && d < 5) s.px(x, y, '#ffffff', [.2, .55, .7, .4, .15][Math.floor(d)]); }
  s.save();
}
{ // 돌아가는 빛살: 8갈래를 네 장에 나눠 돌린다.
  const N = 48, s = new Sheet('board_rays', N, N, 4);
  for (let f = 0; f < 4; f++) { s.cell(f); for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) {
    const dx = x - N / 2 + .5, dy = y - N / 2 + .5, r = Math.hypot(dx, dy) / (N / 2), a = (Math.atan2(dy, dx) / (Math.PI * 2) * 8 + f / 4 + 16) % 1, ray = Math.max(0, 1 - Math.abs(a - .5) * 4.2);
    if (r < 1) s.px(x, y, '#ffffff', steps(ray * (1 - r) * 1.1, 6) );
  } }
  s.save();
}

// ── 컨베이어 벨트 ── 윗면은 왼쪽으로 흐른다. 8칸이 한 바퀴라 8장.
{
  const W = 180, H = 17, s = new Sheet('milestone_belt', W, H, 1, 8);
  for (let f = 0; f < 8; f++) {
    s.cell(f);
    s.rect(2, 0, W - 4, 4, (i, j) => { const p = (i + f) & 7; return p === 7 ? '#3a3f52' : p === 0 ? '#f4f6ff' : ['#e4e8f6', '#c8cee2', '#a8aec6', '#6c7290'][j]; });
    s.rect(1, 4, W - 2, 10, (i, j) => (j === 0 ? '#ffc65a' : j < 3 ? '#f39a24' : j < 8 ? '#3c4258' : j === 8 ? '#f39a24' : '#a85a10'));
    s.rect(3, 14, W - 6, 2, (i, j) => { const p = (i - f + 64) & 7; return p === 7 ? '#14161f' : j ? '#2a2e40' : '#565c78'; });
    for (let k = 0; k < 8; k++) {
      const cx = 11 + k * 22.6, cy = 8.5, ang = -f / 8 * Math.PI / 2;
      s.ell(cx, cy, 5, 5, (dx, dy) => { const r = Math.hypot(dx, dy); if (r > .86) return '#14161f'; if (r > .55) return dx + dy < -.3 ? '#fff27a' : '#ffd21e'; return '#1c2030'; });
      for (let q = 0; q < 4; q++) s.px(cx + Math.cos(ang + q * Math.PI / 2) * 2, cy + Math.sin(ang + q * Math.PI / 2) * 2, '#ffe98a');
      s.px(cx, cy, '#ffffff');
    }
    s.rect(0, 4, 1, 10, '#7a3c08'); s.rect(W - 1, 4, 1, 10, '#7a3c08');
  }
  s.save();
}

// ── 보물 상자 ── 0 닫힘, 1~3 열리는 중, 4~7 열린 채 금화가 반짝인다.
const WOOD = { o: '#2e1008', d: '#6e2c10', m: '#a8501a', l: '#d67a28', h: '#f2a848' }, GOLD = { o: '#7a4208', d: '#c47a10', m: '#ffb41e', l: '#ffd84a', h: '#fff6b8' };
const CW = 44, CH = 38;
function chestBody(s) {
  const x = 7, y = 21, w = 30, h = 15;
  s.rect(x, y, w, h, (i, j) => (j % 5 === 4 ? WOOD.d : i > w * .8 ? WOOD.m : j % 5 === 0 ? WOOD.l : mix(WOOD.l, WOOD.m, i / w)));
  s.box(x, y, w, h, WOOD.o);
  for (const bx of [x + 1, x + w - 5]) { s.rect(bx, y + 1, 4, h - 2, (i, j) => (i === 0 ? GOLD.l : i === 3 ? GOLD.d : GOLD.m)); s.px(bx + 1, y + 3, GOLD.h); s.px(bx + 1, y + h - 4, GOLD.h); }
  s.rect(x + 1, y + h - 2, w - 2, 1, WOOD.d);
}
function lock(s, y) { s.rect(18, y, 8, 7, (i, j) => (j === 0 ? GOLD.h : i === 0 ? GOLD.l : i === 7 || j === 6 ? GOLD.d : GOLD.m)); s.box(17, y - 1, 10, 9, WOOD.o); s.rect(21, y + 2, 2, 3, WOOD.o); }
function closedLid(s, lift) {
  const y0 = 10 - lift;
  for (let j = 0; j < 11; j++) { const inset = [4, 2, 1, 1, 0, 0, 0, 0, 0, 0, 0][j]; s.rect(7 + inset, y0 + j, 30 - inset * 2, 1, (i) => (j === 0 || j === 10 || i === 0 || i === 29 - inset * 2 ? WOOD.o : j < 3 ? WOOD.h : j < 6 ? WOOD.l : j === 6 ? WOOD.d : WOOD.m)); }
  for (const bx of [9, 31]) s.rect(bx, y0 + 1, 4, 9, (i, j) => (i === 0 ? GOLD.l : i === 3 ? GOLD.d : j < 2 ? GOLD.h : GOLD.m));
}
function openLid(s, rise) { // 뒤로 젖혀진 뚜껑. 안쪽이 보인다.
  const top = 21 - rise;
  for (let j = 0; j < rise; j++) {
    const t = j / rise, spread = Math.round((1 - t) * 2), x = 7 - spread, w = 30 + spread * 2;
    s.rect(x, top + j, w, 1, (i) => (j === 0 || i === 0 || i === w - 1 ? WOOD.o : j < 3 ? WOOD.h : i < 4 || i > w - 5 ? (j & 1 ? GOLD.m : GOLD.l) : t < .3 ? WOOD.l : (i % 7 === 0 ? '#1c0804' : mix('#5a2410', '#2a0e06', t))));
  }
}
const coinAt = (s, x, y, lit) => { s.ell(x, y, 2.6, 1.8, (dx, dy) => (Math.hypot(dx, dy) > .8 ? GOLD.o : dy < -.1 ? (lit ? GOLD.h : GOLD.l) : GOLD.m)); if (lit) s.px(x - 1, y - 1, '#ffffff'); };
function gold(s, amount, f) {
  for (let i = 0; i < 28; i++) {
    const hump = Math.sin((i + .5) / 28 * Math.PI), top = Math.round(hump * 9 * amount + Math.sin(i * 1.9) * .8);
    for (let j = 0; j <= top; j++) { const n = (i * 7 + j * 13 + (i ^ j)) % 11; s.px(8 + i, 22 - j, j === top ? GOLD.l : n < 2 ? GOLD.d : n < 6 ? GOLD.m : GOLD.l); }
  }
  if (amount < 1) return;
  [[13, 17], [19, 14], [26, 15], [31, 18], [22, 18], [16, 20], [28, 20]].forEach(([x, y], k) => coinAt(s, x + (f >= 0 && (k + f) % 4 === 0 ? 1 : 0), y - (f >= 0 && (k + f) % 4 === 1 ? 1 : 0), f >= 0 && (k * 3 + f) % 4 === 0));
}
const loose = (s, f) => [[4, 35], [9, 36], [35, 36], [40, 35], [38, 32]].forEach(([x, y], k) => coinAt(s, x, y - (f >= 0 && (k + f) % 4 === 2 ? 1 : 0), f >= 0 && (k + f) % 4 === 0));
{
  const s = new Sheet('milestone_chest', CW, CH, 8);
  s.cell(0); chestBody(s); closedLid(s, 0); lock(s, 18);
  s.cell(1); s.rect(9, 17, 26, 5, (i, j) => (j < 2 ? GOLD.h : '#ffffff')); chestBody(s); closedLid(s, 4); lock(s, 21);
  s.cell(2); openLid(s, 13); gold(s, .5, -1); chestBody(s); lock(s, 21);
  s.cell(3); openLid(s, 20); gold(s, 1, -1); chestBody(s); lock(s, 21);
  for (let f = 0; f < 4; f++) {
    s.cell(4 + f); openLid(s, 18); gold(s, 1, f); chestBody(s); lock(s, 21); loose(s, f);
    const [gx, gy] = [[14, 13], [29, 12], [22, 9], [33, 16]][f];
    for (const [dx, dy, a] of [[0, 0, 1], [1, 0, .9], [-1, 0, .9], [0, 1, .9], [0, -1, .9], [2, 0, .5], [-2, 0, .5], [0, 2, .5], [0, -2, .5]]) s.px(gx + dx, gy + dy, dx || dy ? GOLD.h : '#ffffff', a);
  }
  s.save();
}

// 클로버와 코인 뒤에서 숨 쉬듯 밝아지는 후광
for (const [name, color] of [['board_glow_green', '#5cff6a'], ['board_glow_gold', '#ffd23e']]) {
  const N = 40, s = new Sheet(name, N, N);
  for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) { const r = Math.hypot(x - 19.5, y - 19.5) / 20; if (r < 1) s.px(x, y, color, steps((1 - r) ** 1.6 * .9, 8)); }
  s.save();
}

// ── 배수 코인 ── 0번이 정면, 8장이 반 바퀴.
{
  const N = 34, s = new Sheet('milestone_coin', N, N, 8);
  for (let f = 0; f < 8; f++) {
    s.cell(f);
    const turn = Math.cos(f / 8 * Math.PI), half = Math.max(1.6, Math.abs(turn) * 15), rim = Math.min(Math.round(half), Math.round((1 - Math.abs(turn)) * 3)), c = 16.5;
    if (rim) s.ell(c + (f < 4 ? rim : -rim), c, half, 15, (dx, dy) => (Math.hypot(dx, dy) > .9 ? GOLD.o : GOLD.d));
    s.ell(c, c, half, 15, (dx, dy, x, y) => {
      const r = Math.hypot(dx, dy);
      if (r > .93) return GOLD.o;
      if (r > .78) return dx + dy < -.4 ? GOLD.h : dx + dy < .5 ? GOLD.l : GOLD.d;
      if (r > .7) return GOLD.d;
      return dither(Math.round(x), Math.round(y), .55 - dy * .5) ? '#ffc832' : '#f7a81a';
    });
    if (half > 6) for (let q = 0; q < 12; q++) s.px(c + Math.cos(q / 12 * 6.283) * half * .86, c + Math.sin(q / 12 * 6.283) * 13, GOLD.h);
  }
  s.save();
}
