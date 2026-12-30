// 로그인 입력창·버튼 그림 생성기: node Tools/Art/login-form.mjs <출력 폴더>
// 실제 크기(1/3)로 그린다. 9-slice 경계(왼쪽, 아래, 오른쪽, 위)는 표준 출력으로 알린다.
import path from 'node:path';
import { C, mix, writeRgba } from './pixel-canvas.mjs';

const OUT = process.argv[2];
// 금색과 빨강은 login-cup.mjs의 통 림·뚜껑과 같은 값이다.
const GOLD = { shade: '#c08a3c', base: '#e0ac50', shine: '#ffdc88' };
const RED = { shade: '#8e2438', side: '#a42c40', base: '#c23a4a', shine: '#dc5a60' };
const FRAMES = {
  login_field: GOLD,
  login_field_selected: { shade: '#ffdc88', base: '#ffdc88', shine: '#fff6d0' },
  login_field_error: { shade: '#d02c44', base: '#ff3c50', shine: '#ff9088' },
};
const FELT = { shade: '#4a1228', shine: '#9c3a54' };
const FIELD = { fill: '#2a0a18', shadow: '#12040a', groove: '#5a2c28' };
const STRIPE = { shine: '#fff6e8', base: '#e8dcd8', side: '#a890a0' };
const OUTLINE = '#2c0c1c';
const LOGIN_FACE = 22, GUEST_FACE = 18;
const TEAL = { shade: '#07363a', side: '#0c4e54', base: '#146a70', shine: '#3a9a9c' };
const CHIPS = {
  login_button: { red: RED, stripe: STRIPE, stitch: GOLD.base },
  login_button_hover: { red: { shade: '#9c2c40', side: '#b63a4c', base: '#d44c58', shine: '#f07c78' }, stripe: { ...STRIPE, base: '#fff6e8' }, stitch: GOLD.shine },
  login_button_pressed: { red: { ...RED, base: '#b43444', shine: '#c23a4a' }, stripe: { ...STRIPE, shine: '#e8dcd8', base: '#d4c4c4' }, stitch: GOLD.shade, isPressed: true },
  login_button_disabled: { red: { shade: '#523640', side: '#62424c', base: '#745058', shine: '#8a646a' }, stripe: { shine: '#c0b0b0', base: '#aa9a9c', side: '#786a74' }, stitch: '#a08a70' },
  login_guest_button: { red: TEAL, stripe: STRIPE, stitch: GOLD.base, faceHeight: GUEST_FACE },
  login_guest_button_hover: { red: { shade: '#0a4c51', side: '#12666c', base: '#1c868c', shine: '#5cbcba' }, stripe: { ...STRIPE, base: '#fff6e8' }, stitch: GOLD.shine, faceHeight: GUEST_FACE },
  login_guest_button_pressed: { red: { ...TEAL, base: '#105a60', shine: '#146a70' }, stripe: { ...STRIPE, shine: '#e8dcd8', base: '#d4c4c4' }, stitch: GOLD.shade, faceHeight: GUEST_FACE, isPressed: true },
  login_guest_button_disabled: { red: { shade: '#34484c', side: '#40565a', base: '#4e666a', shine: '#688084' }, stripe: { shine: '#c0b0b0', base: '#aa9a9c', side: '#786a74' }, stitch: '#a08a70', faceHeight: GUEST_FACE },
};

function draw(name, w, h, paint, note = '') {
  const data = Buffer.alloc(w * h * 4);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
    const color = paint(x, y);
    if (color) data.set([...(Array.isArray(color) ? color : C(color)), 255], (y * w + x) * 4);
  }
  writeRgba(path.join(OUT, name), w, h, data);
  console.log(name, `${w}x${h}`, note);
}

