// 구매 수량을 크게 올릴 때 도미노 뒤에서 튀어나오는 조각: node Tools/Art/quantity-burst.mjs <출력 폴더>
// 실제 크기(1/2)로 그린다. 앞의 세 칸은 작은 주사위, 뒤의 두 칸은 별빛.
import path from 'node:path';
import { C, writeRgba } from './pixel-canvas.mjs';

const CELL = 13;
const INK = { o: '#fff8ef', b: '#ffe9d6', s: '#d9a98c', d: '#b98a72', '@': '#2a1420', r: '#ff3355', y: '#ffe600', w: '#ffffff', a: '#ffb020', c: '#00f0ff' };
const die = (...pips) => {
  const rows = ['.ooooooooooo.', 'obbbbbbbbbbbb', ...Array(8).fill('obbbbbbbbbbbb'), 'sssssssssssss', 'sssssssssssss', '.ddddddddddd.'].map(row => [...row]);
  for (const [x, y, ink] of pips) for (const [dx, dy] of [[0, 0], [1, 0], [0, 1], [1, 1]]) rows[y + dy][x + dx] = ink;
  return rows;
};
const spark = (edge, core) => Array.from({ length: CELL }, (_, y) => Array.from({ length: CELL }, (_, x) => {
  const dx = Math.abs(x - 6), dy = Math.abs(y - 6);
  if ((dx === 0 && dy <= 3) || (dy === 0 && dx <= 3) || dx + dy <= 2) return core;
  return dx * dy === 0 || dx + dy <= 3 ? edge : '.';
}));
const CELLS = [
  die([6, 5, 'r']),
  die([2, 2, '@'], [6, 5, '@'], [9, 8, '@']),
  die([2, 2, '@'], [9, 2, '@'], [2, 5, '@'], [9, 5, '@'], [2, 8, '@'], [9, 8, '@']),
  spark('y', 'w'),
  spark('c', 'w'),
];

const width = CELL * CELLS.length, sheet = Buffer.alloc(width * CELL * 4);
CELLS.forEach((rows, index) => rows.forEach((row, y) => row.forEach((ink, x) => {
  if (ink !== '.') sheet.set([...C(INK[ink]), 255], (y * width + index * CELL + x) * 4);
})));
writeRgba(path.join(process.argv[2], 'ui_quantity_burst.png'), width, CELL, sheet);
console.log('ui_quantity_burst.png', `${width}x${CELL}`, `cell ${CELL}x${CELL}, ${CELLS.length}장`);
