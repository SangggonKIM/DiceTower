// 로그인 배경 생성기: node Tools/Art/login-bg.mjs <출력.png>
// 움직임 시트: node Tools/Art/login-bg.mjs --anim <출력 폴더> (정지 배경 위에 겹치는 프레임, 배치 정보는 표준 출력)
// 플레이어 자리에서 테이블 건너편을 올려다보는 시점. 바닥에 놓인 원과 카드는 세로로 K배 눌린다.
import { W, H, col, glow, tag, aux, pen, C, mix, hash, px, dark, rect, ell, blur, bloom, quantize, writePng, writeSheet } from './pixel-canvas.mjs';

const K = .66;
const clamp = (v, a = 0, b = 1) => Math.max(a, Math.min(b, v));
const RAIL_Y = 334;
const FRAMES = 48, FPS = 15, TURN = Math.PI * 2;
const PART = { CHIP: 1, GLASS: 2, INK: 3, INK_BLACK: 4, PIP: 5, PIP_RED: 6 };
let frameNo = null; // null이면 정지 그림(연기 없음, 얼음 고정)
function marked(part, index, draw) { [pen.tag, pen.aux] = [part, index]; draw(); [pen.tag, pen.aux] = [0, 0]; }

function blend(x, y, c, a) {
  x = Math.round(x); y = Math.round(y);
  if (x < 0 || y < 0 || x >= W || y >= H) return;
  const i = (y * W + x) * 3, p = C(c);
  for (let k = 0; k < 3; k++) col[i + k] += (p[k] - col[i + k]) * a;
  if (pen.tag) tag[i / 3] = pen.tag;
}

function shadow(cx, cy, rx, ry) {
  for (let y = Math.floor(cy - ry); y <= cy + ry; y++) for (let x = Math.floor(cx - rx); x <= cx + rx; x++) {
    const d = ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2;
    if (d < 1) dark(x, y, d < .68 ? .45 : .7);
  }
}

// 원점 o와 두 변 u, v로 정한 평행사변형을 (a, b) 0~1 좌표로 칠한다. paint가 null이면 비운다.
function quad(o, u, v, paint) {
  const det = u[0] * v[1] - u[1] * v[0], xs = [0, u[0], v[0], u[0] + v[0]], ys = [0, u[1], v[1], u[1] + v[1]];
  for (let y = Math.floor(o[1] + Math.min(...ys)); y <= o[1] + Math.max(...ys); y++) for (let x = Math.floor(o[0] + Math.min(...xs)); x <= o[0] + Math.max(...xs); x++) {
    const dx = x - o[0], dy = y - o[1], a = (dx * v[1] - dy * v[0]) / det, b = (dy * u[0] - dx * u[1]) / det;
    if (a >= 0 && a < 1 && b >= 0 && b < 1) { const c = paint(a, b, x, y); if (c) px(x, y, c); }
  }
}

function felt() {
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    const light = clamp(1.05 - Math.hypot((x - 320) / 390, (y - 150) / 235) ** 1.7);
    px(x, y, mix('#07503e', '#17a862', light * .8 + (hash(x >> 1, y >> 1) - .5) * .2));
  }
}

function rail() {
  for (let x = 0; x < W; x++) {
    const top = RAIL_Y, light = 1 - Math.abs(x - 300) / 420;
    for (let k = 1; k <= 5; k++) dark(x, top - k, .5 + k * .08);
    for (let y = top; y < H; y++) {
      const d = y - top, grain = hash((x + Math.round(Math.sin(y * 1.7) * 9)) >> 4, y);
      let c;
      if (d < 1) c = C('#4a1a20');
      else if (d < 3) c = mix('#c8683c', '#ffc878', light);
      else if (d < 4) c = C('#5c1c24');
      else if (d < 15) c = mix(mix('#8c3c28', '#d8784a', light * .8), '#7c3028', d < 6 ? 0 : (d - 6) / 11 + (grain > .78 ? .3 : 0));
      else if (d < 16) c = C('#ffa468');
      else if (d < 17) c = C('#a84c30');
      else c = mix('#6c2826', '#2c0e18', (d - 17) / 13 + (grain > .8 ? .22 : 0));
      px(x, y, c);
    }
  }
}

