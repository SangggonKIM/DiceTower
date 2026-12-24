// ROLL 버튼 슬롯머신: node Tools/Art/roll-slot.mjs <출력 폴더>
// 실제 크기(1/3)로 그린다. 릴은 위아래로 이어지는 띠라서 화면에서는 UV만 굴린다. 글자·후광·번쩍임은 흰색으로 두고 화면에서 색을 입힌다.
import path from 'node:path';
import { C, writeRgba } from './pixel-canvas.mjs';

const OUT = process.argv[2];
const BODY = { width: 120, height: 68 };
const REEL = { x: 16, y: 9, width: 20, pitch: 22, count: 4, height: 52 };
const STRIP = { pitch: 22, slot: 28, slots: 8 };
const LEVER = { width: 16, height: 68, frames: 6, x: 104 };
const HALO_MARGIN = 16;
const INK = '#1c0b0a', BONE = '#f0e6cb', SAND = '#d9cbb0', GOLD = ['#fff3cf', '#f0c052', '#cf9432', '#8f5a22'];

const sheetOf = (width, height) => ({ width, height, data: Buffer.alloc(width * height * 4) });
const rgbOf = color => (Array.isArray(color) ? color : C(color));
const put = (sheet, x, y, color, alpha = 1) => {
  if (x < 0 || y < 0 || x >= sheet.width || y >= sheet.height || alpha <= 0) return;
  sheet.data.set([...rgbOf(color).map(v => Math.max(0, Math.min(255, Math.round(v)))), Math.round(alpha * 255)], (y * sheet.width + x) * 4);
};
const each = (width, height, draw) => { for (let y = 0; y < height; y++) for (let x = 0; x < width; x++) draw(x, y); };
const save = (name, sheet) => { writeRgba(path.join(OUT, name + '.png'), sheet.width, sheet.height, sheet.data); console.log(name, `${sheet.width}x${sheet.height}`); };
const shade = (color, k) => rgbOf(color).map(v => v * k);
const inside = (x, y, cx, cy, rx, ry = rx) => ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2 <= 1;
const NEAR = [[1, 0], [-1, 0], [0, 1], [0, -1]], AROUND = [...NEAR, [1, 1], [-1, 1], [1, -1], [-1, -1]];

// 14x20 글자에서 곧은 줄을 두 번 늘려 14x24로 쓴다.
const GLYPHS = {
  R: { stretch: [6, 15], rows: ['###########...', '#############.', '##############', '##############', '####.....#####', '####......####', '####......####', '####.....#####', '##############', '#############.', '############..', '###########...', '####..#####...', '####...#####..', '####...#####..', '####....#####.', '####....#####.', '####.....#####', '####.....#####', '####......####'] },
  O: { stretch: [7, 12], rows: ['...########...', '.############.', '.############.', '##############', '#####....#####', '####......####', ...Array(8).fill('####......####'), '####......####', '#####....#####', '##############', '.############.', '.############.', '...########...'] },
  L: { stretch: [3, 10], rows: [...Array(16).fill('####..........'), ...Array(4).fill('##############')] },
  A: { stretch: [8, 17], rows: ['....######....', '...########...', '..##########..', '..##########..', '.#####..#####.', '.####....####.', '#####....#####', '####......####', '####......####', '####......####', '##############', '##############', '##############', '##############', ...Array(6).fill('####......####')] },
  D: { stretch: [7, 12], rows: ['##########....', '############..', '#############.', '#############.', '####....######', '####.....#####', ...Array(8).fill('####......####'), '####.....#####', '####....######', '#############.', '#############.', '############..', '##########....'] },
};
const TALL = Object.fromEntries(Object.entries(GLYPHS).map(([letter, { stretch, rows }]) => [letter, rows.flatMap((row, index) => (stretch.includes(index) ? [row, row, row] : [row]))]));
const GLYPH_HEIGHT = 24;
const isInk = (letter, x, y) => TALL[letter][y]?.[x] === '#';

