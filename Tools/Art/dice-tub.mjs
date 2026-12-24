// 게임 화면의 육각 유리 주사위 통 그림 생성기: node Tools/Art/dice-tub.mjs <출력 폴더>
// 좌표는 640x360 화면 도트 기준이고, 통 그림은 모두 같은 틀(VIEW)이라 같은 자리에 겹치면 맞는다. 시트 칸 크기는 표준 출력으로 알린다.
import path from 'node:path';
import { C, mix, hash, writeRgba } from './pixel-canvas.mjs';

const OUT = process.argv[2];
const VIEW = { x: 133, y: 60, w: 368, h: 300, centerX: 317 };
const clamp = (v, a = 0, b = 1) => Math.max(a, Math.min(b, v));
const lerp = (a, b, t) => a + (b - a) * t;

class Layer {
  constructor(w, h) { this.w = w; this.h = h; this.data = Buffer.alloc(w * h * 4); }
  put(x, y, c, a = 1) {
    x = Math.round(x); y = Math.round(y);
    if (x < 0 || y < 0 || x >= this.w || y >= this.h) return;
    const [r, g, b] = Array.isArray(c) ? c : C(c);
    this.data.set([r, g, b, a * 255].map(v => Math.round(clamp(v, 0, 255))), (y * this.w + x) * 4);
  }
  each(paint) { for (let y = 0; y < this.h; y++) for (let x = 0; x < this.w; x++) { const p = paint(x, y); if (p) this.put(x, y, p[0], p[1] ?? 1); } return this; }
  save(name, note = '') { writeRgba(path.join(OUT, name), this.w, this.h, this.data); console.log(name, `${this.w}x${this.h}`, note); }
}
const tubLayer = paint => new Layer(VIEW.w, VIEW.h).each((x, y) => { const dx = x + VIEW.x + .5 - VIEW.centerX; return paint(Math.abs(dx), y + VIEW.y, dx < 0, dx); });
const BAYER = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];
const dither = (x, y) => (BAYER[(y & 3) * 4 + (x & 3)] + .5) / 16;

// 중심에서 옆으로 떨어진 거리와 높이. 위에서 살짝 내려다본 육각기둥이라 앞 모서리가 옆 모서리보다 아래에 있다.
const RIM = { side: [180, 85], front: [118, 103], back: [113, 69] };
const FLOOR = { side: [147, 343], front: [108, 350], back: [100, 335] };
const edgeAt = (top, bottom, y) => lerp(top[0], bottom[0], (y - top[1]) / (bottom[1] - top[1]));
const lineAt = (inner, outer, reach) => reach <= inner[0] ? inner[1] : lerp(inner[1], outer[1], (reach - inner[0]) / (outer[0] - inner[0]));
const sideEdge = y => edgeAt(RIM.side, FLOOR.side, y), frontEdge = y => edgeAt(RIM.front, FLOOR.front, y), backEdge = y => edgeAt(RIM.back, FLOOR.back, y);
const rimFront = r => Math.round(lineAt(RIM.front, RIM.side, r)), rimBack = r => Math.round(lineAt(RIM.back, RIM.side, r));
const floorFront = r => Math.round(lineAt(FLOOR.front, FLOOR.side, r)), floorBack = r => Math.round(lineAt(FLOOR.back, FLOOR.side, r));
const isInTub = (r, y) => r <= sideEdge(Math.max(y, RIM.side[1])) && y >= rimBack(r) && y <= floorFront(r);
const isOnFrontGlass = (r, y) => isInTub(r, y) && y >= rimFront(r);

const SMOKE = '#06060e', EDGE_DARK = '#080912', EDGE = '#1b2036', EDGE_SHINE = '#56628f', SHINE = '#aebcf0', SPARK = '#eef2ff';