const CHIP = {
  red: ['#e02c3c', '#ff6a5c', '#8c1030', '#fff0d8'],
  blue: ['#2a80f0', '#62b4ff', '#16409c', '#fff0d8'],
  gold: ['#ffb81c', '#ffe36a', '#b8600c', '#fff8e0'],
};
const CHIP_RX = 20, CHIP_RY = CHIP_RX * K, CHIP_T = 6;
function chipStack(cx, base, n, kind, seed) {
  const [main, bright, deep, mark] = CHIP[kind];
  shadow(cx + 6, base + 3, CHIP_RX + 6, CHIP_RY + 3);
  const stripe = (angle, turn) => (((angle / Math.PI * 4 + turn) % 1) + 1) % 1 < .42;
  for (let i = 0; i < n; i++) {
    const x0 = cx + (i ? Math.round((hash(seed, i) - .5) * 3) : 0), y0 = base - i * CHIP_T, turn = hash(i, seed + 5);
    for (let x = x0 - CHIP_RX; x <= x0 + CHIP_RX; x++) {
      const t = (x - x0) / (CHIP_RX + .3), edge = Math.round(y0 + CHIP_RY * Math.sqrt(1 - t * t)), on = stripe(Math.acos(t), turn);
      const tone = on ? mix(mark, '#a08098', clamp(t * .6 + .3)) : mix(main, deep, clamp(t * .7 + .3));
      for (let k = 0; k < CHIP_T; k++) px(x, edge - k, k === 0 ? mix(deep, '#180818', .6) : k === CHIP_T - 1 ? mix(tone, on ? '#ffffff' : bright, .5) : tone);
    }
    const y1 = y0 - CHIP_T;
    ell(x0, y1, CHIP_RX, CHIP_RY, (dx, dy) => {
      const r = Math.hypot(dx, dy), lit = clamp(.45 - dx * .3 - dy * .45);
      if (r > .93) return mix(main, bright, dy < 0 ? .9 : .5);
      if (r > .7) return stripe(Math.atan2(dy, dx), turn) ? mix('#d8c4d0', '#ffffff', lit + .3) : mix(main, bright, lit * .5);
      if (r > .62) return C(deep);
      if (r > .55) return C(mark);
      return mix(main, bright, lit * .6);
    });
    if (i === n - 1) quad([x0 - 6, y1 - 5], [13, 0], [0, 11], (a, b) => suitAt('d', a * 2 - 1, b * 2 - 1) ? C(mark) : null);
  }
}

// 무늬와 글자는 회전해도 계단이 깨끗하도록 비트맵 대신 수식으로 판정한다. 좌표 범위 -1~1.
function suitAt(kind, x, y) {
  if (kind === 'd') return Math.abs(x) * 1.15 + Math.abs(y) < .95;
  if (kind === 's') return (y > 0 && y < 1 && Math.abs(x) < (y > .72 ? .42 : .15)) || Math.hypot(Math.abs(x) - .48, y - .12) < .46 || (y > -1 && y < .12 && Math.abs(x) < (y + 1) * .8);
  return Math.hypot(Math.abs(x) - .46, y + .38) < .5 || (y > -.3 && y < .98 && Math.abs(x) < .93 * (1 - (y + .12) / 1.1) ** .85);
}
const toSegment = (x, y, [x0, y0, x1, y1]) => { const dx = x1 - x0, dy = y1 - y0, t = clamp(((x - x0) * dx + (y - y0) * dy) / (dx * dx + dy * dy)); return Math.hypot(x - x0 - t * dx, y - y0 - t * dy); };
const LETTER = {
  A: (x, y) => [[0, 13, 4.5, 0], [4.5, 0, 9, 13], [2, 8.6, 7, 8.6]].some(s => toSegment(x, y, s) < 1.35),
  Q: (x, y) => Math.abs(Math.hypot((x - 4.5) / 4.4, (y - 6) / 6) - 1) < .27 || toSegment(x, y, [5, 8.5, 9, 13]) < 1.3,
};

