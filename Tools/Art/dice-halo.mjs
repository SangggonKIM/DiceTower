// 희귀 주사위 뒤 후광(44x44, 주사위 22px의 두 배): node Tools/Art/dice-halo.mjs <출력 파일>
// 색은 PixelDice 셰이더가 입히므로 흰색이고, 밝기는 도트처럼 몇 단계로 끊는다.
import { writeRgba } from './pixel-canvas.mjs';

const SIZE = 44, DIE_HALF = 10, REACH = 11, STEPS = 7;
const data = Buffer.alloc(SIZE * SIZE * 4);
for (let y = 0; y < SIZE; y++) for (let x = 0; x < SIZE; x++) {
  const dx = Math.max(0, Math.abs(x + .5 - SIZE / 2) - DIE_HALF + 2), dy = Math.max(0, Math.abs(y + .5 - SIZE / 2) - DIE_HALF + 2);
  const near = Math.max(0, 1 - Math.hypot(dx, dy) / (REACH + 1));
  data.fill(255, (y * SIZE + x) * 4, (y * SIZE + x) * 4 + 3);
  data[(y * SIZE + x) * 4 + 3] = Math.round(Math.ceil(near ** 1.6 * STEPS) / STEPS * near * 255);
}
writeRgba(process.argv[2], SIZE, SIZE, data);
