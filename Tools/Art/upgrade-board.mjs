// 강화 패널(딜러의 베팅판): node Tools/Art/upgrade-board.mjs <출력 폴더>
// 실제 크기(1/2)로 그린다. 칸 판·소품 자리·간판은 9-slice라 가운데가 단색이고, 네온은 칸 크기(164x58)에 맞춘 한 장이다.
// 글자, 숫자, 전구는 그려 넣지 않는다. 소품은 반응할 때 따로 움직이는 조각으로 나눈다.
import { depthAt, draw, drawRows, saverTo } from './pixel-sprite.mjs';

const save = saverTo(process.argv[2]);
const INK = '#1c0a12', BONE = '#fff4d8', BONE_SHADE = '#c9b58f', WINE = '#a8323e', GOLD = '#ffd860', AMBER = '#d9982c', BRONZE = '#8a5322';

const PLATES = {
  on: { line: '#d9982c', edge: '#123c33', fill: '#1f5e4d' },
  off: { line: '#7c4a1e', edge: '#113530', fill: '#1a4d41' },
  hover: { line: '#1f8a48', edge: '#1b6b52', fill: '#2b7a62' },
};
for (const [name, c] of Object.entries(PLATES)) save(`upgrade_plate_${name}`, draw(24, 24, (x, y) => {
  const d = depthAt(x, y, 24, 24, 4);
  return d < 0 ? null : d === 0 ? c.line : d === 1 || (d === 2 && y < 12 && y <= Math.min(x, 23 - x)) ? c.edge : [c.fill, .94];
}));

const NEON_W = 168, NEON_H = 62;
// 마우스를 올린 동안의 초록 네온과, 강화할 때 그 위를 한 바퀴 도는 금빛
const NEONS = {
  upgrade_neon: [['#38ff6a', .3], '#4cff6c', '#4cff6c', '#1fae4a', ['#1fae4a', .35]],
  upgrade_neon_lap: [[GOLD, .45], BONE, BONE, GOLD, [GOLD, .45]],
};
for (const [name, colors] of Object.entries(NEONS)) save(name, draw(NEON_W, NEON_H, (x, y) => colors[depthAt(x, y, NEON_W, NEON_H, 5)] ?? null));

save('upgrade_well', draw(16, 16, (x, y) => (depthAt(x, y, 16, 16, 4) < 0 ? null : y === 0 || (y < 3 && depthAt(x, y, 16, 16, 4) === 0) ? '#0c2823' : '#143a33')));

// 둘레에 흰 자국 여덟 개가 박힌 포커칩. 아래 두 줄은 칩의 두께.
const CHIPS = {
  red: { rim: '#c22a40', shade: '#8a1b30', mark: BONE, hole: '#2a0e18' },
  green: { rim: '#1f9c4a', shade: '#136a34', mark: BONE, hole: '#2a0e18' },
  gray: { rim: '#6a657c', shade: '#4a4658', mark: '#b3aebf', hole: '#37334a' },
};
function chipAt(x, y, size, c, holeRatio) {
  const at = yy => {
    const dx = x + .5 - size / 2, dy = yy + .5 - size / 2, r = Math.hypot(dx, dy) / (size / 2);
    if (r > 1) return null;
    if (r > 1 - 2 / size) return INK;
    if (r < holeRatio) return c.hole;
    if (r < holeRatio + 2 / size) return c.shade;
    const turn = ((Math.atan2(dy, dx) / Math.PI * 4) % 1 + 1) % 1;
    return Math.min(turn, 1 - turn) < .2 && r > holeRatio + 3 / size ? c.mark : c.rim;
  };
  return at(y) ?? (at(y - 1) || at(y - 2) ? INK : null);
}
const CHIP = 39, FLYING = 19;
for (const [name, c] of Object.entries(CHIPS)) save(`upgrade_chip_${name}`, draw(CHIP, CHIP + 2, (x, y) => chipAt(x, y, CHIP, c, .75)));
save('upgrade_chip_flying', draw(FLYING, FLYING + 2, (x, y) => chipAt(x, y, FLYING, CHIPS.red, .5)));
save('upgrade_chip_shadow', draw(33, 7, (x, y) => (Math.hypot((x - 16) / 16.5, (y - 3) / 3.5) <= 1 ? ['#0a231d', .75] : null)));

