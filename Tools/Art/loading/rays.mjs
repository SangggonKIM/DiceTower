// LOADING 글자 밑에서 바깥쪽으로 뻗는 짧은 빛살 8개. 화면에서의 가로 위치로 기울기를 정한다.
import path from 'node:path';
import { writeRgba } from '../pixel-canvas.mjs';

const CELL = 21, COUNT = 8, SPACING = 50, FAN_HEIGHT = 147, HALF_LENGTH = 8.5, HALF_WIDTH = 1.3;

export function saveRays(folder, name) {
  const width = CELL * COUNT, sheet = Buffer.alloc(width * CELL * 4);
  for (let index = 0; index < COUNT; index++) {
    const angle = Math.atan((index - (COUNT - 1) / 2) * SPACING / FAN_HEIGHT), along = [Math.sin(angle), Math.cos(angle)];
    for (let y = 0; y < CELL; y++) for (let x = 0; x < CELL; x++) {
      const dx = x - (CELL - 1) / 2, dy = y - (CELL - 1) / 2, length = dx * along[0] + dy * along[1], side = Math.abs(dx * along[1] - dy * along[0]);
      // 바깥쪽 끝으로 갈수록 가늘어진다.
      const taper = HALF_WIDTH * (1 - Math.max(0, length) / HALF_LENGTH * .55);
      if (Math.abs(length) <= HALF_LENGTH && side <= taper) sheet.set([255, 255, 255, 255], (y * width + index * CELL + x) * 4);
    }
  }
  writeRgba(path.join(folder, `${name}.png`), width, CELL, sheet);
  console.log(`${name}.png`, `${width}x${CELL}`, `cell ${CELL}x${CELL}, ${COUNT}장`);
}