const CARD_W = 54, CARD_H = 76;
function queen(x, y) {
  if (y > CARD_H / 2) { x = CARD_W - x; y = CARD_H - y; }
  const mx = x - 27;
  if (y < 15 && y > 10 - Math.abs(((mx + 20.5) % 5) - 2.5) * 1.6 + 3 && Math.abs(mx) < 7.5) return y > 13 ? '#b8600c' : '#ffb81c';
  if (Math.hypot(mx, (y - 20) * .9) < 5.6 && y >= 15) {
    if (Math.abs(y - 19.5) < .9 && Math.abs(Math.abs(mx) - 2.4) < 1) return '#241838';
    if (Math.abs(y - 23.4) < .8 && Math.abs(mx) < 1.6) return '#e01c34';
    return mx > 2.6 ? '#f0b090' : '#ffdcb8';
  }
  if (Math.abs(mx) < 9.5 && y >= 14 && y < 29 && Math.hypot(mx / 9.5, (y - 21) / 9) < 1) return mx < -5 ? '#e08030' : '#a8481c';
  if (y > 26 && Math.abs(mx) < 8 + (y - 26) * 1.1) {
    if (Math.abs(mx) < 2.2) return '#ffb81c';
    if (Math.abs(mx) - (y - 26) * .7 < 4) return (Math.floor(y / 2.5) % 2) ? '#2a80f0' : '#1c44b4';
    return Math.abs(mx) - (y - 26) * .7 < 6 ? '#ffe070' : '#d01c34';
  }
  return null;
}
function cardFace(rank, suit) {
  const ink = suit === 'h' ? '#d81430' : '#1c1430';
  return (x, y) => {
    let X = x, Y = y;
    if (Y > CARD_H / 2) { X = CARD_W - X; Y = CARD_H - Y; }
    if (LETTER[rank](X - 4, Y - 5)) return ink;
    if (suitAt(suit, (X - 8.5) / 6, (Y - 27) / 8.5)) return ink;
    if (rank === 'A') {
      const u = (x - 27) / 13, v = (y - 38) / 19;
      return suitAt(suit, u, v) ? (Math.hypot(u + .45, v - .1) < .17 ? '#7c68a8' : ink) : null;
    }
    if (x > 15 && x < 39 && y > 7 && y < 69) {
      if (x < 16.4 || x > 37.6 || y < 8.6 || y > 67.4) return '#2a50b0';
      return queen(x, y) ?? '#fff0d0';
    }
    return null;
  };
}
function cardBack(x, y) {
  const dx = Math.abs(x - CARD_W / 2), dy = Math.abs(y - CARD_H / 2);
  if (dx > 22.5 || dy > 33.5) return null;
  if (dx > 20.5 || dy > 31.5) return '#c01c34';
  if (dx > 18.8 || dy > 29.8) return '#ffb0a0';
  const d = dx + dy * .8;
  if (d < 5) return '#ffe070';
  if (d < 12) return d > 10 ? '#ffb0a0' : '#8c1030';
  return ((x + y * .8 + 100) % 8 < 1.7) || ((x - y * .8 + 100) % 8 < 1.7) ? '#ff8478' : '#c01c34';
}
function card(cx, cy, degrees, paint, layer = 0) {
  const r = degrees * Math.PI / 180, ux = [Math.cos(r) * CARD_W, Math.sin(r) * CARD_W * K], uy = [-Math.sin(r) * CARD_H, Math.cos(r) * CARD_H * K];
  const o = [cx - (ux[0] + uy[0]) / 2, cy - (ux[1] + uy[1]) / 2];
  const shape = (dx, dy, fill) => quad([o[0] + dx, o[1] + dy], ux, uy, (a, b, px0, py0) => {
    const x = a * CARD_W, y = b * CARD_H, qx = Math.max(4 - x, x - CARD_W + 4, 0), qy = Math.max(4 - y, y - CARD_H + 4, 0);
    return Math.hypot(qx, qy) > 4 ? null : fill(x, y, px0, py0);
  });
  if (!layer) shape(5, 5, (x, y, X, Y) => { dark(X, Y, .5); return null; });
  shape(0, 1, () => C('#8c7490'));
  shape(0, 0, (x, y) => {
    const ink = paint(x, y);
    pen.tag = !ink || ink === '#fff0d0' ? 0 : ink === '#1c1430' || ink === '#7c68a8' ? PART.INK_BLACK : PART.INK;
    return C(ink ?? (x + y > 108 ? '#ece0ec' : '#fffdf4'));
  });
  pen.tag = 0;
}
function deck(cx, cy, degrees) {
  for (let i = 0; i < 10; i++) card(cx + Math.round((hash(i, 3) - .5) * 3), cy - i * 2, degrees + (hash(i, 9) - .5) * 3, cardBack, i);
}