// 펠트에 파인 황동 명판. 네 귀퉁이를 안으로 따내고, 바깥 1px은 빛을 등진 쪽이 어둡고 받는 쪽이 밝은 펠트 턱이다.
function field(name, gold) {
  const w = 30, h = 20, notch = 2, divider = 16;
  const isPlate = (x, y) => {
    const dx = Math.min(x, w - 1 - x) - 1, dy = Math.min(y, h - 1 - y) - 1;
    return dx >= 0 && dy >= 0 && !(dx < notch && dy < notch);
  };
  const AROUND = [[-1, -1], [0, -1], [1, -1], [-1, 0], [1, 0], [-1, 1], [0, 1], [1, 1]];
  const isBorder = (x, y) => isPlate(x, y) && AROUND.some(([i, j]) => !isPlate(x + i, y + j));
  draw(`${name}.png`, w, h, (x, y) => {
    if (!isPlate(x, y)) {
      if (isPlate(x + 1, y) || isPlate(x, y + 1)) return FELT.shade;
      if (isPlate(x - 1, y) || isPlate(x, y - 1)) return FELT.shine;
      return null;
    }
    if (isBorder(x, y)) return x + y < 10 ? gold.shine : (w - 1 - x) + (h - 1 - y) < 7 ? gold.shade : gold.base;
    if (isBorder(x, y - 1)) return FIELD.shadow;
    if (x === divider && y > 4 && y < h - 5) return FIELD.groove;
    return FIELD.fill;
  }, '경계 20,7,7,7 (Sliced)');
}

// 옆으로 늘인 카지노 칩. 가운데 4px은 금색 점선 한 마디라서 늘리지 않고 타일로 반복한다.
// 눌리면 윗면이 두께만큼 내려앉아 옆면이 사라진다.
function button(name, { red, stripe, stitch, faceHeight = LOGIN_FACE, isPressed = false }) {
  const end = 30, w = end * 2 + 4, thickness = 2, h = faceHeight + thickness + 2, radius = faceHeight / 2;
  const faceTop = isPressed ? 1 + thickness : 1;
  const onFace = (x, y, inset = 0) => {
    const r = radius - inset, cy = faceTop + radius, px = x + .5, py = y + .5;
    const cx = Math.max(1 + radius, Math.min(w - 1 - radius, px));
    return Math.hypot(px - cx, py - cy) <= r + .1;
  };
  const isBody = (x, y) => onFace(x, y) || !isPressed && (onFace(x, y - 1) || onFace(x, y - thickness));
  const isRing = (x, y, inset) => onFace(x, y, inset) && !onFace(x, y, inset + 1);
  const fromEnd = x => Math.min(x, w - 1 - x);
  const isStripe = (x, y) => {
    const side = fromEnd(x);
    const onEnd = side < 7 && Math.abs(y + .5 - faceTop - radius) < 3;
    const onEdge = side >= 15 && side < 21;
    return onEnd || onEdge;
  };
  // 가운데 타일과 양 끝이 이어지고 좌우·위아래가 대칭이 되도록 센다.
  const isDash = (x, y) => fromEnd(x) < 8 ? Math.abs(y + .5 - faceTop - radius) % 4 < 2 : [1, 2].includes((x - end + 400) % 4);
  draw(`${name}.png`, w, h, (x, y) => {
    if (!isBody(x, y)) return [[1, 0], [-1, 0], [0, 1], [0, -1]].some(([i, j]) => isBody(x + i, y + j)) ? OUTLINE : null;
    if (!onFace(x, y)) return fromEnd(x) > 7 && isStripe(x, y - thickness) ? stripe.side : red.shade;
    const isRim = !onFace(x, y, 3), isLit = !onFace(x - 1, y - 1) || !onFace(x, y - 1);
    if (isRim) return isStripe(x, y) ? isLit ? stripe.shine : stripe.base : isLit ? red.shine : red.side;
    if (isRing(x, y, 3)) return red.shade;
    if (isRing(x, y, 4)) return isDash(x, y) ? stitch : red.base;
    return red.base;
  }, `경계 ${end},12,${end},12 (Tiled)`);
}

const ICONS = {
  spade: [
    '....o....',
    '...ooo...',
    '..olooo..',
    '.olooooo.',
    'olooooood',
    'ooooooood',
    'ood.o.ddd',
    '....o....',
    '...ood...',
  ],
  diamond: [
    '....o....',
    '...loo...',
    '..loooo..',
    '.loooood.',
    'loooooodd',
    '.oooooDd.',
    '..ooodd..',
    '...odd...',
    '....d....',
  ],
};
const SUIT = {
  spade: { l: '#e0dae6', o: '#aca2c0', d: '#6a5e8a' },
  diamond: { l: '#ffa8a0', o: '#dc5a60', d: '#a42c40', D: '#a42c40' },
};

