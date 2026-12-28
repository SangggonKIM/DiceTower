// 보유 주사위 패널(점수판, 유리 전시대, 컨베이어 벨트, 보물 상자, 배수 코인): node Tools/Art/dice-board.mjs <출력 폴더>
// 실제 크기(1/2)로 그린다. 한 칸이 기준 해상도 2px이다.
// 윤곽선을 두르지 않는다. 가장자리는 같은 재료의 밝고 어두운 색으로만 나누고, 색은 패널 둘레의 초록 펠트·나무 테두리·황동 슬롯머신에서 가져온다.
import fs from 'node:fs';
import path from 'node:path';
import zlib from 'node:zlib';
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
const BRASS = ['#fff0b4', '#f4c652', '#d99a38', '#a86a28', '#7c4a20'];
const FELT = ['#4f8a78', '#2f6456', '#214a42', '#173630', '#102624'];
const softShadow = (s, x, y, w, alphas) => alphas.forEach((a, j) => s.rect(x + j, y + j, w - j * 2, 1, '#04120f', a));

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
// 숫자는 흰색·회색으로만 그린다. 색과 빛은 BoardCard 셰이더가 자리별 머티리얼(BoardOwned, BoardRemaining, BoardCapacity)로 입힌다.
function cards(name, w, h, dw, dh, t, ink, shade) {
  const s = new Sheet(name, w, h, 11);
  for (let v = 0; v <= 10; v++) {
    s.cell(v);
    s.rect(0, h - 3, w, 2, (i, j) => [FELT[1], FELT[2]][j]); s.rect(1, h - 1, w - 2, 1, FELT[3]);
    s.rect(0, 0, w, h - 3, (i, j) => mix(FELT[2], FELT[3], j / h));
    s.rect(1, 0, w - 2, 1, FELT[1]);
    for (const [cx, cy] of [[0, 0], [w - 1, 0], [0, h - 1], [w - 1, h - 1]]) s.data.fill(0, ((cy + s.oy) * s.w * s.cols + cx + s.ox) * 4, ((cy + s.oy) * s.w * s.cols + cx + s.ox) * 4 + 4);
    if (v < 10) digit(s, v, (w - dw) >> 1, h - 4 - dh - ((h - 7 - dh) >> 1), dw, dh, t, ink, shade);
      }
  s.save();
}
cards('board_card_big', 19, 27, 11, 17, 3, '#ffffff', '#d2d2d2');
cards('board_card_small', 12, 20, 8, 12, 2, '#ffffff', '#d2d2d2');
{
  const s = new Sheet('board_frame', 180, 37);
  s.rect(3, 5, 174, 30, (i, j) => mix(FELT[3], FELT[4], j / 30), (i, j) => ((i < 1 || i > 172) && j > 28 ? 0 : .9));
  softShadow(s, 4, 35, 172, [.3, .14]);
  s.rect(3, 4, 174, 4, (i, j) => (i % 29 === 7 && j < 2 ? BRASS[0] : BRASS[j + 1]));
  s.rect(4, 8, 172, 2, '#04120f', (i, j) => [.34, .16][j]);
  for (const cx of [3.5, 175.5]) s.ell(cx, 5.5, 3.2, 3.2, (dx, dy) => (dx + dy < -.75 ? BRASS[0] : dx + dy < -.1 ? BRASS[1] : dx + dy < .7 ? BRASS[2] : BRASS[3]));
  for (const x of [72, 108]) for (const y of [16, 24]) { s.rect(x - 1, y, 2, 2, BRASS[1]); s.px(x - 1, y, BRASS[0]); }
  s.save();
}
{
  // 카드를 매단 스프링. 둘레 2칸은 BoardSpring 셰이더가 빛을 번지게 할 자리다.
  const s = new Sheet('board_clip', 8, 14);
  s.rect(3, 2, 2, 2, (i) => BRASS[i + 1]);
  for (let y = 4; y < 12; y += 2) { s.rect(2, y, 4, 1, (i) => BRASS[[1, 0, 1, 2][i]]); s.px(y % 4 ? 2 : 5, y + 1, BRASS[3]); s.px(y % 4 ? 3 : 4, y + 1, BRASS[2]); }
  s.save();
}