tubLayer((r, y, isLeft, dx) => {
  if (!isInTub(r, y)) return null;
  const isFloor = y >= floorBack(r);
  if (y - rimBack(r) < 2) return [y === rimBack(r) ? EDGE_SHINE : EDGE_DARK, .85];
  const backDistance = Math.abs(r - backEdge(y));
  if (y > RIM.back[1] && y < floorBack(r) && backDistance < 1) return [EDGE_SHINE, .3];
  if (isFloor) return [y === floorBack(r) ? EDGE_SHINE : (y + (Math.abs(dx) >> 3)) % 5 === 0 ? '#1d2138' : '#10121f', y === floorBack(r) ? .4 : .72];
  const depth = clamp((y - 100) / 230), step = Math.floor(depth * 4 + dither(Math.floor(dx), y) * .9) / 4;
  return [r > backEdge(y) ? '#0a0b16' : SMOKE, lerp(.46, .62, step)];
}).save('tub_glass_back.png');

const streak = (dx, y, start, width) => { const across = dx + y * .55 - start; return across >= 0 && across < width; };
tubLayer((r, y, isLeft, dx) => {
  const base = y - floorFront(r);
  if (r <= FLOOR.side[0] + 2 && base > 0 && base <= 6) return [base === 1 ? EDGE_SHINE : base === 6 ? '#030308' : base < 4 ? EDGE : EDGE_DARK, .96];
  if (!isOnFrontGlass(r, y)) return null;
  const rim = y - rimFront(r), side = sideEdge(y) - r, front = r - frontEdge(y);
  if (rim < 5) return [rim === 0 ? (r > 60 && r < 104 && isLeft ? SPARK : SHINE) : rim === 1 ? EDGE_SHINE : rim < 4 ? EDGE : EDGE_DARK, .94];
  if (side < 5) return [side < 2 ? EDGE_DARK : side < 3 ? EDGE : isLeft ? (side < 4 ? SHINE : EDGE_SHINE) : EDGE_SHINE, side < 3 ? .95 : side < 4 ? .7 : .4];
  if (Math.abs(front) < 1.5) return [front < -.5 ? (isLeft ? SHINE : EDGE_SHINE) : EDGE_DARK, front < -.5 ? .5 : .5];
  if (front > 0) return isLeft && r > sideEdge(y) - 12 && r < sideEdge(y) - 8 && y < 290 ? [SHINE, .16] : ['#0b0d1c', isLeft ? .1 : .16];
  if (streak(dx, y, 6, 16) || streak(dx, y, 28, 5)) return y < 300 ? [SHINE, .07] : null;
  return null;
}).save('tub_glass_front.png');

tubLayer((r, y) => isOnFrontGlass(r, y) && y - rimFront(r) >= 5 && sideEdge(y) - r >= 3 ? ['#ffffff'] : null).save('tub_glass_mask.png');

// 충전 빛과 잔상에 쓰는 테두리 선. 색은 쓰는 쪽에서 입힌다.
tubLayer((r, y) => {
  const wall = y >= RIM.side[1] && y <= FLOOR.side[1] ? Math.abs(sideEdge(y) - 1 - r) : 99;
  const front = y >= RIM.front[1] && y <= FLOOR.front[1] ? Math.abs(frontEdge(y) - r) + 1.2 : 99;
  const rim = r <= RIM.side[0] ? Math.min(Math.abs(y - rimFront(r)), Math.abs(y - rimBack(r)) + 1.2) : 99;
  const floor = r <= FLOOR.side[0] ? Math.abs(y - floorFront(r) - 2) : 99;
  const distance = Math.min(wall, front, rim, floor);
  return distance < 1 ? ['#ffffff', 1] : distance < 2.4 ? ['#ffffff', .45] : distance < 5 ? ['#ffffff', .14] : null;
}).save('tub_edge_glow.png');

// 천장 조명이 입구로 들어오는 빛. 아래로 갈수록 넓어지고 옅어진다.
tubLayer((r, y, isLeft, dx) => {
  if (!isInTub(r, y) || y - rimBack(r) < 2 || y > floorBack(r)) return null;
  const depth = clamp((y - 70) / 272), shift = dx - lerp(-34, 26, depth), reach = Math.abs(shift) / lerp(34, 74, depth);
  const strength = (1 - depth * .75) * clamp(1.35 - reach * 1.35);
  const level = Math.floor(strength * 4 + dither(Math.floor(dx) + 512, y) * .8);
  return level > 0 ? ['#ffe2a6', level / 4] : null;
}).save('tub_light_shaft.png');

