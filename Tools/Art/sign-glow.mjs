// 간판 글자 빛: node Tools/Art/sign-glow.mjs <bg_casino_dark.png> <출력 폴더> (ffmpeg 필요)
// 배경 그림은 고치지 않고, DICE TOWER 글자 자리만 뽑아 겹칠 그림을 만든다.
import path from 'node:path';
import { execFileSync } from 'node:child_process';
import { C, writeRgba } from './pixel-canvas.mjs';

const [, , BACKGROUND, OUT] = process.argv;
const W = 640, SIGN = { x: 260, y: 90, w: 128, h: 56 };
const bg = execFileSync('ffmpeg', ['-v', 'error', '-i', BACKGROUND, '-vf', `scale=${W}:-1:flags=neighbor`, '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-'], { maxBuffer: 1 << 26 });
const isLetter = (x, y) => { if (x < 0 || y < 3 || x >= SIGN.w || y >= 52) return false; // 위아래의 간판 테두리는 뺀다
  const i = ((y + SIGN.y) * W + x + SIGN.x) * 3; return bg[i] + bg[i + 1] > 120; };
const data = Buffer.alloc(SIGN.w * SIGN.h * 4);
let count = 0;
for (let y = 0; y < SIGN.h; y++) for (let x = 0; x < SIGN.w; x++) {
  let far = 9;
  for (let dy = -2; dy <= 2; dy++) for (let dx = -2; dx <= 2; dx++) if (isLetter(x + dx, y + dy)) far = Math.min(far, Math.max(Math.abs(dx), Math.abs(dy)));
  if (far > 2) continue;
  if (far === 0) count++;
  data.set([...C(far === 0 ? '#fff6cf' : '#ffb03a'), [255, 130, 60][far]], (y * SIGN.w + x) * 4);
}
writeRgba(path.join(OUT, 'bg_casino_sign_glow.png'), SIGN.w, SIGN.h, data);
console.log('bg_casino_sign_glow', count);
