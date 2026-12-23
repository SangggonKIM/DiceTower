// 로그인 제목 글자 생성기: node Tools/Art/login-title.mjs <출력 폴더>
// DICE TOWER 아홉 글자를 주사위로 쌓아 글자마다 title_N_x.png로 나눠 그린다. 실제 크기(1/3).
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
const FACE = '#f2f0f6', SHINE = '#ffffff', SEAM = '#cbc5d8', SIDE = '#aea6c2', SIDE_SEAM = '#978eae', OUTLINE = '#6a5f86', PIP = '#16111f';
const PIPS = { 1: [[0, 0]], 2: [[-1, -1], [1, 1]], 3: [[-1, -1], [0, 0], [1, 1]], 4: [[-1, -1], [1, -1], [-1, 1], [1, 1]], 5: [[-1, -1], [1, -1], [0, 0], [-1, 1], [1, 1]], 6: [[-1, -1], [1, -1], [-1, 0], [1, 0], [-1, 1], [1, 1]] };

function drawLetter([letter, ...rows], order) {
  const w = rows[0].length * DIE + MARGIN * 2, h = rows.length * DIE + DEPTH + MARGIN * 2;
  const body = Buffer.alloc(w * h * 4), solid = new Set();
  const put = (x, y, color) => body.set([...C(color), 255], (y * w + x) * 4);
  const isDie = (column, row) => rows[row]?.[column] === 'X';
  const paintSolid = (x, y, color) => { put(x, y, color); solid.add(y * w + x); };

  const dice = rows.flatMap((line, row) => [...line].flatMap((mark, column) => mark === 'X' ? [{ column, row }] : []));
  for (const { column, row } of dice) {
    const left = MARGIN + column * DIE, bottom = MARGIN + (row + 1) * DIE;
    if (isDie(column, row + 1)) continue;
    for (let y = 0; y < DEPTH; y++) for (let x = 0; x < DIE; x++) {
      paintSolid(left + x, bottom + y, x === DIE - 1 ? SIDE_SEAM : SIDE);
    }
    for (const x of [2, 3, 6, 7]) for (const y of [2, 3]) put(left + x, bottom + y, PIP);
  }
  for (const { column, row } of dice) {
    const left = MARGIN + column * DIE, top = MARGIN + row * DIE, number = 1 + Math.floor(hash(column * 3 + order * 17 + 1, row * 5 + order) * 6);
    for (let y = 0; y < DIE; y++) for (let x = 0; x < DIE; x++) {
      const isSeam = x === DIE - 1 || y === DIE - 1, isShine = x === 0 || y === 0;
      paintSolid(left + x, top + y, isSeam ? SEAM : isShine ? SHINE : FACE);
    }
    for (const [i, j] of PIPS[number]) {
      const reach = number === 1 ? 2 : 1;
      for (let y = -reach; y < reach; y++) for (let x = -reach; x < reach; x++) {
        if (reach === 2 && (x === -2 || x === 1) && (y === -2 || y === 1)) continue;
        put(left + DIE / 2 + i * 3 + x, top + DIE / 2 + j * 3 + y, PIP);
      }
    }
  }
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
    if (solid.has(y * w + x)) continue;
    const isBeside = [[1, 0], [-1, 0], [0, 1], [0, -1]].some(([i, j]) => x + i >= 0 && x + i < w && solid.has((y + j) * w + x + i));
    if (isBeside) put(x, y, OUTLINE);
  }
  const name = `title_${order + 1}_${letter}`;
  writeRgba(path.join(OUT, `${name}.png`), w, h, body);
  console.log(name, `${w}x${h}`);
}

LETTERS.forEach(drawLetter);