for (const [name, gold] of Object.entries(FRAMES)) field(name, gold);
for (const [name, chip] of Object.entries(CHIPS)) button(name, chip);
for (const [suit, rows] of Object.entries(ICONS)) draw(`login_icon_${suit}.png`, 9, 9, (x, y) => SUIT[suit][rows[y][x]]);

// 문양 위에 겹치는 반짝임. 흰 빛줄기가 왼쪽 위에서 비스듬히 지나간 뒤, 빛을 받는 모서리에 별이 잠깐 뜬다.
function glint(suit) {
  const margin = 2, cell = 9 + margin * 2, starSizes = [1, 2, 3, 2, 1], starAt = suit === 'spade' ? [4, 5] : [4, 4];
  const bandAt = [5, 8, 11, 14], frames = bandAt.length + starSizes.length;
  draw(`login_icon_${suit}_glint.png`, cell * frames, cell, (sheetX, y) => {
    const frame = Math.floor(sheetX / cell), x = sheetX % cell;
    const shape = SUIT[suit][ICONS[suit][y - margin]?.[x - margin]];
    if (frame < bandAt.length) {
      const behindBand = bandAt[frame] - (x - margin) - (y - margin);
      return shape && behindBand >= 0 && behindBand < 3 ? behindBand < 2 ? '#ffffff' : mix(shape, '#ffffff', .5) : null;
    }
    const dx = Math.abs(x - starAt[0]), dy = Math.abs(y - starAt[1]), size = starSizes[frame - bandAt.length];
    if (dx && dy) return null;
    return dx + dy < size ? '#ffffff' : dx + dy === size ? '#ffe8b0' : null;
  }, `cell ${cell}, ${frames}장`);
}

// PixelButtonLight.shader가 읽는 지도(색이 아니라 숫자). RG: 테두리를 한 바퀴 도는 위치(0~65535), B: 금빛 세기, A: 흰 빛이 지나는 자리.
function buttonLight(name, w, faceHeight) {
  const h = faceHeight + 4, radius = faceHeight / 2, faceTop = 1, end = 30, cy = faceTop + radius, left = 1 + radius, right = w - 1 - radius;
  const straight = right - left, arc = Math.PI * (radius - 1.5), around = 2 * (straight + arc);
  const insetOf = (x, y) => radius + .1 - Math.hypot(x + .5 - Math.max(left, Math.min(right, x + .5)), y + .5 - cy);
  const ringOf = (x, y) => Math.floor(insetOf(x, y));
  const travelOf = (x, y) => {
    const px = x + .5, py = y + .5;
    if (px >= right) return straight + arc * (Math.atan2(py - cy, px - right) / Math.PI + .5);
    if (px <= left) return 2 * straight + arc + arc * (Math.atan2(cy - py, left - px) / Math.PI + .5);
    return py < cy ? px - left : straight + arc + right - px;
  };
  const isDash = (x, y) => {
    const side = Math.min(x, w - 1 - x);
    return ringOf(x, y) === 4 && (side < 8 ? Math.abs(y + .5 - cy) % 4 < 2 : [1, 2].includes((x - end + 400) % 4));
  };
  const NEAR = [[1, 0], [-1, 0], [0, 1], [0, -1]], FAR = [[1, 1], [1, -1], [-1, 1], [-1, -1], [0, 2], [0, -2]];
  const data = Buffer.alloc(w * h * 4);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
    const ring = ringOf(x, y);
    if (ring < 0) continue;
    const travel = Math.min(65535, Math.floor(travelOf(x, y) / around * 65536));
    const gold = isDash(x, y) ? 255 : NEAR.some(([i, j]) => isDash(x + i, y + j)) ? 120 : FAR.some(([i, j]) => isDash(x + i, y + j)) ? 56 : 0;
    data.set([travel >> 8, travel & 255, gold, ring === 1 ? 255 : ring === 0 || ring === 2 ? 128 : 0], (y * w + x) * 4);
  }
  writeRgba(path.join(OUT, `${name}.png`), w, h, data);
  console.log(`${name}.png`, `${w}x${h}`, '색 공간 변환 없이(sRGB 끔) 가져온다');
}

for (const suit of Object.keys(ICONS)) glint(suit);
buttonLight('login_button_light', 144, LOGIN_FACE);
buttonLight('login_guest_button_light', 112, GUEST_FACE);