// ── 전시대 ── 유리 0~29, 받침 29~65
const SW = 34, SH = 66, GLASS = 29;
{
  const s = new Sheet('showcase_stand', SW, SH);
  s.rect(3, 2, 28, GLASS - 2, (i, j) => mix('#1d4a48', '#12302f', j / GLASS), .5);
  s.rect(1, GLASS, 32, 4, (i, j) => (i < 1 || i > 30 ? BRASS[Math.min(4, j + 2)] : BRASS[j]));
  s.rect(3, GLASS + 4, 28, 28, (i, j) => (j === 0 ? '#5e3018' : i < 1 ? '#c0713a' : i < 2 ? '#a85e2e' : i > 26 ? '#743c1e' : mix('#9c5429', '#7c4120', j / 28)));
  s.rect(5, GLASS + 6, 24, 24, (i, j) => mix(FELT[4], FELT[3], j / 24));
  s.rect(1, SH - 5, 32, 3, (i, j) => BRASS[j + 2]);
  softShadow(s, 1, SH - 2, 32, [.34, .16]);
  s.save();
}
{ // 주사위 색을 입히는 빛: 받침 아래에서 위로 옅어지는 그라데이션, 받침대 줄, 유리 바닥.
  const s = new Sheet('showcase_tint', SW, SH), up = GLASS + 5;
  for (let y = up; y < SH - 5; y++) for (let x = 3; x < 31; x++) {
    const t = (y - up) / (SH - 5 - up), inside = x >= 6 && x < 28 && y > GLASS + 6 && y < GLASS + 29;
    s.px(x, y, '#ffffff', steps(t * t * (inside ? .5 : .8), 8));
  }
  s.rect(1, SH - 5, 32, 1, '#ffffff', .85); s.rect(2, SH - 4, 30, 1, '#ffffff', .55); s.rect(4, SH - 3, 26, 1, '#ffffff', .25);
  s.rect(4, GLASS, 26, 1, '#ffffff', (i) => .75 * Math.sin((i + .5) / 26 * Math.PI)); s.rect(6, GLASS + 1, 22, 1, '#ffffff', (i) => .4 * Math.sin((i + .5) / 22 * Math.PI));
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
{ // 테두리 대신 모서리 쪽이 살짝 밝아지는 것으로 유리를 보인다.
  const s = new Sheet('showcase_glass', SW, GLASS + 1);
  const PALE = '#d6fff0';
  s.rect(4, 1, 26, 2, PALE, (i, j) => (.16 + .1 * (1 - j)) * Math.sin((i + 1) / 28 * Math.PI));
  for (let j = 3; j < GLASS; j++) { const fade = .55 + .45 * Math.cos((j - 3) / (GLASS - 3) * Math.PI); s.px(3, j, PALE, .1 + .26 * fade); s.px(4, j, PALE, .12 * fade); s.px(30, j, PALE, .06 + .16 * fade); }
  for (let j = 0; j < 13; j++) { s.px(6 + ((13 - j) >> 1), 6 + j, '#ffffff', .34); s.px(7 + ((13 - j) >> 1), 6 + j, '#ffffff', .15); }
  for (let j = 0; j < 6; j++) s.px(25 + ((6 - j) >> 1), 18 + j, '#ffffff', .2);
  s.save();
}
{ // 전시대 주사위. 종류 색을 곱해 쓰도록 흑백으로 그린다.
  const N = 20, s = new Sheet('showcase_die', N, N), inside = (x, y) => x >= 1 && y >= 1 && x <= 18 && y <= 18 && !([1, 18].includes(x) && [1, 2, 17, 18].includes(y)) && !([1, 18].includes(y) && [2, 17].includes(x));
  for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) if (inside(x, y)) {
    const edge = x + y, low = !inside(x, y + 1) || !inside(x, y + 2) || !inside(x + 1, y), high = !inside(x, y - 1) || !inside(x - 1, y);
    s.px(x, y, high && edge < 26 ? '#ffffff' : low ? '#b4b4bc' : mix('#f2f2f4', '#dcdce2', edge / 36));
  }
  for (const x of [5, 13]) for (const y of [4, 9, 14]) { s.rect(x, y, 2, 2, '#55555f'); s.px(x, y, '#44444e'); s.rect(x, y + 2, 2, 1, '#ffffff', .55); }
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
  const TREAD = ['#8db8a6', '#6c9a8a', '#4f7c6f', '#3b6258'];
  for (let f = 0; f < 8; f++) {
    s.cell(f);
    s.rect(2, 0, W - 4, 4, (i, j) => { const p = (i + f) & 7; return p === 7 ? TREAD[Math.min(3, j + 2)] : p === 0 && j < 2 ? '#b4d8c4' : TREAD[j]; });
    s.rect(1, 4, W - 2, 10, (i, j) => (j < 2 ? BRASS[j + 1] : j === 2 ? BRASS[3] : j < 8 ? mix(FELT[2], FELT[3], (j - 3) / 5) : j === 8 ? BRASS[2] : BRASS[3]));
    softShadow(s, 3, 14, W - 6, [.4, .24, .1]);
    for (let k = 0; k < 8; k++) {
      const cx = Math.round(11 + k * 22.6), cy = 9, ang = -f / 8 * Math.PI / 2;
      s.ell(cx, cy, 4, 4, (dx, dy) => { const r = Math.hypot(dx, dy); if (r > .55) return dx + dy < -.5 ? BRASS[0] : dx + dy < .4 ? BRASS[1] : BRASS[2]; return BRASS[4]; });
      for (let q = 0; q < 4; q++) s.px(cx + Math.cos(ang + q * Math.PI / 2) * 2, cy + Math.sin(ang + q * Math.PI / 2) * 2, BRASS[1]);
      s.px(cx, cy, BRASS[0]);
    }
  }
  s.save();
}

