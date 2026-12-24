// JACKPOT 전광판과 술잔 컵받침: node Tools/Art/jackpot-board.mjs <전광판 출력 폴더> <컵받침 출력 폴더>
// 실제 크기(1/3)로 그린다. 나무 테두리는 THIS ROLL 간판(marquee-sign.mjs)과 같은 계열이고, 윤곽선은 두르지 않는다.
import path from 'node:path';
import { C, mix, hash, writeRgba } from './pixel-canvas.mjs';

const [, , BOARD_OUT, COASTER_OUT] = process.argv;
function draw(name, out, w, h, at) {
  const data = Buffer.alloc(w * h * 4);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const c = at(x, y); if (c) data.set([...(Array.isArray(c[0]) ? c[0] : C(c[0])).map(Math.round), Math.round((c[1] ?? 1) * 255)], (y * w + x) * 4); }
  writeRgba(path.join(out, name + '.png'), w, h, data); console.log(name, `${w}x${h}`);
}

// 전광판 124x25: 위 3칸은 간판에서 내려온 고리, 아래 22칸이 판.
const W = 124, HOOK = 3, H = 22;
const LOOKS = {
  jackpot_board: { light: '#dc9258', wood: '#b3602e', low: '#7c3c1a', rim: '#d99a38', face: '#3a0e18', shade: '#2a0812' },
  jackpot_board_hot: { light: '#ffb0a0', wood: '#f0283c', low: '#a00c24', rim: '#ff6a5a', face: '#4a0a18', shade: '#34060f' },
};
for (const [name, look] of Object.entries(LOOKS)) draw(name, BOARD_OUT, W, H + HOOK, (x, py) => {
  const y = py - HOOK;
  if (y < 0) return [18, 105].some(hx => x === hx || x === hx + 1) ? [x % 2 ? '#d99a38' : '#94581e'] : null;
  const ex = Math.min(x, W - 1 - x), ey = Math.min(y, H - 1 - y), depth = Math.min(ex, ey);
  if (ex + ey < 2) return null;
  if (depth < 2) return [depth === 0 ? (Math.min(x, y) <= Math.min(W - 1 - x, H - 1 - y) ? look.light : look.low) : mix(look.wood, look.low, hash(x >> 1, y >> 1) * .3)];
  if (depth === 2) return [look.rim];
  if (y >= 13 && y <= 18) return [y === 13 || y === 18 ? look.shade : mix(look.shade, '#000000', .35)];
  return [y % 4 === 1 ? mix(look.face, '#ffffff', .05) : mix(look.face, look.shade, y / H)];
});

const bulb = (name, core, glow) => draw(name, BOARD_OUT, 7, 7, (x, y) => {
  const dx = Math.abs(x - 3), dy = Math.abs(y - 3);
  if (dx <= 1 && dy <= 1) return [core[x < 3 && y < 3 ? 0 : x > 3 || y > 3 ? 2 : 1]];
  const far = Math.hypot(dx, dy); return glow && far < 3.2 ? [glow[0], far < 2.3 ? glow[1] : glow[1] * .4] : null;
});
bulb('jackpot_bulb_off', ['#6a3a2a', '#542a22', '#43201c']);
bulb('jackpot_bulb_on', ['#fff0a0', '#ffd24c', '#e8a030'], ['#ffae3a', .4]);
bulb('jackpot_bulb_glare', ['#ffffff', '#ffffff', '#fff2b0'], ['#ffd85a', .8]);

// 컵받침 112x24: 술잔 그림(112칸)과 가운데가 맞는다. 붉은 펠트에 금색 테두리, 아래로 두께 3칸.
const CW = 112, CH = 24, THICK = 3, RX = 53, RY = (CH - THICK) / 2 - .5;
draw('glass_coaster', COASTER_OUT, CW, CH, (x, y) => {
  const dx = (x + .5 - CW / 2) / RX, top = Math.hypot(dx, (y + .5 - (RY + .5)) / RY), under = Math.hypot(dx, (y + .5 - (RY + .5 + THICK)) / RY);
  if (top > 1) return under > 1 || y < RY ? null : [y % 2 ? '#6e3c16' : '#8a4e1e'];
  if (top > .955) return [y < RY ? '#f4c652' : '#d99a38'];
  if (top > .84) return ['#7a1626'];
  // 잔이 드리운 그늘과 펠트 결
  const isShaded = Math.hypot((x + .5 - CW / 2) / 41, (y - RY - 1.5) / 6.4) < 1;
  return [mix(isShaded ? '#5a0f1e' : '#981e30', '#c23a48', hash(x, y) > .86 ? .35 : 0)];
});