const outlined = draw => (x, y) => draw(x, y) ?? (NEAR.some(([dx, dy]) => draw(x + dx, y + dy)) ? INK : null);
const ball = (x, y, cx, cy, r, base) => inside(x, y, cx, cy, r) ? (inside(x, y, cx - r * .35, cy - r * .35, r * .32) ? '#ffffff' : shade(base, 1.08 - Math.hypot(x - cx + r * .3, y - cy + r * .3) / r * .32)) : null;
const die = (pips, face, dot) => outlined((x, y) => {
  if (x < 2 || x > 14 || y < 2 || y > 14 || ((x === 2 || x === 14) && (y === 2 || y === 14))) return null;
  if (pips.some(([px, py]) => x >= px && x < px + 3 && y >= py && y < py + 3)) return dot;
  return y > 12 ? shade(face, .7) : x < 4 || y < 4 ? shade(face, 1.35) : face;
});
// 17x17 칸에 그린 기호.
const SYMBOLS = {
  seven: outlined((x, y) => {
    const isStroke = ((y >= 2 && y <= 5 && x >= 3 && x <= 14) || (y > 5 && y <= 15 && x >= 11.6 - (y - 4) * .62 && x <= 16 - (y - 4) * .62 && x <= 14));
    return isStroke ? (y <= 3 ? '#ff8a8a' : '#e0203c') : null;
  }),
  five: die([[4, 4], [10, 4], [7, 7], [4, 10], [10, 10]], '#8c272b', BONE),
  one: die([[7, 7]], '#0c5a62', BONE),
  six: die([[4, 3], [10, 3], [4, 7], [10, 7], [4, 11], [10, 11]], '#66064e', BONE),
  cherry: outlined((x, y) => ball(x, y, 5, 11.4, 3.8, '#d8203a') ?? ball(x, y, 12, 11, 3.8, '#d8203a') ?? (Math.abs(x - (5.4 + (9 - y) * .55)) < .8 && y > 1.5 && y < 9 || Math.abs(x - (11.6 - (8 - y) * .32)) < .8 && y > 1.5 && y < 8 ? '#2f8a3a' : inside(x, y, 12.4, 2.8, 2.8, 1.6) ? '#4ab03a' : null)),
  coin: outlined((x, y) => inside(x, y, 8, 8, 6.4) ? (!inside(x, y, 8, 8, 5) ? GOLD[2] : Math.abs(x - 8) < 1.4 && Math.abs(y - 8) < 3.2 ? GOLD[3] : x + y < 12 ? GOLD[0] : GOLD[1]) : null),
  gem: outlined((x, y) => y >= 3 && y <= 14 && Math.abs(x - 8) <= (y < 6 ? 3.4 + (y - 3) : 6.6 - (y - 6) * .8) ? (y < 6 ? (x + y) % 5 < 2 ? '#d8fff8' : '#5ad8d0' : x < 7 ? '#3ac0b8' : x < 10 ? '#1a9a98' : '#0c6a70') : null),
};
// 0번 칸은 글자가 앉을 빈자리다. 멈춰 있을 때 위아래로 1번과 7번이 살짝 보인다.
const STRIPS = [
  ['cherry', 'five', 'seven', 'gem', 'one', 'coin', 'six'],
  ['seven', 'coin', 'six', 'cherry', 'gem', 'five', 'one'],
  ['gem', 'one', 'coin', 'five', 'seven', 'six', 'cherry'],
  ['six', 'seven', 'cherry', 'one', 'coin', 'gem', 'five'],
];

function stripColor(reel, x, y) {
  const slot = STRIP.slots - 1 - Math.floor(y / STRIP.slot), row = y % STRIP.slot, name = slot > 0 ? STRIPS[reel][slot - 1] : null;
  return rgbOf((name && SYMBOLS[name](x - 1, row - 5)) ?? BONE);
}

function drawStrips() {
  const size = [STRIP.pitch * REEL.count, STRIP.slot * STRIP.slots], sharp = sheetOf(...size), blurred = sheetOf(...size), span = 15;
  each(size[0], size[1], (px, y) => {
    const reel = Math.floor(px / STRIP.pitch), x = Math.min(px % STRIP.pitch, REEL.width - 1);
    put(sharp, px, y, stripColor(reel, x, y));
    let sum = [0, 0, 0];
    for (let step = 0; step < span; step++) { const color = stripColor(reel, x, (y + step + size[1]) % size[1]); sum = sum.map((v, k) => v + color[k] / span); }
    put(blurred, px, y, sum.map(v => Math.round(v / 8) * 8));
  });
  save('ui_roll_slot_reel', sharp); save('ui_roll_slot_reel_blur', blurred);
}