const PIPS = { 1: [[1, 1]], 2: [[0, 0], [2, 2]], 3: [[0, 0], [1, 1], [2, 2]], 4: [[0, 0], [2, 0], [0, 2], [2, 2]], 5: [[0, 0], [2, 0], [1, 1], [0, 2], [2, 2]], 6: [[0, 0], [0, 1], [0, 2], [2, 0], [2, 1], [2, 2]] };
function die(cx, cy, degrees, [top, left, right], s = 25) {
  const r = degrees * Math.PI / 180, e = [Math.cos(r) * s, Math.sin(r) * s * K], f = [-Math.sin(r) * s, Math.cos(r) * s * K], h = s * .74;
  // 가장 앞쪽 꼭짓점 기준으로 왼쪽/오른쪽 옆면을 잡는다
  const near = [cx + (e[0] + f[0]) / 2, cy + (e[1] + f[1]) / 2], far = [cx - (e[0] + f[0]) / 2, cy - (e[1] + f[1]) / 2 - h];
  const face = (o, u, v, n, base, edge) => quad(o, u, v, (a, b) => {
    const pip = PIPS[n].some(([i, j]) => Math.hypot(a - .24 - i * .26, b - .24 - j * .26) < (n === 1 ? .17 : .115));
    pen.tag = !pip ? 0 : n === 1 ? PART.PIP_RED : PART.PIP;
    if (pip) return C(n === 1 ? '#e01c34' : '#241838');
    return C(a < .07 || b < .07 ? edge : base);
  });
  face([near[0] - e[0], near[1] - e[1] - h], e, [0, h], left, '#d8c8e8', '#f4ecff');
  face([near[0], near[1] - h], [-f[0], -f[1]], [0, h], right, '#a084c0', '#c8b0e0');
  face(far, e, f, top, '#f8f4ff', '#ffffff');
  pen.tag = 0;
}
function dice() {
  shadow(552, 306, 58, 24);
  die(560, 281, 38, [2, 6, 3]);
  die(516, 294, 52, [5, 1, 4]);
  die(592, 303, 24, [6, 4, 2]);
  die(550, 312, 40, [3, 5, 1]);
}

function ashtray(cx, cy) {
  const rx = 41, ry = rx * K;
  shadow(cx + 7, cy + 10, rx + 7, ry + 5);
  for (let k = 10; k >= 0; k--) ell(cx, cy + k, rx - k * .35, ry - k * .25, dx => mix(k > 8 ? '#141028' : '#4c3c78', '#1c1438', clamp(Math.abs(dx + .35))));
  ell(cx, cy, rx, ry, (dx, dy) => mix('#b8a0e0', '#54407c', clamp(.5 + dx * .35 + dy * .4)));
  ell(cx, cy, rx - 1.5, ry - 1.2, (dx, dy) => mix('#8468b4', '#443064', clamp(.5 + dx * .4 + dy * .4)));
  ell(cx, cy + 1.5, rx - 7, ry - 5.5, '#9c80cc');
  ell(cx, cy, rx - 8, ry - 6, (dx, dy) => mix('#1c1434', '#3c2c5c', clamp(.4 + dy * .8)));
  ell(cx + 1, cy + 4, rx - 13, ry - 11, '#2c2048');
  for (let i = 0; i < 70; i++) { // 재
    const a = hash(i, 1) * 6.283, d = Math.sqrt(hash(i, 2));
    rect(Math.round(cx + 8 + Math.cos(a) * d * 15), Math.round(cy + 4 + Math.sin(a) * d * 6), 2, 1, ['#6c6078', '#9c90a8', '#c8bcd0', '#4c4058'][i % 4]);
  }
}

function emberHeat(x, y, root) {
  const f = frameNo ?? 0, h = hash(x >> 1, y >> 1), pulse = .5 + .5 * Math.sin(TURN * (f / FRAMES * (2 + Math.floor(hash(y, x) * 4)) + h));
  return clamp(.12 + root * .3 + h * .3 + pulse * .38);
}