save('upgrade_level_card', draw(10, 14, (x, y) => {
  const d = depthAt(x, y, 10, 14, 1);
  return d < 0 ? null : d === 0 ? INK : y >= 11 ? BONE_SHADE : BONE;
}));

save('upgrade_sign', draw(24, 22, (x, y) => {
  const d = depthAt(x, y, 24, 22, 3);
  if (d < 0) return null;
  if (d === 0) return INK;
  if (d === 1) return y < 11 ? '#f2c25a' : AMBER;
  return d === 2 ? '#3c0a18' : '#651226';
}));

save('upgrade_ticket', draw(38, 20, (x, y) => {
  const d = depthAt(x, y, 38, 20, 0);
  const isNotch = (x < 2 || x > 35) && y % 4 === 3;
  return isNotch ? null : d === 0 ? INK : d <= 2 ? ((x + y) % 6 < 3 || d === 1 ? GOLD : AMBER) : WINE;
}));
save('upgrade_sparkle', drawRows(['.o.', 'oOo', '.o.'], { o: '#ffe9a0', O: BONE }));

save('upgrade_die', draw(26, 27, (x, y) => {
  const d = depthAt(x, y, 26, 27, 3);
  if (d < 0) return null;
  if (d === 0) return INK;
  const isPip = [7, 18].some(cx => [7, 17].some(cy => depthAt(x - cx + 2, y - cy + 2, 5, 5, 1) >= 0));
  return isPip && y < 23 ? INK : y >= 23 ? BONE_SHADE : BONE;
}));
save('upgrade_die_pip', draw(5, 5, (x, y) => (depthAt(x, y, 5, 5, 1) >= 0 ? INK : null)));

// 위에서 비스듬히 본 금화. 맨 위 한 장만 윗면이 보이고, 아래는 휘어진 옆면이 세 줄씩 쌓인다.
const coinRow = (x, y) => {
  if (Math.hypot((x - 6.5) / 7, (y - 2.5) / 3) <= 1) return Math.hypot((x - 6.5) / 4.5, (y - 2.5) / 1.6) <= 1 ? '#ffe9a0' : GOLD;
  return coinSide(x, y - 3, 3);
};
const coinSide = (x, y, height) => {
  const row = y + Math.round(2.6 * (1 - Math.sqrt(1 - ((x - 6.5) / 7) ** 2)));
  return y < 0 || row < 0 || row >= height ? null : row % 3 === 2 ? BRONZE : x < 4 ? '#f2b840' : x > 10 ? '#b87a24' : AMBER;
};
const stack = (x, y, left, bottom, count) => {
  const top = bottom - 6 - (count - 1) * 3, column = x - left;
  if (column < 0 || column >= 14) return null;
  const c = coinRow(column, y - top);
  return c ?? coinSide(column, y - top - 3, count * 3);
};
save('upgrade_coins', draw(28, 24, (x, y) => stack(x, y, 14, 24, 4) ?? stack(x, y, 0, 23, 6)));
save('upgrade_coin_layer', draw(14, 6, coinRow));

