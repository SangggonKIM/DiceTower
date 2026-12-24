// 카지노 칩이 옆으로 돈다. 정면을 볼 때마다 빛줄기가 면을 훑고 지나간다. 반 바퀴가 한 바퀴처럼 이어진다.
import { blend, clamp01, shade } from './show-canvas.mjs';

export const CHIP_FRAMES = 26;
const STRIPES = 8;
const BIG = { x: 80, y: 62, radius: 42, thickness: 12, turn: 0, base: '#c81e3a', stripe: '#fff4dc', core: '#1b1030', trim: '#ffc83c', mark: '#ffd75a' };
const SMALL = [
  { x: 20, y: 92, radius: 14, thickness: 5, turn: .35, base: '#1f5fd8', stripe: '#eef6ff', core: '#0c1c4a', trim: '#5ad2ff', mark: '#8ff0ff' },
  { x: 140, y: 92, radius: 14, thickness: 5, turn: .7, base: '#d08a12', stripe: '#fff4dc', core: '#4a2404', trim: '#ffe600', mark: '#fff08a' },
];
const SPARKLES = [[30, 30, 0], [128, 22, 7], [118, 104, 13], [44, 108, 19], [140, 60, 22], [18, 62, 10]];

function isSpade(u, v) {
  const body = (u - .36) ** 2 + (v - .22) ** 2 < .17 || (u + .36) ** 2 + (v - .22) ** 2 < .17 || (v > -.95 && v < .3 && Math.abs(u) < (v + .95) * .62);
  return body || (v >= .2 && v < .9 && Math.abs(u) < .1 + Math.max(0, v - .5) * .7);
}

function faceColor(chip, u, v, facing) {
  const r = Math.hypot(u, v), angle = (Math.atan2(v, u) / (Math.PI * 2) + 1 + .5 / STRIPES) % 1, light = .55 + facing * .5;
  if (r > .965) return { color: shade(chip.base, .35), glow: 0 };
  if (r > .72) return angle * STRIPES % 1 < .42 ? { color: shade(chip.stripe, light), glow: .3 } : { color: shade(chip.base, light), glow: .25 };
  if (r > .66) return { color: shade(chip.trim, light + .1), glow: .7 };
  if (r > .54) return angle * 24 % 1 < .5 ? { color: shade(chip.stripe, light), glow: .3 } : { color: shade(chip.base, light * .8), glow: .1 };
  if (r > .49) return { color: shade(chip.trim, light), glow: .5 };
  return isSpade(u / .4, v / .4) ? { color: shade(chip.mark, light + .15), glow: 1 } : { color: shade(chip.core, light), glow: 0 };
}

function drawChip(canvas, chip, frame) {
  const turn = ((frame / CHIP_FRAMES + chip.turn) % 1 - .5) * Math.PI, sin = Math.sin(turn), cos = Math.max(Math.cos(turn), .02);
  const { x: cx, y: cy, radius, thickness } = chip, faceX = cx + sin * thickness / 2;
  // 빛줄기는 정면 근처에서만 왼쪽 위에서 오른쪽 아래로 지나간다.
  const sweep = turn / (Math.PI / 2) * 2.6;
  for (let y = Math.floor(cy - radius); y <= cy + radius; y++) {
    const v = (y - cy) / radius, half = Math.sqrt(Math.max(0, 1 - v * v));
    if (half === 0) continue;
    const reach = half * radius * cos + Math.abs(sin) * thickness / 2;
    for (let x = Math.ceil(cx - reach); x <= cx + reach; x++) {
      const u = (x - faceX) / (radius * cos);
      if (u * u + v * v <= 1) {
        const face = faceColor(chip, u, v, cos), band = clamp01(1 - Math.abs(u * .8 + v * .6 - sweep) / .2) * cos;
        canvas.put(x, y, blend(face.color, '#ffffff', band * .85), face.glow + band * .9);
        continue;
      }
      const side = -Math.sign(sin) || 1, along = clamp01((side * (x - cx) + Math.abs(sin) * thickness / 2 - half * radius * cos) / (Math.abs(sin) * thickness) * -1 + 1);
      const angle = (Math.atan2(v, side * half) / (Math.PI * 2) + 1 + .5 / STRIPES) % 1, light = .45 + half * .5 * Math.abs(sin) + (along > .4 && along < .6 ? .2 : 0);
      const isStripe = angle * STRIPES % 1 < .42;
      canvas.put(x, y, shade(isStripe ? chip.stripe : chip.base, light), isStripe ? .35 : .2);
    }
  }
}

export function drawChips(canvas, frame) {
  for (const chip of SMALL) drawChip(canvas, { ...chip, y: chip.y + Math.sin((frame / CHIP_FRAMES + chip.turn) * Math.PI * 2) * 5 }, frame);
  drawChip(canvas, BIG, frame);
  for (const [x, y, start] of SPARKLES) {
    const age = (frame - start + CHIP_FRAMES) % CHIP_FRAMES;
    if (age < 6) canvas.sparkle(x, y, [1, 3, 5, 4, 2, 1][age], age < 3 ? '#ffffff' : '#ffe08a');
  }
}
