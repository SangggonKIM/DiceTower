// 동전 넣는 구매 버튼: node Tools/Art/coin-button.mjs <출력 폴더>
// 옆의 수량 버튼(shop-buttons.mjs)처럼 실제 크기(1/2)로 그린다. 테두리·전광판·버튼·투입구 판은 9-slice라 가운데가 단색이다.
// 전구, 동전, 화살표, 글자는 따로 움직이므로 판에 그려 넣지 않는다.
import { depthAt, draw, saverTo } from './pixel-sprite.mjs';

const save = saverTo(process.argv[2]);
const BRASS = { light: '#f2c25a', base: '#c98a34', shade: '#8a5322', deep: '#54301a' };
const FELT = { light: '#a83440', base: '#641a26', deep: '#2a0e18' };
const SCREEN = { edge: '#170a12', base: '#28131d', top: '#1c0d15' };
const STEEL = { light: '#b3aebf', base: '#6d687c', shade: '#4a4658', deep: '#2b2836', hole: '#120f1a' };
const FACES = {
  on: { shine: '#8fe88e', light: '#4cc868', base: '#23954a', shade: '#1a7a3c' },
  lit: { shine: '#eaffd8', light: '#b4ff9c', base: '#55e066', shade: '#38c250' },
  off: { shine: '#77728a', light: '#5a566a', base: '#3b3848', shade: '#312e3d' },
};
const LIPS = { on: ['#125a30', '#0c3f24'], off: ['#1f1c29', '#17141f'] };

const FRAME = 8;
save('coin_frame', draw(28, 28, (x, y) => {
  const d = depthAt(x, y, 28, 28, 4), isUpper = y < 14 && y <= Math.min(x, 27 - x) + 2;
  if (d < 0) return null;
  const inner = depthAt(x - FRAME, y - FRAME, 28 - FRAME * 2, 28 - FRAME * 2, 1);
  if (inner >= 0) return inner === 0 ? FELT.deep : y === FRAME + 1 ? FELT.light : FELT.base;
  if (y >= 26) return BRASS.deep;
  if (d === 0) return y > 20 ? BRASS.shade : isUpper ? BRASS.light : BRASS.base;
  if (y === 25) return BRASS.shade;
  return Math.min(x, y, 27 - x, 27 - y) >= FRAME - 1 ? BRASS.shade : BRASS.base;
}));

save('coin_display', draw(9, 9, (x, y) => {
  const d = depthAt(x, y, 9, 9, 1);
  return d < 0 ? null : d === 0 ? (y === 8 ? FELT.light : SCREEN.edge) : y === 1 ? SCREEN.top : SCREEN.base;
}));

// 왼쪽 위에 비치는 빛 두 줄이 있어서 왼쪽 24칸은 늘어나지 않는다.
for (const [name, c] of Object.entries(FACES)) save(`coin_face_${name}`, draw(34, 24, (x, y) => {
  const d = depthAt(x, y, 34, 24, 3);
  if (d < 0) return null;
  if (y >= 22) return c.shade;
  if (y <= 1 && x > 3 && x < 30) return c.light;
  if (x === 1 && y > 3 && y < 19) return c.light;
  if ((y === 4 && x >= 6 && x < 20) || (y === 5 && x >= 6 && x < 20) || ((y === 7 || y === 8) && x >= 6 && x < 9)) return c.shine;
  return c.base;
}));
for (const [name, [top, low]] of Object.entries(LIPS)) save(`coin_lip_${name}`, draw(16, 16, (x, y) => {
  const d = depthAt(x, y, 16, 16, 3);
  return d < 0 ? null : y >= 14 ? low : top;
}));

save('coin_slot_plate', draw(18, 18, (x, y) => {
  const d = depthAt(x, y, 18, 18, 1);
  if (d < 0) return null;
  const inner = depthAt(x - 4, y - 4, 10, 10, 1);
  if (inner >= 0) return y === 4 ? STEEL.hole : STEEL.deep;
  if (y === 0) return STEEL.light;
  if (y >= 16) return STEEL.shade;
  return STEEL.base;
}));
const hole = (inside, edge) => draw(5, 20, (x, y) => (x === 0 ? STEEL.light : y === 0 || y === 19 || x === 4 ? edge : inside));
save('coin_hole', hole(STEEL.hole, STEEL.hole));
save('coin_hole_empty', hole('#ec5a5c', '#7d1f2c'));
save('coin_arrow', draw(6, 11, (x, y) => (Math.abs(y - 5) <= x ? (y < 5 ? '#ffe08a' : y > 5 ? '#e0a23a' : '#ffd060') : null)));

save('coin_coin', draw(16, 20, (x, y) => {
  const r = Math.hypot((x + .5 - 8) / 8, (y + .5 - 10) / 10);
  if (r > 1) return null;
  if (r > .84) return y < 8 ? '#ffe9a0' : '#a8681e';
  if (r > .62) return '#f0b440';
  return x + y < 15 ? '#fff0b0' : '#ffcf58';
}));
save('coin_speed', draw(4, 13, (x, y) => (y % 6 === 0 && (y === 6 || x > 0) ? '#fff2cc' : null)));

// 한 장에 [켜진 전구, 꺼진 전구]. 전구 고리(BulbRingGraphic)가 반씩 잘라 쓴다. 켜진 전구는 둘레 한 칸에 빛이 번진다.
save('coin_bulbs', draw(14, 7, (px, y) => {
  const isLit = px < 7, x = px % 7, dx = Math.abs(x - 3), dy = Math.abs(y - 3);
  if (dx <= 1 && dy <= 1) return isLit ? (x < 4 && y < 4 ? '#fffbe6' : '#ffe27a') : x < 4 && y < 4 ? '#7a4a20' : '#5f3818';
  if (!isLit) return null;
  if (dx + dy <= 3 && Math.max(dx, dy) === 2) return ['#ffdf80', .45];
  return dx + dy <= 3 ? ['#ffc85a', .18] : null;
}));
