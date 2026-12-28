// 전구를 두른 카지노 틀. 아이템 뽑기, 도감, 설정, 클리어 창이 같이 쓴다. 실제 크기의 1/4로 그린다.
import { depthAt, draw } from './pixel-sprite.mjs';

export const INK = '#1c0a12', BONE = '#fff4d8', GOLD = '#ffd860', AMBER = '#d9982c', BRONZE = '#8a5322';
const WOOD = ['#c46a35', '#a34f26', '#7c3719'];
const RIM = 13, BULB_GAP = 12, GLOW = 5;
const metal = (step, last) => step === 0 ? GOLD : step < last ? AMBER : BRONZE;

// felt: 안쪽 천의 색 다섯 개(밝은 것부터). light: 가운데 둥근 빛의 세로 자리(0~1)
export function createCabinet(w, h, felt, light = .55) {
  const bulbs = [];
  const across = Math.round((w - RIM) / BULB_GAP), down = Math.round((h - RIM) / BULB_GAP);
  const spot = (n, count, size) => Math.round(6 + n * (size - RIM) / count);
  for (let n = 0; n < across; n++) bulbs.push([spot(n, across, w), 6]);
  for (let n = 0; n < down; n++) bulbs.push([w - 7, spot(n, down, h)]);
  for (let n = across; n > 0; n--) bulbs.push([spot(n, across, w), h - 7]);
  for (let n = down; n > 0; n--) bulbs.push([6, spot(n, down, h)]);
  const bulbAt = (x, y) => bulbs.findIndex(([bx, by]) => Math.abs(x - bx) <= 2 && Math.abs(y - by) <= 2);

  const frame = draw(w, h, (x, y) => {
    const d = depthAt(x, y, w, h, 4);
    if (d < 0) return null;
    if (d === 0) return INK;
    if (d < 3) return x + y < (w + h) / 2 ? metal(d - 1, 2) : d === 1 ? AMBER : BRONZE;
    if (d < 10) {
      const n = bulbAt(x, y);
      if (n >= 0) { const dx = Math.abs(x - bulbs[n][0]), dy = Math.abs(y - bulbs[n][1]); if (dx + dy < 4) return dx + dy > 2 ? INK : dx + dy === 0 ? AMBER : BRONZE; }
      return d === 3 ? WOOD[0] : d === 9 ? WOOD[2] : (x * 3 + y * 7 + (x >> 3) * 5) % 23 < 2 ? WOOD[2] : WOOD[1];
    }
    if (d === 10) return INK;
    if (d === 11) return AMBER;
    if (d === 12) return INK;
    const wide = Math.hypot((x - w / 2) / w, (y - h * light) / h);
    const shade = wide < .24 ? 2 : wide < .42 ? 3 : 4;
    const edge = Math.abs(wide - .24) < .02 || Math.abs(wide - .42) < .02;
    const tone = felt[edge && (x + y) % 2 ? Math.min(shade + 1, 4) : shade];
    const suit = (x + 6) % 24 < 5 && (y + ((x + 6) % 48 < 24 ? 0 : 12)) % 24 < 5 && Math.abs((x + 6) % 24 - 2) + Math.abs((y + ((x + 6) % 48 < 24 ? 0 : 12)) % 24 - 2) < 3;
    if (suit) return felt[Math.max(shade - 1, 2)];
    return y % 3 === 2 ? felt[Math.min(shade + 1, 4)] : tone;
  });

  // 전구 불빛 세 장. 차례로 넘기면 불빛이 테두리를 돈다.
  const lamps = [0, 1, 2].map(phase => draw(w + GLOW * 2, h + GLOW * 2, (px, py) => {
    const x = px - GLOW, y = py - GLOW;
    let near = 99;
    bulbs.forEach(([bx, by], n) => { if (n % 3 === phase) near = Math.min(near, Math.hypot(x - bx, y - by)); });
    if (near < 1.1) return '#ffffff';
    if (near < 2.5) return '#ffe9a0';
    if (near < 3.7) return ['#ffb43c', .5];
    return near < 6 ? ['#ff8a2c', .22] : null;
  }));

  return { frame, lamps };
}
