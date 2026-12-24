// 마우스 커서 생성기: node Tools/Art/cursor.mjs <출력 폴더>
// 실제 크기(1/3)로 그린다. 가리키는 지점은 스페이드는 뾰족한 끝(왼쪽 위), 룰렛은 가운데 축이다.
import path from 'node:path';
import { C, writeRgba } from './pixel-canvas.mjs';

const OUT = process.argv[2];

function save(name, w, h, colorAt, note = '') {
  const data = Buffer.alloc(w * h * 4);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
    const color = colorAt(x, y);
    if (color) data.set([...C(color), 255], (y * w + x) * 4);
  }
  writeRgba(path.join(OUT, `${name}.png`), w, h, data);
  console.log(`${name}.png`, `${w}x${h}`, note);
}

// 화살표 커서처럼 왼쪽 위를 가리키도록 기울인 스페이드.
const SPADE = [
  '..oo...........',
  '..owo..........',
  '..owfo.........',
  '..owffo........',
  '..owfffoo......',
  '..owfffffooo...',
  '..owfffffffwoo.',
  '..owffffffffwso',
  '..owfffffffffso',
  '.owffffffffffso',
  'owfffffffffffso',
  'owffffffffffso.',
  'owfffffffffsso.',
  'owfffffffssoo..',
  'osffffsfffso...',
  '.osssoowfffsoo.',
  '..ooo.owffffso.',
  '......owfffso..',
  '......osssoo...',
  '.......ooo.....',
];
const SPADE_LOOKS = {
  cursor_spade: { o: '#14101f', w: '#ffffff', f: '#f4ecd8', s: '#a89cae' },
  cursor_spade_pressed: { o: '#000000', w: '#ffffff', f: '#ffffff', s: '#ffffff' },
};
for (const [name, look] of Object.entries(SPADE_LOOKS)) save(name, SPADE[0].length, SPADE.length, (x, y) => look[SPADE[y][x]]);

// 누른 한 점에서 터지는 흰 불꽃: 점 → 뾰족한 별 → 속이 검은 별 → 점. 어떤 배경에서도 보이게 검은 테두리를 두른다.
const CLICK_CELL = 17;
const isInStar = (dx, dy, reach) => Math.abs(dx) ** .65 + Math.abs(dy) ** .65 <= reach ** .65 + .01;
const CLICK_SPARK_FRAMES = [
  { isLit: (dx, dy) => dx * dx + dy * dy <= 5 },
  { isLit: (dx, dy) => isInStar(dx, dy, 7) },
  { isLit: (dx, dy) => isInStar(dx, dy, 5), isHollow: (dx, dy) => Math.abs(dx) + Math.abs(dy) <= 1 },
  { isLit: (dx, dy) => Math.abs(dx) + Math.abs(dy) <= 1 },
];
const EDGES = [[1, 0], [-1, 0], [0, 1], [0, -1]];
save('cursor_click', CLICK_CELL * CLICK_SPARK_FRAMES.length, CLICK_CELL, (sheetX, y) => {
  const { isLit, isHollow } = CLICK_SPARK_FRAMES[Math.floor(sheetX / CLICK_CELL)], dx = sheetX % CLICK_CELL - 8, dy = y - 8;
  if (isHollow?.(dx, dy)) return '#000000';
  if (isLit(dx, dy)) return '#ffffff';
  return EDGES.some(([ex, ey]) => isLit(dx + ex, dy + ey)) ? '#000000' : null;
}, `cell ${CLICK_CELL}, ${CLICK_SPARK_FRAMES.length}장`);

