// 작은 UI 스프라이트용 공용 도구. 색은 '#rrggbb', ['#rrggbb', 투명도], null(빈 칸) 중 하나로 돌려준다.
import path from 'node:path';
import { C, writeRgba } from './pixel-canvas.mjs';

export function draw(w, h, colorAt) {
  const data = Buffer.alloc(w * h * 4);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
    const c = colorAt(x, y);
    if (c) { const [hex, a] = Array.isArray(c) ? c : [c, 1]; data.set([...C(hex), Math.round(a * 255)], (y * w + x) * 4); }
  }
  return { w, h, data };
}

// rows의 글자를 legend의 색으로 바꾼다. 없는 글자는 빈 칸.
export const drawRows = (rows, legend) => draw(Math.max(...rows.map(r => r.length)), rows.length, (x, y) => legend[rows[y][x]] ?? null);

export const saverTo = folder => (name, s) => { writeRgba(path.join(folder, `${name}.png`), s.w, s.h, s.data); console.log(name, `${s.w}x${s.h}`); };

// 모서리를 한 칸씩 계단으로 깎은 상자의 테두리부터의 깊이. 밖이면 -1.
export function depthAt(x, y, w, h, cut) {
  const dx = Math.min(x, w - 1 - x), dy = Math.min(y, h - 1 - y);
  if (dx < 0 || dy < 0 || dx + dy < cut) return -1;
  return Math.min(dx, dy, dx + dy - cut);
}