// ── 보물 상자 ── 0 닫힘, 1~3 열리는 중, 4~7 열린 채 금화가 반짝인다.
const WOOD = { d: '#7a3c1c', m: '#a4562a', l: '#c8763a', h: '#e89c54' }, GOLD = { d: '#cf8a22', m: '#f4b034', l: '#ffd45c', h: '#fff2b0' };
const CW = 44, CH = 38;
function chestBody(s) {
  const x = 7, y = 21, w = 30, h = 15;
  softShadow(s, 5, 36, 34, [.36, .18]);
  s.rect(x, y, w, h, (i, j) => (j % 5 === 4 ? WOOD.d : mix(mix(j % 5 === 0 ? WOOD.h : WOOD.l, WOOD.m, i / w), WOOD.d, i > w - 3 ? .5 : j / h * .3)));
  for (const bx of [x, x + w - 4]) { s.rect(bx, y, 4, h, (i, j) => mix(i === 0 ? GOLD.l : i === 3 ? GOLD.d : GOLD.m, GOLD.d, j / h * .5)); s.px(bx + 1, y + 2, GOLD.h); s.px(bx + 1, y + h - 4, GOLD.h); }
}
function lock(s, y) { s.rect(18, y, 8, 7, (i, j) => (j === 0 ? GOLD.h : i === 0 ? GOLD.l : i === 7 || j === 6 ? GOLD.d : GOLD.m)); s.rect(18, y + 7, 8, 1, WOOD.d, .7); s.rect(21, y + 2, 2, 3, '#6a3414'); }
function closedLid(s, lift) {
  const y0 = 10 - lift;
  for (let j = 0; j < 11; j++) { const inset = [4, 2, 1, 1, 0, 0, 0, 0, 0, 0, 0][j], w = 30 - inset * 2; s.rect(7 + inset, y0 + j, w, 1, (i) => (j === 10 ? WOOD.d : mix(j < 2 ? WOOD.h : j < 6 ? WOOD.l : j === 6 ? WOOD.d : WOOD.m, WOOD.d, i > w - 3 ? .5 : i / w * .25))); }
  for (const bx of [7, 33]) s.rect(bx, y0 + (bx === 7 ? 4 : 4), 4, 6, (i, j) => (i === 0 ? GOLD.l : i === 3 ? GOLD.d : j < 1 ? GOLD.h : GOLD.m));
  for (const bx of [8, 33]) s.rect(bx, y0 + 2, 3, 2, (i, j) => (j === 0 ? GOLD.h : GOLD.l));
}
function openLid(s, rise) { // 뒤로 젖혀진 뚜껑. 안쪽이 보인다.
  const top = 21 - rise;
  for (let j = 0; j < rise; j++) {
    const t = j / rise, spread = Math.round((1 - t) * 2), x = 7 - spread, w = 30 + spread * 2, trim = j === 0 ? 1 : 0;
    s.rect(x + trim, top + j, w - trim * 2, 1, (i) => (j < 2 ? WOOD.h : i < 4 || i > w - 5 ? (j & 1 ? GOLD.m : i < 1 ? GOLD.h : GOLD.l) : t < .3 ? WOOD.l : (i % 7 === 0 ? '#5a2a16' : mix('#7c3c1e', '#542612', t))));
  }
}
const coinAt = (s, x, y, lit) => { s.ell(x, y, 2.6, 1.8, (dx, dy) => (Math.hypot(dx, dy) > .8 && dy > 0 ? GOLD.d : dy < -.1 ? (lit ? GOLD.h : GOLD.l) : GOLD.m)); if (lit) s.px(x - 1, y - 1, '#ffffff'); };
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

