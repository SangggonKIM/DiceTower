// TOTAL GOLD·THIS ROLL 간판: node Tools/Art/marquee-sign.mjs <출력 폴더>
// 실제 크기(1/3)로 그린다. 나무 테두리는 옆 패널(ui-panel.mjs)과 같은 계열이고, 검은 윤곽선은 두르지 않는다.
import path from 'node:path';
import { C, mix, hash, writeRgba } from './pixel-canvas.mjs';

const OUT = process.argv[2];
const W = 124, H = 43, FRAME = 7, BULB_GAP = 9, BULB_CENTER = 3, GLOW_MARGIN = 4, CHASING_HEADS = 2;
const WOOD = ['#ae5a2a', '#b3602e', '#b3602e', '#b86532'];
const FACES = {
  marquee_gold: { rim: '#1c6a6e', face: '#0b4a50', low: '#083c42' },
  marquee_roll: { rim: '#b04440', face: '#8c272b', low: '#762024' },
};

const sheetOf = (width, height) => ({ width, height, data: Buffer.alloc(width * height * 4) });
const put = (sheet, x, y, rgb, alpha) => { if (x >= 0 && y >= 0 && x < sheet.width && y < sheet.height && alpha > 0) sheet.data.set([...rgb.map(Math.round), Math.round(alpha * 255)], (y * sheet.width + x) * 4); };
const each = (sheet, draw) => { for (let y = 0; y < sheet.height; y++) for (let x = 0; x < sheet.width; x++) draw(x, y); };
const save = (name, sheet) => { writeRgba(path.join(OUT, name + '.png'), sheet.width, sheet.height, sheet.data); console.log(name, `${sheet.width}x${sheet.height}`); };

// 왼쪽 위에서 시작해 시계 방향으로 한 바퀴 돈다.
const BULBS = [];
const right = W - 1 - BULB_CENTER, bottom = H - 1 - BULB_CENTER;
for (let x = BULB_CENTER; x < right; x += BULB_GAP) BULBS.push([x, BULB_CENTER]);
for (let y = BULB_CENTER; y < bottom; y += BULB_GAP) BULBS.push([right, y]);
for (let x = right; x > BULB_CENTER; x -= BULB_GAP) BULBS.push([x, bottom]);
for (let y = bottom; y > BULB_CENTER; y -= BULB_GAP) BULBS.push([BULB_CENTER, y]);

const isSign = (x, y) => { const dx = Math.min(x, W - 1 - x), dy = Math.min(y, H - 1 - y); return dx >= 0 && dy >= 0 && dx + dy >= 2; };
const bulbAt = (x, y) => BULBS.findIndex(([cx, cy]) => Math.abs(x - cx) <= 1 && Math.abs(y - cy) <= 1);

function bulbColor(index, x, y) {
  const [cx, cy] = BULBS[index], [light, body, low] = index % 2 ? ['#ffc06a', '#ee9a30', '#d9822a'] : ['#fff0a0', '#f4cc48', '#e2b03a'];
  return C(x < cx && y < cy ? light : x > cx || y > cy ? low : body);
}

function signColor(x, y, { rim, face, low }) {
  const bulb = bulbAt(x, y);
  if (bulb >= 0) return bulbColor(bulb, x, y);
  const depth = Math.min(x, y, W - 1 - x, H - 1 - y), isUpper = Math.min(x, y) <= Math.min(W - 1 - x, H - 1 - y);
  if (depth < FRAME) {
    if (depth === 0 || !isSign(x - 1, y) || !isSign(x + 1, y)) return C(isUpper ? '#dc9258' : '#7c3c1a');
    if (depth === FRAME - 1) return C(isUpper ? '#7c3c1a' : '#d08048');
    return C(WOOD[Math.floor(hash(x >> 1, y >> 1) * WOOD.length)]);
  }
  if (depth === FRAME) return C(rim);
  // 위 테두리가 판에 드리운 그늘과, 옆 패널의 펠트와 같은 옅은 가로줄.
  const ground = mix(face, low, (y - FRAME) / (H - FRAME * 2));
  return y === FRAME + 1 ? mix(ground, '#000000', .22) : y % 4 === 1 ? mix(ground, '#ffffff', .035) : ground;
}

for (const [name, colors] of Object.entries(FACES)) {
  const sheet = sheetOf(W, H);
  each(sheet, (x, y) => { if (isSign(x, y)) put(sheet, x, y, signColor(x, y, colors), 1); });
  save(name, sheet);
}

const flash = sheetOf(W, H);
each(flash, (x, y) => { if (isSign(x, y)) put(flash, x, y, [255, 255, 255], 1); });
save('marquee_flash', flash);

// 전구가 한꺼번에 켜졌을 때의 빛. lights는 PixelButtonLight.shader가 읽는 지도다(색이 아니라 숫자. RG: 도는 위치, B: 숨 쉬는 빛, A: 지나가는 빛).
const lamps = sheetOf(W + GLOW_MARGIN * 2, H + GLOW_MARGIN * 2), lights = sheetOf(lamps.width, lamps.height);
each(lamps, (px, py) => {
  const x = px - GLOW_MARGIN, y = py - GLOW_MARGIN;
  let nearest = 0, distance = 1e9;
  BULBS.forEach(([cx, cy], index) => { const far = Math.hypot(x - cx, y - cy); if (far < distance) { distance = far; nearest = index; } });
  const isBulb = distance < 1.5, halo = [1, 1, .5, .3, .16, .07][Math.floor(distance)] ?? 0;
  put(lamps, px, py, C(isBulb ? '#fff6cf' : '#ffc45a'), isBulb ? 1 : halo * .8);
  if (halo <= 0) return;
  const travel = Math.floor((nearest * CHASING_HEADS / BULBS.length % 1) * 65535);
  lights.data.set([travel >> 8, travel & 255, Math.round((isBulb ? .5 : halo * .35) * 255), Math.round((isBulb ? 1 : halo * .62) * 255)], (py * lights.width + px) * 4);
});
save('marquee_lamps', lamps);
save('marquee_lights', lights);
console.log('전구', BULBS.length);