function cigar(x0, y0, x1, y1, r) {
  const L = Math.hypot(x1 - x0, y1 - y0), ux = (x1 - x0) / L, uy = (y1 - y0) / L;
  for (let y = Math.floor(Math.min(y0, y1) - r); y <= Math.max(y0, y1) + r + 7; y++) for (let x = Math.floor(Math.min(x0, x1) - r); x <= Math.max(x0, x1) + r + 5; x++) {
    const t = clamp((x - 4 - x0) * ux + (y - 7 - y0) * uy, 0, L);
    if (Math.hypot(x - 4 - x0 - ux * t, y - 7 - y0 - uy * t) < r) dark(x, y, .55);
  }
  for (let y = Math.floor(Math.min(y0, y1) - r); y <= Math.max(y0, y1) + r; y++) for (let x = Math.floor(Math.min(x0, x1) - r); x <= Math.max(x0, x1) + r; x++) {
    const t = (x - x0) * ux + (y - y0) * uy, s = -(x - x0) * uy + (y - y0) * ux, bend = t < 7 ? Math.sqrt(1 - ((7 - t) / 7.5) ** 2) : 1;
    if (t < 0 || t > L + Math.sqrt(Math.max(0, r * r - s * s)) * .35 || Math.abs(s) > r * bend) continue;
    const v = s / r * (Math.sign(ux) || 1), shade = clamp((v + .7) / 1.7);
    let c = mix('#c87840', '#4c1c18', shade), e = 0;
    if (v > -.62 && v < -.34) c = C('#f0a868');
    if (Math.abs((t * .55 + v * 2.2) % 5) < .5) c = mix(c, '#3c1414', .45);
    if (t > 14 && t < 24) c = t < 15.5 || t > 22.5 ? mix('#ffe48c', '#b8600c', shade) : mix('#f03c48', '#7c0c28', shade);
    if (Math.abs(t - 19) + Math.abs(v + .1) * 4 < 2.4) c = C('#ffe070');
    if (t > L - 9) c = mix('#d8ccd8', '#6c6078', shade + (hash(x, y) - .5) * .5);
    const heat = emberHeat(x, y, clamp((L - t) / 9));
    if (t > L - 11 && t <= L - 9) { c = mix('#e8401c', '#ffe060', heat); e = .5 + heat * .7; }
    else if (t > L - 9 && heat > .52) { c = mix('#d83418', '#ffd24c', (heat - .52) * 2.4); e = heat; }
    px(x, y, c, e);
  }
}

function smoke(x0, y0) {
  const puff = new Float32Array(W * H * 3);
  const strands = [[0, 1, 0, 158], [2.1, .8, 3, 135], [4, .7, -4, 112]], drift = TURN * frameNo / FRAMES;
  for (const [phase, strength, lean, height] of strands) for (let t = 0; t < height; t += .5) {
    const k = t / height, sway = 2 + k * 14, x = x0 + Math.sin(t / 27 + phase - drift) * sway * Math.min(1, t / 25) + lean * k * 3 + k * 5, width = 1.2 + k * 6;
    const puffing = .78 + .22 * Math.sin(t / 13.5 + phase * 2 - drift * 2);
    for (let i = -width; i <= width; i++) {
      const X = Math.round(x + i), Y = Math.round(y0 - t);
      if (X >= 0 && X < W && Y >= 0) { const j = (Y * W + X) * 3; puff[j] = Math.max(puff[j], strength * puffing * (1 - k) ** .8 * (.55 + .45 * Math.abs(i / width))); }
    }
  }
  const soft = blur(puff, 1);
  // 단계로 끊어 칠해야 흐릿한 그라데이션이 아니라 픽셀 연기로 보인다
  for (let i = 0; i < W * H; i++) { const a = Math.round(soft[i * 3] * 10) / 10; if (a > 0) blend(i % W, i / W | 0, '#f0ecff', a * .85); }
}