// 아이템 클로버에서 바깥 윤곽선만 벗긴다.
{
  const png = fs.readFileSync(path.join(OUT, '../Items/Clover.png')), chunks = [];
  let at = 8, width = 0, height = 0;
  while (at < png.length) { const size = png.readUInt32BE(at), type = png.toString('latin1', at + 4, at + 8), body = png.subarray(at + 8, at + 8 + size); if (type === 'IHDR') { width = body.readUInt32BE(0); height = body.readUInt32BE(4); if (body[8] !== 8 || body[9] !== 6) throw new Error('Clover.png는 8비트 RGBA여야 한다'); } if (type === 'IDAT') chunks.push(body); at += size + 12; }
  const raw = zlib.inflateSync(Buffer.concat(chunks)), stride = width * 4, art = Buffer.alloc(stride * height);
  for (let y = 0; y < height; y++) for (let i = 0; i < stride; i++) {
    const left = i > 3 ? art[y * stride + i - 4] : 0, up = y ? art[(y - 1) * stride + i] : 0, corner = y && i > 3 ? art[(y - 1) * stride + i - 4] : 0, p = left + up - corner;
    const pa = Math.abs(p - left), pb = Math.abs(p - up), pc = Math.abs(p - corner), paeth = pa <= pb && pa <= pc ? left : pb <= pc ? up : corner;
    art[y * stride + i] = raw[y * (stride + 1) + 1 + i] + [0, left, up, (left + up) >> 1, paeth][raw[y * (stride + 1)]];
  }
  const s = new Sheet('board_clover', width, height), shown = (x, y) => x >= 0 && y >= 0 && x < width && y < height && art[(y * width + x) * 4 + 3] > 127;
  for (let y = 0; y < height; y++) for (let x = 0; x < width; x++) if (shown(x, y)) {
    const [r, g, b] = art.subarray((y * width + x) * 4), isRim = !shown(x - 1, y) || !shown(x + 1, y) || !shown(x, y - 1) || !shown(x, y + 1);
    if (!(isRim && r + g + b < 200)) s.px(x, y, r + g + b < 130 ? '#1f6a2c' : [r, g, b]);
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
    if (rim) s.ell(c + (f < 4 ? rim : -rim), c, half, 15, (dx, dy) => (dy < 0 ? GOLD.d : '#b0701c'));
    s.ell(c, c, half, 15, (dx, dy, x, y) => {
      const r = Math.hypot(dx, dy);
      if (r > .78) return dx + dy < -.4 ? GOLD.h : dx + dy < .5 ? GOLD.l : GOLD.d;
      if (r > .7) return dx + dy < 0 ? GOLD.d : GOLD.m;
      return dither(Math.round(x), Math.round(y), .55 - dy * .5) ? '#ffc832' : '#f7a81a';
    });
    if (half > 6) for (let q = 0; q < 12; q++) s.px(c + Math.cos(q / 12 * 6.283) * half * .86, c + Math.sin(q / 12 * 6.283) * 13, GOLD.h);
  }
  s.save();
}