// 유리를 훑고 지나가는 빛 띠. 통 모양 마스크 안에서만 보인다.
const SHEEN = { w: 210, h: 300 };
new Layer(SHEEN.w, SHEEN.h).each((x, y) => {
  const across = x - (SHEEN.h - y) * .55 + .001;
  return across >= 4 && across < 22 ? ['#dfe8ff', across < 6 || across >= 20 ? .5 : 1] : across >= 28 && across < 34 ? ['#dfe8ff', .7] : null;
}).save('tub_sheen.png');

// 검은 육각 뚜껑. 옆면이 입구 테두리를 덮는다.
const LID = { side: [186, 67], front: [122, 80], back: [117, 56], skirt: 31 };
const BLACK = { deep: '#05050a', base: '#0e0f19', face: '#161826', lit: '#242840', shine: '#4a5178', spark: '#9aa6dc' }, GOLD = { shade: '#8a5a24', base: '#d09a3e', shine: '#ffdc88' };
tubLayer((r, y, isLeft, dx) => {
  if (r > LID.side[0]) return null;
  const topBack = Math.round(lineAt(LID.back, LID.side, r)), topFront = Math.round(lineAt(LID.front, LID.side, r)), below = y - topFront;
  if (y < topBack || below > LID.skirt) return null;
  if (below < 0) {
    if (y === topBack) return [BLACK.shine];
    const inset = Math.min(y - topBack, topFront - y, (LID.side[0] - r) * .3);
    return inset < 2.5 ? [BLACK.lit] : inset < 3.5 ? [BLACK.deep] : streak(dx, y * 3, 60, 34) || streak(dx, y * 3, 104, 8) ? [BLACK.lit] : [BLACK.face];
  }
  const isFrontFace = r <= LID.front[0], corner = Math.abs(r - LID.front[0]);
  if (r > LID.side[0] - 1.5 || below === LID.skirt) return [BLACK.deep];
  if (below === 0) return [r > 50 && r < 108 && isLeft ? BLACK.spark : BLACK.shine];
  if (below >= LID.skirt - 5) return [below === LID.skirt - 5 ? GOLD.shine : below < LID.skirt - 1 ? (isFrontFace ? GOLD.base : GOLD.shade) : '#5a3818'];
  if (corner < 1.5) return [isLeft ? BLACK.shine : BLACK.lit];
  if (!isFrontFace) return [isLeft ? (below < 4 ? BLACK.lit : BLACK.face) : BLACK.base];
  if (below < 3) return [BLACK.lit];
  return [streak(dx, y, 34, 12) || streak(dx, y, 50, 3) ? BLACK.lit : BLACK.face];
}).save('tub_lid.png');

// 골드 패널 밑의 덮개 한 짝. 왼쪽 끝이 경첩이고 오른쪽 짝은 뒤집어 쓴다.
const HATCH = { w: 60, h: 6 };
// 위의 골드 간판과 한 벌로 보이게 나무 틀과 바탕색을 간판에 맞춘다.
for (const [name, face, stripe] of [['hatch_door_cyan', '#0b4a50', '#14686c'], ['hatch_door_magenta', '#8c272b', '#a83a3a']]) {
  new Layer(HATCH.w, HATCH.h).each((x, y) => {
    if (x < 4) return y === 0 || y === 5 ? (x === 0 || x === 3 ? null : [GOLD.shade]) : [x === 1 && y < 3 ? GOLD.shine : GOLD.base];
    if (y === 0) return ['#d98a4e'];
    if (y === 5) return ['#7a3d1c'];
    if (y === 4 || x === HATCH.w - 1) return ['#b5622f'];
    return [(x + y) % 10 < 3 ? stripe : face];
  }).save(`${name}.png`, '왼쪽 끝 경첩');
}

