// 증강 게이지 술잔(112x76, 화면에서는 3배): node Tools/Art/augment-glass.mjs <출력 폴더>
// 안쪽 모양 값은 09.Materials/WhiskyLiquor.mat과 같아야 술이 잔에 맞는다.
import path from 'node:path';
import { C, hash, writeRgba } from './pixel-canvas.mjs';

const WIDTH = 112, HEIGHT = 76, CENTER = 56, SQUASH = 0.13;
const FLOOR_Y = 13, BRIM_Y = 62, FLOOR_HALF = 38, BRIM_HALF = 48, WALL = 2, RIM_Y = 67, BASE_Y = 6;
const WHITE = '#ffffff', BONE = '#f0e6cb', SAND = '#d9cab0', TEAL = '#0f4c50', NIGHT = '#0d0a14';

const outerHalf = y => FLOOR_HALF + (BRIM_HALF - FLOOR_HALF) * (y - FLOOR_Y) / (BRIM_Y - FLOOR_Y) + WALL;
const arc = (dx, half) => half * SQUASH * Math.sqrt(Math.max(0, 1 - (dx / half) ** 2));

function layer(width, height) {
  const data = Buffer.alloc(width * height * 4);
  return {
    data, width, height,
    // y는 아래가 0. 이미 있는 색 위에 겹친다.
    put(x, y, color, alpha) {
      x = Math.floor(x); y = Math.floor(y);
      if (x < 0 || y < 0 || x >= width || y >= height || alpha <= 0) return;
      const i = ((height - 1 - y) * width + x) * 4, under = data[i + 3] / 255, out = alpha + under * (1 - alpha), c = C(color);
      for (let k = 0; k < 3; k++) data[i + k] = Math.round((c[k] * alpha + data[i + k] * under * (1 - alpha)) / out);
      data[i + 3] = Math.round(out * 255);
    },
  };
}
const isInside = (x, y) => {
  const dx = x + .5 - CENTER, half = outerHalf(y + .5);
  return Math.abs(dx) < half && y + .5 > BASE_Y - arc(dx, outerHalf(BASE_Y)) && y + .5 < RIM_Y + arc(dx, outerHalf(RIM_Y));
};

function back() {
  const art = layer(WIDTH, HEIGHT);
  for (let y = 0; y < HEIGHT; y++) for (let x = 0; x < WIDTH; x++) {
    if (!isInside(x, y)) continue;
    const dx = x + .5 - CENTER, isBase = y + .5 < FLOOR_Y - arc(dx, FLOOR_HALF);
    if (isBase) {
      const band = hash(Math.floor((x + 3) / 7), 2);
      art.put(x, y, band > .7 ? WHITE : band > .4 ? SAND : band > .2 ? TEAL : NIGHT, band > .7 ? .62 : .5);
      continue;
    }
    art.put(x, y, NIGHT, .42);
    const band = hash(Math.floor((dx * 48 / outerHalf(y) + 60) / 6), 7);
    art.put(x, y, WHITE, band > .72 ? .17 : band > .45 ? .09 : .03);
  }
  return art;
}

function front() {
  const art = layer(WIDTH, HEIGHT);
  for (let y = 0; y < HEIGHT; y++) for (let x = 0; x < WIDTH; x++) {
    if (!isInside(x, y)) continue;
    const dx = x + .5 - CENTER, u = dx / outerHalf(y + .5), rimFront = RIM_Y - arc(dx, outerHalf(RIM_Y));
    if (y + .5 > rimFront) continue;
    // 바라보는 쪽 유리에 비친 빛: 왼쪽 두 줄, 오른쪽 넓은 한 줄
    let shine = .012;
    if (u > -.84 && u < -.74) shine = .14;
    if (u > -.68 && u < -.65) shine = .1;
    if (u > .62 && u < .8) shine = .05;
    if (u > .84 && u < .88) shine = .13;
    art.put(x, y, WHITE, shine);
  }
  const outline = (x, y, alpha = .96, color = WHITE) => art.put(x, y, color, alpha);
  for (let y = BASE_Y; y <= RIM_Y; y++) for (const side of [-1, 1]) {
    const edge = CENTER + side * outerHalf(y + .5) - (side > 0 ? 1 : 0);
    outline(edge, y);
    if (y < RIM_Y - 2) outline(edge - side, y, .3, BONE);
  }
  const ring = (y, half, side, alpha, color) => {
    for (let x = 0; x < WIDTH; x++) {
      const dx = x + .5 - CENTER;
      if (Math.abs(dx) > half) continue;
      const here = y + side * arc(dx, half), next = y + side * arc(Math.abs(dx) + 1, half);
      for (let j = Math.floor(Math.min(here, next)); j <= Math.floor(Math.max(here, next)); j++) {
        if (j === Math.floor(here) || (j - here) * (j - next) < 0) outline(x, j, alpha, color);
      }
    }
  };
  ring(RIM_Y, outerHalf(RIM_Y), 1, .85, BONE);
  ring(RIM_Y, outerHalf(RIM_Y), -1, .98, WHITE);
  ring(BASE_Y, outerHalf(BASE_Y), -1, .98, WHITE);
  ring(BASE_Y + 1, outerHalf(BASE_Y), -1, .4, BONE);
  ring(FLOOR_Y, FLOOR_HALF, -1, .6, BONE);
  // 굵은 반사광(이가 빠진 세로줄)
  for (const [u, from, to] of [[-.8, 40, 59], [-.77, 22, 35], [.76, 45, 58], [.73, 24, 30]])
    for (let y = from; y < to; y++) if ((y - from) % 7 !== 5) outline(CENTER + u * outerHalf(y), y, .9);
  return art;
}

// 잔이 놓인 자리의 나무빛 얼룩. 빠져나간 술(spill)은 더 밝은 호박색으로 퍼진다.
function floorStain(colors, alpha) {
  const art = layer(WIDTH, 14);
  for (let y = 0; y < 14; y++) for (let x = 0; x < WIDTH; x++) {
    const v = (y + .5 - 7) / 7, reach = 55 * Math.sqrt(1 - v * v) - hash(y, 3) * 9, dx = Math.abs(x + .5 - CENTER);
    if (dx > reach) continue;
    const tone = hash(Math.floor(x / (4 + (y * 5) % 7)), y);
    if (dx > reach - 7 && tone > .6) continue;
    art.put(x, y, colors[Math.floor(tone * colors.length)], alpha);
  }
  return art;
}

function drop() {
  const art = layer(5, 5);
  ['.....', '.GG..', '.GBG.', '..GG.', '.....'].forEach((row, r) => [...row].forEach((ch, x) => ch !== '.' && art.put(x, 4 - r, { G: '#e08a24', B: BONE }[ch], 1)));
  return art;
}

const folder = process.argv[2];
const sheets = {
  glass_back: back(), glass_front: front(), glass_drop: drop(),
  glass_table: floorStain(['#511419', '#5c2a10', '#7a3a12', '#40140c'], .78),
  glass_spill: floorStain(['#bc6a1c', '#e08a24', '#bc9749', '#8c2817'], .95),
};
for (const [name, art] of Object.entries(sheets)) writeRgba(path.join(folder, name + '.png'), art.width, art.height, art.data);