function whisky(cx, top) {
  const height = 52, r0 = 28, r1 = 23, level = 21, at = k => r0 + (r1 - r0) * k / height;
  shadow(cx + 9, top + height + 4, r1 + 10, r1 * K + 4);
  const wall = (from, to, paint) => {
    for (let y = Math.floor(top + from - r0 * K); y <= top + to + r1 * K; y++) for (let x = cx - r0; x <= cx + r0; x++) {
      const k = clamp(y - top, from, to), r = at(k), t = (x - cx) / (r + .3);
      if (Math.abs(t) > 1) continue;
      const bulge = r * K * Math.sqrt(1 - t * t);
      if (y - top > to + bulge || y - top < from - bulge) continue;
      paint(x, y, t, clamp((y - top - bulge) / height));
    }
  };
  wall(0, height, (x, y, t) => blend(x, y, Math.abs(t) > .88 ? '#c8f0f0' : '#50988c', Math.abs(t) > .88 ? .7 : .38));
  wall(level, height - 5, (x, y, t, k) => px(x, y, mix(mix('#ffb42c', '#a8400c', clamp(Math.abs(t + .25) * .9)), '#6c200c', clamp(k - .55)), .1));
  // 아래쪽 컷팅 무늬
  wall(height - 23, height - 5, (x, y, t) => {
    const s = Math.asin(clamp(t, -1, 1)) * 5.2, d = Math.abs(((s + y * .16 + 40) % 2) - 1), q = Math.abs(((s - y * .16 + 40) % 2) - 1), low = y - top - r1 * K * Math.sqrt(1 - t * t);
    if (low < height - 25) return;
    if (d < .16 || q < .16) blend(x, y, t < .1 ? '#ffe894' : '#e88430', .85); else if (d + q < .8) blend(x, y, '#6c200c', .4);
  });
  wall(height - 4, height, (x, y, t) => { const low = y - top - r1 * K * Math.sqrt(1 - t * t); if (low > height - 6) px(x, y, low > height - 1 ? C('#3c6c74') : mix('#e8ffff', '#589ca0', clamp(Math.abs(t + .3)))); });
  const surface = at(level);
  ell(cx, top + level, surface - 1, (surface - 1) * K, (dx, dy) => Math.hypot(dx, dy) > .93 ? '#ffe48c' : mix('#ffc848', '#d8701c', clamp(.5 + dx * .4 - dy * .4)), .12);
  iceCube(cx - 8, top + level + 1, 18, 28, 7 + bob(0)); iceCube(cx + 9, top + level + 4, 16, 58, 7 + bob(.42));
  // 앞쪽 유리: 세로 반사광과 테두리
  for (let y = 9; y < height - 2; y++) {
    const k = y + 8, w = at(k); blend(cx - w * .8, top + k, '#ffffff', .75); blend(cx - w * .8 + 1, top + k, '#ffffff', .75); blend(cx - w * .62, top + k + 2, '#ffffff', .3); blend(cx + w * .84, top + k - 1, '#ffffff', .4);
  }
  for (let y = -20; y <= 20; y++) for (let x = -r0; x <= r0; x++) {
    const d = Math.hypot(x / (r0 + .3), y / (r0 * K + .3));
    if (d <= 1 && d > .9) px(cx + x, top + y, y < 0 ? (x < 6 ? '#e8ffff' : '#a0d8d8') : x < -4 ? '#ffffff' : '#c0ecec', x < 0 ? .12 : 0);
  }
}
const bob = phase => frameNo === null ? 0 : Math.round(Math.sin(TURN * (frameNo / FRAMES * 2 + phase)) * 2.4);
function iceCube(cx, cy, s, degrees, h) {
  const r = degrees * Math.PI / 180, e = [Math.cos(r) * s, Math.sin(r) * s * K], f = [-Math.sin(r) * s, Math.cos(r) * s * K];
  const far = [cx - (e[0] + f[0]) / 2, cy - (e[1] + f[1]) / 2 - h];
  quad([far[0] + f[0], far[1] + f[1]], e, [0, h], () => C('#f0b468')); quad([far[0] + e[0] + f[0], far[1] + e[1] + f[1]], [-f[0], -f[1]], [0, h], () => C('#d08038'));
  quad(far, e, f, (a, b) => C(a < .12 || b < .12 ? '#ffffff' : a + b > 1.45 ? '#ffd8a0' : '#fff0d0'));
}

const GLASS = { x: 144, y: 262 }, TIP = { x: 60, y: 281 };
function drawTable(f) {
  frameNo = f; glow.fill(0); tag.fill(0); aux.fill(0);
  felt(); rail();
  [[33, 60, 7, 'red'], [79, 58, 6, 'red'], [57, 84, 5, 'red'], [127, 42, 2, 'blue'], [158, 64, 2, 'blue'], [212, 56, 4, 'gold']]
    .forEach(([x, y, n, kind], i) => marked(PART.CHIP, i, () => chipStack(x, y, n, kind, i + 1)));
  [() => card(449, 48, 24, cardBack), () => card(528, 38, -14, cardFace('Q', 'h')), () => card(551, 96, 9, cardFace('A', 's')), () => deck(605, 52, 4)]
    .forEach((draw, i) => marked(0, i, draw));
  ashtray(54, 286); cigar(9, 316, 58, 283, 6.2);
  marked(PART.GLASS, 0, () => whisky(GLASS.x, GLASS.y));
  dice();
  if (f !== null) smoke(TIP.x + 1, TIP.y - 4);
}

