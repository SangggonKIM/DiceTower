// 로그인 제목 글자 생성기: node Tools/Art/login-title.mjs <출력 폴더>
// DICE TOWER 아홉 글자를 주사위로 쌓아 글자마다 몸체(title_N_x.png)와 빛(title_N_x_glow.png)으로 나눠 그린다. 실제 크기(1/3).
import path from 'node:path';
import { C, hash, writeRgba } from './pixel-canvas.mjs';

const OUT = process.argv[2];
const DIE = 10, DEPTH = 8, MARGIN = 6;
const LETTERS = [
  ['d', 'XX..', 'X.X.', 'X..X', 'X..X', 'X..X', 'X.X.', 'XX..'],
  ['i', 'X', 'X', 'X', 'X', 'X', 'X', 'X'],
  ['c', '..XX.', '.X..X', 'X....', 'X....', 'X....', '.X..X', '..XX.'],
  ['e', 'XXXXX', 'X....', 'X....', 'XXXXX', 'X....', 'X....', 'XXXXX'],
  ['t', 'XXXXX', '..X..', '..X..', '..X..', '..X..', '..X..', '..X..'],
  ['o', '.XXX.', 'X...X', 'X...X', 'X...X', 'X...X', 'X...X', '.XXX.'],
  ['w', 'X..X..X', 'X..X..X', 'X..X..X', 'X..X..X', 'X..X..X', '.X.X.X.', '..X.X..'],
  ['e', 'XXXXX', 'X....', 'X....', 'XXXXX', 'X....', 'X....', 'XXXXX'],
  ['r', 'XXX.', 'X..X', 'X..X', 'XXX.', 'X..X', 'X..X', 'X..X'],
];
const FACE = '#b6abcc', SHINE = '#dad2e8', SEAM = '#9589b2', SIDE = '#6f619a', SIDE_SEAM = '#5f528a', OUTLINE = '#54487c';
const CYAN = { lit: '#18d0ff', core: '#a8f8ff', dim: '#2858a0' }, CRIMSON = { lit: '#ff2c44', core: '#ffb8a8', dim: '#982040' };
const PIPS = { 1: [[0, 0]], 2: [[-1, -1], [1, 1]], 3: [[-1, -1], [0, 0], [1, 1]], 4: [[-1, -1], [1, -1], [-1, 1], [1, 1]], 5: [[-1, -1], [1, -1], [0, 0], [-1, 1], [1, 1]], 6: [[-1, -1], [1, -1], [-1, 0], [1, 0], [-1, 1], [1, 1]] };
const dither = (x, y) => [0, .5, .75, .25][(y & 1) * 2 + (x & 1)];

function drawLetter([letter, ...rows], order) {
  const w = rows[0].length * DIE + MARGIN * 2, h = rows.length * DIE + DEPTH + MARGIN * 2;
  const body = Buffer.alloc(w * h * 4), glow = Buffer.alloc(w * h * 4), solid = new Set(), lights = [];
  const put = (layer, x, y, color, alpha = 1) => layer.set([...(Array.isArray(color) ? color : C(color)), Math.round(alpha * 255)], (y * w + x) * 4);
  const isDie = (column, row) => rows[row]?.[column] === 'X';
  const light = (x, y, color, isCore) => { put(body, x, y, color.dim); lights.push({ x, y, color, isCore }); };
  const paintSolid = (x, y, color) => { put(body, x, y, color); solid.add(y * w + x); };

  const dice = rows.flatMap((line, row) => [...line].flatMap((mark, column) => mark === 'X' ? [{ column, row }] : []));
  for (const { column, row } of dice) {
    const left = MARGIN + column * DIE, bottom = MARGIN + (row + 1) * DIE;
    if (isDie(column, row + 1)) continue;
    for (let y = 0; y < DEPTH; y++) for (let x = 0; x < DIE; x++) {
      paintSolid(left + x, bottom + y, x === DIE - 1 ? SIDE_SEAM : SIDE);
    }
    for (const x of [2, 3, 6, 7]) for (const y of [2, 3]) light(left + x, bottom + y, CYAN, false);
  }
  for (const { column, row } of dice) {
    const left = MARGIN + column * DIE, top = MARGIN + row * DIE, number = 1 + Math.floor(hash(column * 3 + order * 17 + 1, row * 5 + order) * 6);
    for (let y = 0; y < DIE; y++) for (let x = 0; x < DIE; x++) {
      const isSeam = x === DIE - 1 || y === DIE - 1, isShine = x === 0 || y === 0;
      paintSolid(left + x, top + y, isSeam ? SEAM : isShine ? SHINE : FACE);
    }
    for (const [i, j] of PIPS[number]) {
      const color = number === 1 ? CRIMSON : CYAN, reach = number === 1 ? 2 : 1;
      for (let y = -reach; y < reach; y++) for (let x = -reach; x < reach; x++) {
        if (reach === 2 && (x === -2 || x === 1) && (y === -2 || y === 1)) continue;
        light(left + DIE / 2 + i * 3 + x, top + DIE / 2 + j * 3 + y, color, reach === 2 ? x >= -1 && x < 1 && y >= -1 && y < 1 : x < 0 && y < 0);
      }
    }
  }
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
    if (!solid.has(y * w + x)) {
      const isBeside = [[1, 0], [-1, 0], [0, 1], [0, -1]].some(([i, j]) => x + i >= 0 && x + i < w && solid.has((y + j) * w + x + i));
      if (isBeside) put(body, x, y, OUTLINE);
    }
    let sum = 0; const color = [0, 0, 0];
    for (const spot of lights) {
      const far = Math.hypot(spot.x - x, spot.y - y);
      if (far >= 6) continue;
      const weight = (1 - far / 6) ** 2; sum += weight;
      C(spot.color.lit).forEach((v, k) => { color[k] += v * weight; });
    }
    const step = Math.floor(Math.min(1, sum / 6) * 5 + dither(x, y));
    if (step > 0) put(glow, x, y, color.map(v => Math.round(v / sum)), step * (solid.has(y * w + x) ? .05 : .13));
  }
  for (const { x, y, color, isCore } of lights) put(glow, x, y, isCore ? color.core : color.lit);
  const name = `title_${order + 1}_${letter}`;
  writeRgba(path.join(OUT, `${name}.png`), w, h, body);
  writeRgba(path.join(OUT, `${name}_glow.png`), w, h, glow);
  console.log(name, `${w}x${h}`);
}

LETTERS.forEach(drawLetter);