const PALETTE = {
  black: '#030207', coffee: '#1c0b0b', maroon: '#511317', wine: '#65021e', red: '#8c272b', tan: '#a38052', gold: '#bc9549',
  khaki: '#c1bd8f', bone: '#d9caad', cream: '#f0e6cb', teal: '#0a4c51', navy: '#021131', violet: '#2a1d3f', magenta: '#6e0752',
};
const P = PALETTE;
const die = pips => ({
  rows: ['.bbbbb.', 'bcccccb', 'bcccccb', 'bcccccb', 'bcccccb', 'bcccccb', '.ttttt.'].map((row, y) => [...row].map((k, x) => pips.some(([i, j]) => i === x && j === y) ? 'k' : k).join('')),
  ink: { b: P.bone, c: P.cream, t: P.tan, k: P.coffee },
});
// 시계 방향으로 주사위 눈과 아이템(LUCKY 7, FOUR-LEAF, DIAMOND DICE, SUPERSTAR)을 번갈아 놓는다.
const SEGMENTS = [
  { color: P.violet, icon: die([[3, 3]]) },
  { color: P.bone, icon: { rows: ['rrrrrr.', 'rrrrrr.', '...dr..', '..drr..', '..rr...', '.drr...', '.rr....'], ink: { r: P.red, d: P.maroon } } },
  { color: P.teal, icon: die([[1, 1], [3, 3], [5, 5]]) },
  { color: P.gold, icon: { rows: ['.gg.gg.', 'ggg.ggg', '.ggggg.', '...g...', '.ggggg.', 'ggg.ggg', '.gg.gg.'], ink: { g: P.teal } } },
  { color: P.magenta, icon: die([[1, 1], [5, 1], [3, 3], [1, 5], [5, 5]]) },
  { color: P.khaki, icon: { rows: ['.nnnnn.', 'ncctttn', 'nctttnn', '.ntttn.', '.nttnn.', '..ntn..', '...n...'], ink: { n: P.navy, t: P.teal, c: P.cream } } },
  { color: P.navy, icon: die([[1, 1], [1, 3], [1, 5], [5, 1], [5, 3], [5, 5]]) },
  { color: P.red, icon: { rows: ['...y...', '...y...', 'yyyyyyy', '.yyyyy.', '..yyy..', '.yy.yy.', '.y...y.'], ink: { y: P.cream } } },
];

const WHEEL = { size: 43, center: 21.5, outer: 20.5, icon: 10.9, hub: 5.5, frames: 64, columns: 8, bulbs: 16 };
const TURN = Math.PI * 2;
// 칸은 돌고 그림은 똑바로 선 채 따라 돈다. 7px짜리 그림을 기울이면 도트가 뭉개져 알아볼 수 없다.
function wheelColor(px, py, turn) {
  const dx = px + .5 - WHEEL.center, dy = py + .5 - WHEEL.center, r = Math.hypot(dx, dy);
  if (r > WHEEL.outer) return null;
  if (r > WHEEL.outer - 1) return P.coffee;
  const angle = ((Math.atan2(dx, -dy) - turn) % TURN + TURN) % TURN;
  if (r > WHEEL.outer - 4) {
    const bulb = (Math.round(angle / TURN * WHEEL.bulbs) % WHEEL.bulbs) * TURN / WHEEL.bulbs + turn;
    if (Math.max(Math.abs(dx - Math.sin(bulb) * (WHEEL.outer - 2.5)), Math.abs(dy + Math.cos(bulb) * (WHEEL.outer - 2.5))) < 1) return P.cream;
    return dx + dy > 14 ? P.tan : P.gold;
  }
  if (r > WHEEL.outer - 5) return P.wine;
  for (const [i, { icon }] of SEGMENTS.entries()) {
    const at = (i + .5) * TURN / SEGMENTS.length + turn;
    const x = px - Math.round(WHEEL.center + Math.sin(at) * WHEEL.icon - 3.5), y = py - Math.round(WHEEL.center - Math.cos(at) * WHEEL.icon - 3.5);
    const ink = icon.ink[icon.rows[y]?.[x]];
    if (ink) return ink;
  }
  return SEGMENTS[Math.floor(angle / TURN * SEGMENTS.length)].color;
}
save('cursor_roulette', WHEEL.size * WHEEL.columns, WHEEL.size * WHEEL.frames / WHEEL.columns, (x, y) => {
  const frame = Math.floor(y / WHEEL.size) * WHEEL.columns + Math.floor(x / WHEEL.size);
  return wheelColor(x % WHEEL.size, y % WHEEL.size, frame / WHEEL.frames * TURN);
}, `cell ${WHEEL.size}, ${WHEEL.frames}장`);

// 돌지 않는 부분: 위쪽 바늘과 가운데 축.
const PIN = ['ooooooo', 'orccrro', 'orrrrro', '.orrro.', '..oro..', '...o...'];
const NEEDLE = ['...o...', '..oco..', '.occco.', 'ooocooo', '..oco..', '..oco..'];
save('cursor_roulette_hub', WHEEL.size, WHEEL.size, (x, y) => {
  const ink = { o: P.coffee, r: P.red, c: P.cream };
  const pin = ink[PIN[y]?.[x - 18]];
  if (pin) return pin;
  const r = Math.hypot(x + .5 - WHEEL.center, y + .5 - WHEEL.center);
  if (r <= WHEEL.hub - 3.4) return P.red;
  if (r <= WHEEL.hub - 2) return P.cream;
  if (r <= WHEEL.hub - 1) return x + y < 42 ? P.gold : P.tan;
  if (r <= WHEEL.hub) return P.coffee;
  return ink[NEEDLE[y - 11]?.[x - 18]];
});