// 릴 띠와 같은 배치의 글자 띠. 앞 네 줄은 ROLL, 뒤 네 줄은 LOAD. 테두리는 검은색이라 색을 입혀도 검다.
function drawLetters() {
  const words = [...'ROLL', ...'LOAD'], size = [STRIP.pitch * words.length, STRIP.slot * STRIP.slots];
  const face = sheetOf(...size), shine = sheetOf(...size), glow = sheetOf(...size), top = size[1] - STRIP.slot + (STRIP.slot - GLYPH_HEIGHT) / 2, inset = 3;
  words.forEach((letter, column) => each(REEL.width, size[1], (px, y) => {
    const x = px - inset, row = y - top, at = column * STRIP.pitch + px, ink = (dx, dy) => isInk(letter, x + dx, row + dy);
    if (ink(0, 0)) {
      const isLowEdge = !ink(0, 1) || !ink(1, 0), isTopEdge = !ink(0, -1) || !ink(-1, 0);
      put(face, at, y, isLowEdge ? '#a8a8a8' : '#ffffff');
      if (!isLowEdge && NEAR.every(([dx, dy]) => ink(dx, dy))) put(shine, at, y, '#ffffff', .18);
      else if (isTopEdge && !isLowEdge) put(shine, at, y, '#ffffff', .07);
    } else if (AROUND.some(([dx, dy]) => ink(dx, dy))) put(face, at, y, '#000000');
    let nearest = 1e9;
    for (let j = -9; j <= 9; j++) for (let i = -9; i <= 9; i++) if (ink(i, j)) nearest = Math.min(nearest, Math.hypot(i, j));
    put(glow, at, y, '#ffffff', [.95, .9, .8, .66, .52, .4, .28, .18, .1, .04][Math.floor(nearest)] ?? 0);
  }));
  save('ui_roll_slot_letter', face); save('ui_roll_slot_letter_shine', shine); save('ui_roll_slot_letter_glow', glow);
}

const reelRight = REEL.x + REEL.pitch * (REEL.count - 1) + REEL.width - 1;
// 옆에서 본 원판 셋을 겹친 금색 옆면. x는 안쪽에서 바깥쪽으로 센다.
const DISCS = [{ from: 0, to: 3, top: 9, bottom: 60, round: 0 }, { from: 4, to: 9, top: 13, bottom: 56, round: 3 }, { from: 10, to: 13, top: 23, bottom: 46, round: 3 }];
function capColor(depth, y) {
  const disc = DISCS.find(({ from, to }) => depth >= from && depth <= to);
  if (!disc || y < disc.top || y > disc.bottom) return null;
  if (disc.round && (disc.to - depth) + Math.min(y - disc.top, disc.bottom - y) < disc.round) return null;
  const at = (y - disc.top) / (disc.bottom - disc.top), tone = at < .1 ? 0 : at < .42 ? 1 : at < .74 ? 2 : 3;
  if (depth === disc.from && disc.from > 0) return GOLD[Math.min(3, tone + 1)];
  if (disc.from === 0) return depth === 0 || depth === 3 ? GOLD[Math.min(3, tone + 1)] : GOLD[tone];
  return depth === disc.to - 1 && tone === 1 ? GOLD[0] : GOLD[tone];
}
function bodyPart(x, y) {
  const reelAt = x - REEL.x, inReels = x >= REEL.x && x <= reelRight;
  if (inReels) {
    if (y < REEL.y || y >= REEL.y + REEL.height) return null;
    const inner = reelAt % REEL.pitch, row = y - REEL.y, fromEnd = Math.min(row, REEL.height - 1 - row);
    if (inner >= REEL.width) return fromEnd < 2 ? null : { color: inner === REEL.width ? '#2b1d3f' : '#0c4a50' };
    return Math.min(inner, REEL.width - 1 - inner) + fromEnd < 1 ? { color: INK } : { window: row };
  }
  const color = capColor(x < REEL.x ? REEL.x - 1 - x : x - reelRight - 1, y);
  return color && { color };
}
// 원통처럼 위아래가 어둡다.
const windowShadow = row => (row < 2 ? .42 : row < 5 ? .2 : row < 31 ? 0 : row < 40 ? .1 : row < 47 ? .22 : row < 50 ? .36 : .52);