// 게임 화면보다는 덜 어둡게: 바탕을 #0a0a1a 쪽으로 누르고 발광은 남긴다.
function dim() {
  const base = C('#0a0a1a');
  for (let i = 0; i < W * H; i++) {
    const j = i * 3, edge = clamp(Math.hypot((i % W - 320) / 400, ((i / W | 0) - 170) / 250)), keep = .64 - edge ** 2 * .12;
    const l = col[j] * .3 + col[j + 1] * .59 + col[j + 2] * .11;
    for (let k = 0; k < 3; k++) col[j + k] = Math.min(255, base[k] * (1 - keep) + (l + (col[j + k] - l) * .9) * keep * (k === 2 ? 1.1 : .97) + Math.min(255, glow[j + k]) * .3);
  }
}

// 이하 --anim. 각 시트의 paint(f, put)가 put(픽셀, 색, 섞는 비율, 빛 세기)로 불을 켠다.
const wave = t => .5 + .5 * Math.cos(t * TURN);
const rawAt = (raw, i) => [raw[i * 3], raw[i * 3 + 1], raw[i * 3 + 2]];
function eachPart(s, parts, paint) {
  for (let y = s.y; y < s.y + s.h; y++) for (let x = s.x; x < s.x + s.w; x++) { const i = y * W + x; if (parts.includes(tag[i])) paint(i, x, y); }
}
// 비스듬한 빛줄기: 굵은 줄 하나와 뒤따르는 가는 줄 하나
function sweep(s, part, f, from, to, raw, put) {
  if (f < from || f > to) return;
  const head = -14 + (s.w + s.h * .5 + 34) * (f - from) / (to - from);
  eachPart(s, [part], (i, x, y) => {
    const d = head - (x - s.x + (y - s.y) * .5), light = Math.abs(d) < 3.5 ? 1 : Math.abs(d) < 7 ? .6 : Math.abs(d - 13) < 1.6 ? .5 : 0;
    if (light) put(i, mix(rawAt(raw, i), '#ffffff', light * .5), light, light * .22);
  });
}
function star(cx, cy, size, c, put, e = .9) {
  for (let y = -size; y <= size; y++) for (let x = -size; x <= size; x++) {
    const reach = Math.abs(x) + Math.abs(y), X = Math.round(cx) + x, Y = Math.round(cy) + y;
    if ((x && y && reach > 2) || (x && y && size < 3) || X < 0 || Y < 0 || X >= W || Y >= H) continue;
    put(Y * W + X, reach <= size * .4 ? '#ffffff' : c, 1 - reach / (size + 1) * .6, e);
  }
}
const twinkle = (f, start, life) => { const t = (f - start + FRAMES) % FRAMES; return t < life ? Math.sin(Math.PI * (t + .5) / life) : 0; };

