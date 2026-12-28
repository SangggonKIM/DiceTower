// SPEED 버튼의 계기판: node Tools/Art/speed-button.mjs <출력 폴더>
// 실제 크기(1/2)로 그린다. 판은 AUTO 버튼의 auto_plate를 같이 쓰고, 글자와 눈금 등의 색은 게임에서 입힌다.
import { draw, saverTo } from './pixel-sprite.mjs';

const save = saverTo(process.argv[2]);
const INK = '#1c0a12', BONE = '#fff4d8', GOLD = '#ffd860', AMBER = '#d9982c', BRONZE = '#8a5322';
const SIZE = 29, CENTER = SIZE / 2;

save('speed_dial', draw(SIZE, SIZE + 1, (x, y) => {
  const dx = x + .5 - CENTER, dy = y + .5 - CENTER, r = Math.hypot(dx, dy);
  if (r > CENTER) return y > CENTER && Math.hypot(dx, dy - 1) <= CENTER ? INK : null;
  if (r > 13.3) return INK;
  if (r > 11.2) return dx + dy < -8 ? GOLD : dx + dy < 6 ? AMBER : BRONZE;
  if (r > 10.2) return INK;
  return dy < -3 ? '#1d0510' : '#2a0612';
}));

save('speed_lamp', draw(3, 3, () => '#ffffff'));

// 바늘은 돌린 그림을 각도마다 따로 그려서 픽셀이 어긋나지 않게 한다. 위를 0도로 -135도부터 5도씩 55장.
const FIRST_DEGREES = -135, STEP_DEGREES = 5, COUNT = 55, COLUMNS = 11;
const needleAt = (dx, dy, degrees) => {
  const turn = degrees * Math.PI / 180, along = dx * Math.sin(turn) - dy * Math.cos(turn), side = dx * Math.cos(turn) + dy * Math.sin(turn);
  const r = Math.hypot(dx, dy);
  if (r < 1) return INK;
  if (along > 0 && along < 9.6 && Math.abs(side) < (along < 6 ? 1.15 : .75)) return side < -.35 && along < 7 ? BONE : '#ff4a55';
  if (r < 4.6) return dx + dy < -2.5 ? BONE : dx + dy < 3 ? GOLD : AMBER;
  return r < 5.4 ? INK : null;
};
save('speed_needle', draw(SIZE * COLUMNS, SIZE * COUNT / COLUMNS, (x, y) => {
  const frame = Math.floor(y / SIZE) * COLUMNS + Math.floor(x / SIZE);
  return needleAt(x % SIZE + .5 - CENTER, y % SIZE + .5 - CENTER, FIRST_DEGREES + frame * STEP_DEGREES);
}));