function drawBody() {
  const body = sheetOf(BODY.width, BODY.height), flash = sheetOf(BODY.width, BODY.height), mask = new Uint8Array(BODY.width * BODY.height);
  each(BODY.width, BODY.height, (x, y) => {
    const part = bodyPart(x, y);
    if (part?.window !== undefined) {
      const shadow = windowShadow(part.window), isLit = part.window >= 6 && part.window < 9;
      if (shadow > 0) put(body, x, y, '#2b1d3f', shadow); else if (isLit) put(body, x, y, '#ffffff', .4);
    } else if (part) put(body, x, y, part.color);
    let isOutline = false;
    if (!part) for (let j = -2; j <= 2; j++) for (let i = -2; i <= 2; i++) isOutline ||= Math.abs(i) + Math.abs(j) < 4 && Boolean(bodyPart(x + i, y + j));
    if (isOutline) put(body, x, y, INK);
    if (part || isOutline) { mask[y * BODY.width + x] = 1; put(flash, x, y, '#ffffff'); }
  });
  // 레버가 끼워진 홈
  each(6, 27, (x, y) => { if (!((x === 0 || x === 5) && (y === 0 || y === 26))) put(body, LEVER.x + 5 + x - 1, 21 + y, INK); });
  save('ui_roll_slot_body', body); save('ui_roll_slot_flash', flash);
  drawHalo(mask);
}

function drawHalo(mask) {
  const width = BODY.width + HALO_MARGIN * 2, height = BODY.height + HALO_MARGIN * 2, halo = sheetOf(width, height), solid = [];
  each(BODY.width, BODY.height, (x, y) => { if (mask[y * BODY.width + x]) solid.push([x + HALO_MARGIN, y + HALO_MARGIN]); });
  each(width, height, (x, y) => {
    let nearest = 1e9;
    for (const [sx, sy] of solid) { const d = (sx - x) ** 2 + (sy - y) ** 2; if (d < nearest) nearest = d; }
    put(halo, x, y, '#ffffff', [.9, .72, .54, .38, .26, .16, .09, .04][Math.floor(Math.sqrt(nearest) / 2)] ?? 0);
  });
  save('ui_roll_slot_halo', halo);
}

function drawLever() {
  const sheet = sheetOf(LEVER.width * LEVER.frames, LEVER.height), pivotY = 34, armX = 7;
  for (let frame = 0; frame < LEVER.frames; frame++) {
    const angle = .12 + frame / (LEVER.frames - 1) * 2.55, ballY = Math.round(pivotY - Math.cos(angle) * 27), radius = 5 + Math.sin(angle) * 1.2;
    const arm = (x, y) => x >= armX - 1 && x <= armX + 1 && y >= Math.min(ballY, pivotY) && y <= Math.max(ballY, pivotY) ? ['#a8b4e0', '#6a7ac0', '#3a4688'][x - armX + 1] : null;
    const knob = (x, y) => { const lit = Math.hypot(x - armX + 2, y - ballY + 2); return Math.hypot(x - armX, y - ballY) > radius ? null : lit < 1.7 ? '#ffd0d8' : lit < 3.4 ? '#ff4a5e' : lit < 5.6 ? '#d81e38' : '#8c1226'; };
    const ring = (draw, x, y) => AROUND.some(([dx, dy]) => draw(x + dx, y + dy));
    each(LEVER.width, LEVER.height, (x, y) => {
      const color = knob(x, y) ?? (ring(knob, x, y) ? INK : arm(x, y) ?? (ring(arm, x, y) ? INK : null));
      if (color) put(sheet, frame * LEVER.width + x, y, color);
    });
  }
  save('ui_roll_slot_lever', sheet);
}

function drawCoins() {
  const cell = 13, sheet = sheetOf(cell * 4, cell);
  [5, 3.4, 1.4].forEach((half, frame) => each(cell, cell, (x, y) => {
    const coin = (px, py) => !inside(px, py, 6, 6, half + .3, 5.3) ? null : !inside(px, py, 6, 6, Math.max(.6, half - 1), 4) ? GOLD[2] : px + py < 10 ? GOLD[0] : half > 4 && px === 6 && Math.abs(py - 6) < 3 ? GOLD[3] : GOLD[1];
    const color = outlined(coin)(x, y);
    if (color) put(sheet, frame * cell + x, y, color);
  }));
  each(cell, cell, (x, y) => { const dx = Math.abs(x - 6), dy = Math.abs(y - 6); if (dx + dy <= 1 || (dx === 0 && dy <= 3) || (dy === 0 && dx <= 3)) put(sheet, 3 * cell + x, y, '#ffffff'); else if (dx * dy === 0 || dx + dy <= 3) put(sheet, 3 * cell + x, y, '#ffe600'); });
  save('ui_roll_slot_coins', sheet);
}

drawStrips(); drawLetters(); drawBody(); drawLever(); drawCoins();