const STARS = [[499, 252, 0, 4], [534, 241, 17, 3], [589, 247, 30, 4], [613, 266, 8, 3], [617, 299, 38, 4], [488, 280, 24, 3], [494, 319, 12, 4], [604, 323, 21, 3], [533, 265, 42, 2], [578, 262, 5, 2], [571, 325, 34, 3]];
const STAR_COLORS = ['#ffe070', '#8ce8ff', '#ffb0f0'];
const CARD_LIGHT = ['#ff4858', '#ff4858', '#9c6cff', '#ff4858'];
const SHEETS = [
  { name: 'chips', x: 8, y: 0, w: 230, h: 102, cols: 8, paint(f, put, raw) {
    sweep(this, PART.CHIP, f, 0, 23, raw, put);
    [[24, 12, 5], [70, 16, 9], [48, 48, 9], [118, 24, 13], [149, 46, 16], [203, 26, 20]].forEach(([x, y, start]) => { const v = twinkle(f, start, 8); if (v > .3) star(x, y, Math.round(v * 5), '#fff0c0', put); });
  } },
  { name: 'cigar', x: 0, y: 106, w: 116, h: 226, cols: 16, paint(f, put, raw) {
    const breath = .72 + .2 * wave(f / FRAMES * 2) + .08 * Math.sin(TURN * f / FRAMES * 7);
    for (let y = -34; y <= 34; y++) for (let x = -42; x <= 42; x++) { // 재떨이와 천에 번지는 불빛
      const X = TIP.x + x, Y = TIP.y + y, d = Math.hypot(x / 42, y / 32);
      if (d < 1 && X >= 0) { const i = Y * W + X; put(i, mix(rawAt(raw, i), '#ff8a30', .45), Math.round((1 - d) ** 1.4 * breath * 9) / 9 * .85, 0); }
    }
    for (let i = 0; i < W * H; i++) if (glow[i * 3] > 0) put(i, rawAt(raw, i), .95, 1.1 * breath);
    for (let n = 0; n < 6; n++) { // 튀어 오르는 불티
      const t = ((f + n * 8) % FRAMES) / 26; if (t >= 1) continue;
      const x = TIP.x + (hash(n, 4) - .4) * 26 * t + Math.sin(t * 9 + n) * 2, y = TIP.y - 5 - t * (22 + hash(n, 8) * 20);
      put(Math.round(y) * W + Math.round(x), t < .35 ? '#ffe880' : t < .7 ? '#ff9a30' : '#e04818', 1, 1.2 * (1 - t));
    }
  } },
  { name: 'glass', x: 112, y: 238, w: 70, h: 94, cols: 12, paint(f, put, raw) {
    sweep(this, PART.GLASS, f, 24, 38, raw, put);
    const v = twinkle(f, 33, 9); if (v > .3) star(165, 252, Math.round(v * 5), '#fff0c0', put);
  } },
  { name: 'cards', x: 400, y: 0, w: 240, h: 132, cols: 8, paint(f, put, raw) {
    eachPart(this, [PART.INK, PART.INK_BLACK], i => {
      const level = .35 + .65 * wave(f / FRAMES - aux[i] / 4), black = tag[i] === PART.INK_BLACK;
      put(i, black ? mix(rawAt(raw, i), CARD_LIGHT[2], .3 + .5 * level) : mix(rawAt(raw, i), '#ffffff', .12 * level), .35 + .6 * level, (black ? 1 : .75) * level);
    });
  } },
  { name: 'dice', x: 476, y: 232, w: 154, h: 102, cols: 12, paint(f, put) {
    const level = .4 + .6 * wave(f / FRAMES * 2);
    eachPart(this, [PART.PIP, PART.PIP_RED], i => put(i, tag[i] === PART.PIP_RED ? '#ff3c50' : mix('#1c60b0', '#48e0ff', level), .5 + .5 * level, (tag[i] === PART.PIP_RED ? 2.2 : 1.7) * level));
    STARS.forEach(([x, y, start, size], n) => { const v = twinkle(f, start, 18); if (v > .15) star(x, y, Math.max(1, Math.round(v * size)), STAR_COLORS[n % 3], put, v); });
  } },
].map(s => ({ ...s, n: FRAMES }));

function animate(dir) {
  const still = () => { bloom(); dim(); return col.slice(); };
  drawTable(null); const base = still(), seen = SHEETS.map(() => []);
  for (let f = 0; f < FRAMES; f++) {
    drawTable(f);
    const raw = col.slice(), under = still();
    SHEETS.forEach((s, si) => {
      const lamp = new Float32Array(W * H * 3), scene = under.slice();
      s.paint(f, (i, c, a, e) => { const p = Array.isArray(c) ? c : C(c); for (let k = 0; k < 3; k++) { scene[i * 3 + k] += (p[k] - scene[i * 3 + k]) * a; lamp[i * 3 + k] = Math.max(lamp[i * 3 + k], p[k] * e); } }, raw);
      const near = blur(lamp, 2), far = blur(lamp, 7), out = new Float32Array(s.w * s.h * 3), on = new Uint8Array(s.w * s.h);
      for (let y = 0; y < s.h; y++) for (let x = 0; x < s.w; x++) {
        const i = (s.y + y) * W + s.x + x, o = y * s.w + x;
        // 빛이 시트 경계에서 네모나게 잘리지 않도록 가장자리에서 0으로 줄인다 (화면 끝은 제외)
        const d = Math.min(s.x > 0 ? x : 99, s.x + s.w < W ? s.w - 1 - x : 99, s.y > 0 ? y : 99, s.h - 1 - y), fade = Math.min(1, d / 12);
        let diff = 0;
        for (let k = 0; k < 3; k++) {
          const j = i * 3 + k, v = Math.min(255, scene[j] + (near[j] * .6 + far[j] * .8) * fade * (1 - scene[j] / 300));
          out[o * 3 + k] = v; diff = Math.max(diff, Math.abs(v - base[j]));
        }
        on[o] = diff > 3.5 ? 1 : 0;
      }
      seen[si].push({ out, on });
    });
  }
  console.log(JSON.stringify({ fps: FPS, sheets: SHEETS.map((s, si) => writeSheet(`${dir}/bg_login_fx_${s.name}.png`, s, seen[si])) }));
}

if (process.argv[2] === '--anim') animate(process.argv[3]);
else { drawTable(null); bloom(); dim(); writePng(process.argv[2], quantize(4)); }