// 하트 네 장이 가운데서 만난다.
save('upgrade_clover', draw(27, 27, (x, y) => {
  const cx = x - 13, cy = y - 13;
  if (Math.abs(cx) <= 1 && Math.abs(cy) <= 1) return '#d8ffb0';
  if (Math.hypot(cx, cy) < 4) return '#1f9c4a';
  const ax = Math.abs(cx), ay = Math.abs(cy);
  const leaf = Math.min(Math.hypot(ax - 8, ay - 4.6), Math.hypot(ax - 4.6, ay - 8));
  if (leaf > 5) return null;
  if (leaf > 4.1 && Math.max(ax, ay) > 6) return '#0f6b33';
  if (Math.abs(ax - ay) < 1 && ax + ay > 15) return null;
  if (ax === 0 || ay === 0) return '#0f6b33';
  return cx * .4 + cy < -5 && leaf < 2.4 ? '#8dff8f' : cy > 6 ? '#1f9c4a' : '#2fc45c';
}));
save('upgrade_clover_stem', drawRows(['g...', 'g...', 'gg..', '.g..', '.gg.', '..gg'], { g: '#4cff6c' }));

const SPADE = ['...s...', '..sss..', '.sssss.', 'sssssss', 'sssssss', '.s.s.s.', '...s...', '..sss..'];
const DIAMOND = ['.r.', 'rrr', 'rrr', '.r.'];
const playingCard = (mark, left, top, color) => draw(16, 23, (x, y) => {
  const d = depthAt(x, y, 16, 23, 1);
  if (d < 0) return null;
  if (d === 0) return INK;
  const m = mark[y - top]?.[x - left];
  return m && m !== '.' ? color : y >= 21 ? BONE_SHADE : BONE;
});
save('upgrade_card_spade', playingCard(SPADE, 5, 7, INK));
save('upgrade_card_diamond', playingCard(DIAMOND, 3, 3, WINE));

save('upgrade_hand', drawRows([
  '...kkkkkkkkkkkkkk...',
  '...krrrrrrrrrrrrk...',
  '...kRRRRRRRRRGgRk...',
  '...kRRRRRRRRRggRk...',
  '...kddddddddddddk...',
  '..kkkkkkkkkkkkkkkk..',
  '..kwwwwwwwwwwwwwwk..',
  '.kwwwwwwwwwwwwwwwwk.',
  'kwwskwwwkwwwkwwwkwk.',
  'kwwskwwwkwwwkwwwkwk.',
  'kwskkwwwkwwwkwwwkk..',
  '.kk.kwwwkssskssskk..',
  '....kwwwkkkkkkkkk...',
  '....kwwwk...........',
  '....kwwwk...........',
  '....kswsk...........',
  '.....kkk............',
], { k: INK, r: '#e0566a', R: '#c22a40', d: '#8a1b30', w: BONE, s: BONE_SHADE, g: AMBER, G: GOLD }));
const pushButton = height => draw(20, 9, (x, y) => {
  const top = 7 - height, cap = depthAt(x - 2, y - top, 16, height + 1, 1);
  if (y >= 6) return depthAt(x, y - 6, 20, 3, 1) < 0 ? null : y === 6 ? '#6d687c' : '#2b2836';
  return cap < 0 ? null : y === top ? '#b4ff9c' : y === top + 1 ? '#4cff6c' : '#1f9c4a';
});
save('upgrade_button_up', pushButton(5));
save('upgrade_button_down', pushButton(2));

// 살 수 있는 만큼 한 번에 올리는 명패(직사각형 고액 칩)
const PLAQUES = { on: [GOLD, AMBER, '#651226'], hover: ['#8dff8f', '#1f9c4a', '#0f4a28'], off: ['#8d87a0', '#5a5668', '#37334a'] };
for (const [name, [light, dark, face]] of Object.entries(PLAQUES)) save(`upgrade_plaque_${name}`, draw(30, 15, (x, y) => {
  const d = depthAt(x, y, 30, 14, 2);
  if (d < 0) return y === 14 && x > 1 && x < 28 ? INK : null;
  if (d === 0) return INK;
  return d === 1 ? ((x + (y > 6 ? 3 : 0)) % 7 < 2 ? BONE : y < 7 ? light : dark) : face;
}));