// 열린 덮개 사이로 새는 빛.
new Layer(100, 48).each((x, y) => {
  const reach = Math.abs(x - 49.5) / lerp(22, 48, y / 47), level = Math.floor(clamp(1.2 - reach * 1.1) * (1 - y / 47) * 4 + dither(x, y) * .85);
  return level > 0 ? ['#ffffff', level / 4] : null;
}).save('hatch_glow.png');

// 흔들릴 때 옆에 뜨는 만화식 떨림 줄. 오른쪽용이고 왼쪽은 뒤집어 쓴다.
const MARK = { w: 34, h: 64, frames: 4 };
new Layer(MARK.w * MARK.frames, MARK.h).each((sheetX, y) => {
  const frame = Math.floor(sheetX / MARK.w), x = sheetX % MARK.w;
  for (const [order, half] of [[0, 14], [1, 21], [2, 28]]) {
    if (order > frame || (frame === 3 && order === 0)) continue;
    const down = Math.abs(y - 31.5); if (down > half) continue;
    const bend = 9 + order * 8 + frame - (down * down) / (half * half) * 6, across = x - bend;
    const isGap = frame === 3 && Math.floor(down / 5) % 2 === 1;
    if (!isGap && across >= 0 && across < (down > half * .7 ? 2 : 3)) return [across < 1 ? '#ffffff' : order === 2 ? '#ff2bd6' : '#ffe600'];
    if (!isGap && across >= -1 && across < 4) return ['#120a20', .9];
  }
  return null;
}).save('tub_shake_marks.png', `cell ${MARK.w}x${MARK.h}, ${MARK.frames}장`);

// 뚜껑이 닫힐 때 양옆으로 밀려나는 먼지. 오른쪽용이고 왼쪽은 뒤집어 쓴다.
const DUST = { w: 56, h: 34, frames: 6 };
const PUFFS = [[4, 0, 7], [13, -3, 8], [23, 1, 7], [31, -5, 6], [38, -1, 5]];
new Layer(DUST.w * DUST.frames, DUST.h).each((sheetX, y) => {
  const frame = Math.floor(sheetX / DUST.w), x = sheetX % DUST.w, time = frame / (DUST.frames - 1);
  let best = -99, height = 0;
  for (const [far, rise, size] of PUFFS) {
    const cx = 3 + far * (.35 + time * .8), cy = 24 + rise - time * 9 - far * .06, radius = size * (time < .35 ? .6 + time * 1.4 : 1.1 - (time - .35) * 1.25);
    const inside = radius - Math.hypot(x - cx, y - cy);
    if (inside > best) { best = inside; height = (cy - y) / Math.max(radius, 1); }
  }
  if (best <= 0) return null;
  return best < 1 ? ['#3a3458'] : [height > .25 ? '#fff6ea' : height > -.25 ? '#d8cfe4' : '#a096ba'];
}).save('tub_dust.png', `cell ${DUST.w}x${DUST.h}, ${DUST.frames}장`);

// 눌린 유리벽에서 튀는 별빛.
const HIT = { size: 33, frames: 4 };
new Layer(HIT.size * HIT.frames, HIT.size).each((sheetX, y) => {
  const frame = Math.floor(sheetX / HIT.size), dx = Math.abs(sheetX % HIT.size - 16), dy = Math.abs(y - 16);
  const long = [7, 14, 16, 16][frame], from = [0, 0, 6, 12][frame], near = Math.min(dx, dy), far = Math.max(dx, dy);
  if (far >= from && far <= long && near <= (long - far) * .28) return [near === 0 && frame < 3 ? '#ffffff' : frame < 2 ? '#ffe98a' : '#ffb84a'];
  const slant = Math.abs(dx - dy) < 1 && dx >= [2, 5, 8, 11][frame] && dx <= [4, 8, 10, 11][frame];
  return slant ? ['#ffe600'] : null;
}).save('tub_hit_star.png', `cell ${HIT.size}, ${HIT.frames}장`);
