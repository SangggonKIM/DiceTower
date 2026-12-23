// 로그인 연출 그림 생성기: node Tools/Art/login-cup.mjs <출력 폴더>
// 통(위에서 본 모습), 뚜껑, 주사위 시트, 연기, 별빛, 후광을 실제 크기(1/3)로 그린다. 시트 칸 크기는 표준 출력으로 알린다.
import path from 'node:path';
import { C, mix, hash, writeRgba } from './pixel-canvas.mjs';

const OUT = process.argv[2];
const clamp = (v, a = 0, b = 1) => Math.max(a, Math.min(b, v));
const INK = '#160e1a';

class Layer {
  constructor(w, h) { this.w = w; this.h = h; this.data = Buffer.alloc(w * h * 4); }
  put(x, y, c, a = 1) {
    x = Math.round(x); y = Math.round(y);
    if (x < 0 || y < 0 || x >= this.w || y >= this.h) return;
    const [r, g, b] = Array.isArray(c) ? c : C(c);
    this.data.set([r, g, b, a * 255].map(v => Math.round(clamp(v, 0, 255))), (y * this.w + x) * 4);
  }
  alpha(x, y) { return x < 0 || y < 0 || x >= this.w || y >= this.h ? 0 : this.data[(y * this.w + x) * 4 + 3]; }
  each(paint) { for (let y = 0; y < this.h; y++) for (let x = 0; x < this.w; x++) paint(x, y); }
  save(name, note = '') { writeRgba(path.join(OUT, name), this.w, this.h, this.data); console.log(name, `${this.w}x${this.h}`, note); }
}

// 색 단계를 끊어 그러데이션 대신 픽셀 띠로 보이게 한다. 경계는 2x2 격자로 흩는다.
const ramp = (colors, t, x, y) => {
  const s = clamp(t) * (colors.length - 1) + ([0, .5, .75, .25][(y & 1) * 2 + (x & 1)] - .375) * .5;
  return colors[clamp(Math.round(s), 0, colors.length - 1)];
};
const VELVET = ['#2c0818', '#3e0c20', '#541228', '#6a1830', '#80203a', '#983048'];
const RED = ['#4c0c20', '#6c1228', '#901a30', '#b4243a', '#d03a48', '#ec6058'];
const LEATHER = ['#0e0a14', '#1a1420', '#261e2e', '#382c40', '#54445a', '#7c6a7c'];
const GOLD = ['#7a4418', '#b0702a', '#dca040', '#ffd878'];

function dashed(angle, count) { return ((angle / Math.PI / 2 * count) % 1 + 1) % 1 < .6; }

const CUP = { w: 244, h: 254, cx: 120, cy: 114, rim: 110, body: 13, mouth: 101, floor: 85, drop: 9 };
function cup() {
  const { w, h, cx, cy, rim, body, mouth, floor, drop } = CUP, layer = new Layer(w, h);
  layer.each((x, y) => {
    const dx = x - cx, dy = y - cy, r = Math.hypot(dx, dy), angle = Math.atan2(dy, dx), light = -(dx * .6 + dy * .8) / Math.max(r, 1);
    if (Math.hypot(dx - 7, dy - body - 5) < rim + 1) layer.put(x, y, '#04100c', Math.hypot(dx - 7, dy - body - 5) < rim - 2 ? .55 : .3);
    if (r > rim + .4) {
      const sunk = [...Array(body).keys()].find(k => Math.hypot(dx, dy - k - 1) <= rim + .4);
      if (sunk === undefined) return;
      const side = dx / rim;
      if (sunk === body - 1) return layer.put(x, y, INK);
      if (sunk === 6 && dashed(angle, 110)) return layer.put(x, y, ramp(GOLD, .55 - side * .5, x, y));
      return layer.put(x, y, ramp(LEATHER, .42 - Math.abs(side + .45) * .5 - sunk * .015, x, y));
    }
    if (r > rim - .8) return layer.put(x, y, LEATHER[0]);
    if (r > mouth + 1.5) {
      const across = (r - mouth) / (rim - mouth), bulge = Math.sin(across * Math.PI);
      return layer.put(x, y, ramp(LEATHER, .12 + bulge * (.3 + light * .32) + (across > .5 ? light : -light) * .12, x, y));
    }
    if (r > mouth - .8) return layer.put(x, y, ramp(GOLD, .5 + light * .5, x, y));
    const floorRadius = Math.hypot(dx, dy - drop);
    if (floorRadius > floor) {
      let depth = 0;
      while (depth < 1 && Math.hypot(dx, dy - drop * depth) < mouth - (mouth - floor) * depth) depth += .02;
      const pleat = Math.abs(Math.sin(angle * 28));
      return layer.put(x, y, pleat < .2 ? VELVET[0] : ramp(VELVET, .24 + pleat * .3 - light * .24 - depth * .3, x, y));
    }
    if (floorRadius > floor - 1.3) return layer.put(x, y, VELVET[0]);
    if (Math.abs(floorRadius - floor + 5) < .75) return layer.put(x, y, dashed(angle, 72) ? ramp(GOLD, .35 + light * .2, x, y) : VELVET[1]);
    const nap = (hash(x >> 1, y) - .5) * .16 + Math.sin(x * .05 + y * .09 + Math.sin(y * .04) * 2) * .05;
    const wallShade = clamp((Math.hypot(dx - 9, dy - drop - 11) - floor + 14) / 16);
    layer.put(x, y, ramp(VELVET, .66 - floorRadius / floor * .2 + nap - wallShade * .4, x, y));
  });
  layer.save('login_cup.png');
}

const LID = { w: 240, h: 264, cx: 119, cy: 117, r: 115, skirt: 28 };
function lid() {
  const { w, h, cx, cy, r: radius, skirt } = LID, layer = new Layer(w, h);
  layer.each((x, y) => {
    const dx = x - cx, dy = y - cy, r = Math.hypot(dx, dy), angle = Math.atan2(dy, dx), light = -(dx * .6 + dy * .8) / Math.max(r, 1);
    if (r > radius + .4) {
      const sunk = [...Array(skirt).keys()].find(k => Math.hypot(dx, dy - k - 1) <= radius + .4);
      if (sunk === undefined) return;
      if (sunk === skirt - 1) return layer.put(x, y, INK);
      if (sunk >= skirt - 5) return layer.put(x, y, sunk === skirt - 5 ? RED[0] : ramp(GOLD, .75 - Math.abs(dx / radius + .4) * .7 - (sunk - skirt + 4) * .12, x, y));
      const rib = Math.abs(Math.sin(Math.asin(clamp(dx / radius, -1, 1)) * 34));
      return layer.put(x, y, rib < .28 ? RED[0] : ramp(RED, .28 + rib * .3 - Math.abs(dx / radius + .4) * .3 - sunk * .006, x, y));
    }
    if (r > radius - .8) return layer.put(x, y, RED[1]);
    if (r > radius - 11) {
      const bulge = Math.sin((radius - r) / 11 * Math.PI);
      return layer.put(x, y, ramp(RED, .3 + bulge * (.24 + light * .26), x, y));
    }
    if (r > radius - 13.2) return layer.put(x, y, ramp(GOLD, .5 + light * .5, x, y));
    if (r > radius - 15) return layer.put(x, y, RED[0]);
    if (r < 40) {
      if (r > 38) return layer.put(x, y, ramp(GOLD, .5 + light * .5, x, y));
      if (r > 36.6) return layer.put(x, y, RED[0]);
      const stitch = emblem(dx, dy);
      return layer.put(x, y, stitch ?? ramp(RED, .3 + light * r / 40 * .1 + (hash(x >> 1, y) - .5) * .14, x, y));
    }
    // 마름모로 누빈 솜: 솔기에서 멀수록 볼록하고, 솔기가 만나는 곳에 금단추.
    const a = (dx + dy) / 26, b = (dx - dy) / 26, fa = a - Math.round(a), fb = b - Math.round(b);
    if (Math.hypot(fa, fb) < .13) return layer.put(x, y, fa + fb < 0 ? GOLD[3] : GOLD[1]);
    const seam = Math.min(Math.abs(fa), Math.abs(fb));
    if (seam < .045) return layer.put(x, y, RED[1]);
    const slope = (a - Math.floor(a) - .5) * -.42;
    layer.put(x, y, ramp(RED, .4 + seam * .5 + slope + light * r / radius * .1, x, y));
  });
  layer.save('login_lid.png');
}

// 뚜껑 가운데 자수: 금실로 놓은 정육면체 주사위.
function emblem(dx, dy) {
  const near = (x0, y0, x1, y1) => { const ex = x1 - x0, ey = y1 - y0, t = clamp(((dx - x0) * ex + (dy - y0) * ey) / (ex * ex + ey * ey)); return Math.hypot(dx - x0 - t * ex, dy - y0 - t * ey) < 1.05; };
  const edges = [[0, -22, 20, -12], [20, -12, 20, 11], [20, 11, 0, 21], [0, 21, -20, 11], [-20, 11, -20, -12], [-20, -12, 0, -22], [-20, -12, 0, -2], [20, -12, 0, -2], [0, -2, 0, 21]];
  if (edges.some(edge => near(...edge))) return dy < -2 ? GOLD[3] : GOLD[2];
  const dot = (x, y, rx, ry) => ((dx - x) / rx) ** 2 + ((dy - y) / ry) ** 2 <= 1;
  if (dot(0, -12, 4.4, 2.4)) return GOLD[3];
  if ([[-14, -1], [-10, 5], [-6, 11], [14, -1], [6, 11]].some(([x, y]) => dot(x, y, 1.8, 2.5))) return GOLD[2];
  return null;
}

const PIPS = { 1: [[0, 0]], 2: [[-1, -1], [1, 1]], 3: [[-1, -1], [0, 0], [1, 1]], 4: [[-1, -1], [1, -1], [-1, 1], [1, 1]], 5: [[-1, -1], [1, -1], [0, 0], [-1, 1], [1, 1]], 6: [[-1, -1], [1, -1], [-1, 0], [1, 0], [-1, 1], [1, 1]] };
// 숫자는 어느 자리에서도 획 굵기가 같도록 꺾은선과의 거리로 그린다. 좌표 범위 -1~1.
const DIGITS = {
  0: [[-.5, -1], [.5, -1], [1, -.5], [1, .5], [.5, 1], [-.5, 1], [-1, .5], [-1, -.5], [-.5, -1]],
  1: [[-.6, -.5], [.05, -1], [.05, 1], [-.6, 1], [.7, 1]],
  2: [[-1, -.55], [-.5, -1], [.5, -1], [1, -.6], [1, -.25], [-1, 1], [1, 1]],
  3: [[-.9, -1], [1, -1], [.05, -.1], [.6, -.1], [1, .25], [1, .6], [.5, 1], [-.5, 1], [-1, .65]],
  4: [[.55, 1], [.55, -1], [-1, .4], [1.1, .4]],
  5: [[.95, -1], [-.9, -1], [-.9, -.1], [.5, -.1], [1, .25], [1, .6], [.5, 1], [-.5, 1], [-1, .7]],
  6: [[.8, -1], [-.35, -1], [-1, -.4], [-1, .55], [-.5, 1], [.5, 1], [1, .6], [1, .25], [.5, -.1], [-1, -.1]],
  7: [[-1, -1], [1, -1], [-.15, 1]],
  8: [[-.5, -.05], [-.9, -.4], [-.9, -.65], [-.5, -1], [.5, -1], [.9, -.65], [.9, -.4], [.5, -.05], [1, .3], [1, .65], [.5, 1], [-.5, 1], [-1, .65], [-1, .3], [-.5, -.05], [.5, -.05]],
  9: [[-.8, 1], [.35, 1], [1, .4], [1, -.55], [.5, -1], [-.5, -1], [-1, -.6], [-1, -.25], [-.5, .1], [1, .1]],
};
const onDigit = (digit, a, b, thickness = .135) => DIGITS[digit].slice(1).some(([x1, y1], i) => {
  const [x0, y0] = DIGITS[digit][i], [ax, ay, bx, by] = [x0 * .4, y0 * .62, x1 * .4, y1 * .62], ex = bx - ax, ey = by - ay;
  const t = clamp(((a - ax) * ex + (b - ay) * ey) / (ex * ex + ey * ey));
  return Math.hypot(a - ax - t * ex, b - ay - t * ey) < thickness;
});

// 거의 머리 위에서 본다: 윗면이 대부분이고 앞면은 얇게만 보여 바닥에 붙은 것처럼 읽힌다.
const TOP_VIEW = 1.16;
const DIE = { cell: 60, cols: 8, edge: 31, tumbles: 12, yaws: [-.36, .14, .52] };
const SKIN = ['#4c4068', '#6a5e8a', '#8c80a8', '#aca2c0', '#c8c0d4', '#e0dae6'];
const CYAN = { lit: '#58ecff', core: '#c8fcff', dim: '#2070b0', edge: '#1c2454' }, CRIMSON = { lit: '#ff3c50', core: '#ffb0a0', dim: '#a02038', edge: '#3c0c24' };
const dot3 = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];

// 면마다 법선 n과 면 위의 두 축 u, v. 마주 보는 눈의 합은 7.
const FACES = [[[0, 1, 0], [1, 0, 0], [0, 0, 1]], [[0, 0, 1], [1, 0, 0], [0, -1, 0]], [[1, 0, 0], [0, 0, -1], [0, -1, 0]], [[0, 0, -1], [-1, 0, 0], [0, -1, 0]], [[-1, 0, 0], [0, 0, 1], [0, -1, 0]], [[0, -1, 0], [1, 0, 0], [0, 0, -1]]];
const numbered = (top, front) => { const right = [1, 2, 3, 4, 5, 6].find(n => ![top, 7 - top, front, 7 - front].includes(n)); return [top, front, right, 7 - front, 7 - right, 7 - top]; };
const rotate = (yaw, pitch, roll) => v => {
  let [x, y, z] = v;
  [x, z] = [x * Math.cos(yaw) + z * Math.sin(yaw), z * Math.cos(yaw) - x * Math.sin(yaw)];
  [y, z] = [y * Math.cos(pitch) - z * Math.sin(pitch), z * Math.cos(pitch) + y * Math.sin(pitch)];
  [x, y] = [x * Math.cos(roll) - y * Math.sin(roll), y * Math.cos(roll) + x * Math.sin(roll)];
  return [x, y, z];
};
const LIGHT = [-.3, .42, .86];

// 몸체는 body에, 켜진 눈과 눈에서 번진 빛은 glow에 나눠 그린다. 게임에서 glow의 투명도만 움직여 깜빡인다.
function die(body, glow, index, edge, turn, numbers, digit = null) {
  const { cell, cols } = DIE, ox = index % cols * cell, oy = (index / cols | 0) * cell, half = edge / 2, center = cell / 2;
  const inside = new Set(), edges = new Set(), lights = [], key = (x, y) => y * 1000 + x;
  const faces = FACES.map((axes, i) => ({ axes: axes.map(turn), number: numbers[i], digit: i === 0 ? digit : null })).filter(face => face.axes[0][2] > .02);
  for (let y = 0; y < cell; y++) for (let x = 0; x < cell; x++) {
    const X = (x + .5 - center) / half, Y = -(y + .5 - center) / half;
    for (const { axes: [n, u, v], number, digit: shown } of faces) {
      const z = (1 - n[0] * X - n[1] * Y) / n[2], p = [X, Y, z], a = dot3(p, u), b = dot3(p, v);
      if (Math.abs(a) > 1 || Math.abs(b) > 1) continue;
      inside.add(key(x, y));
      const lit = clamp(dot3(n, LIGHT)), rimLit = Math.max(Math.abs(a), Math.abs(b)) > 1 - 2.2 / edge;
      body.put(ox + x, oy + y, ramp(SKIN, lit * .68 + (rimLit ? .16 : 0) - (X - Y) * .05, x, y));
      let light = null, core = false;
      if (shown) {
        if (onDigit(shown.value, a, b)) [light, core] = [shown.color, onDigit(shown.value, a, b, .05)];
        else if (onDigit(shown.value, a, b, .25)) { body.put(ox + x, oy + y, shown.color.edge); edges.add(key(x, y)); }
      } else if (n[2] > .2) {
        const color = number === 1 ? CRIMSON : CYAN, radius = number === 1 ? .3 : .19;
        for (const [i, j] of PIPS[number]) {
          const q = Math.hypot(a - i * .54, b - j * .54);
          if (q < radius) [light, core] = [color, q < radius * .4];
        }
      }
      if (light) { body.put(ox + x, oy + y, light.dim); lights.push({ x, y, color: C(light.lit), show: core ? light.core : light.lit }); }
      break;
    }
  }
  for (let y = 0; y < cell; y++) for (let x = 0; x < cell; x++) {
    if (!inside.has(key(x, y)) && [[1, 0], [-1, 0], [0, 1], [0, -1]].some(([i, j]) => inside.has(key(x + i, y + j)))) body.put(ox + x, oy + y, '#22142e');
    let sum = 0; const color = [0, 0, 0];
    for (const light of lights) {
      const far = Math.hypot(light.x - x, light.y - y);
      if (far > 9) continue;
      const w = (1 - far / 9) ** 2; sum += w;
      for (let k = 0; k < 3; k++) color[k] += light.color[k] * w;
    }
    const step = Math.floor(Math.min(1, sum / 11) * 6 + [0, .5, .75, .25][(y & 1) * 2 + (x & 1)]);
    if (step > 0 && !edges.has(key(x, y))) glow.put(ox + x, oy + y, color.map(v => v / sum), step * .1);
  }
  for (const { x, y, show } of lights) glow.put(ox + x, oy + y, show);
}

function dice() {
  const { cell, cols, edge, tumbles, yaws } = DIE, rows = 6, body = new Layer(cell * cols, cell * rows), glow = new Layer(cell * cols, cell * rows);
  const FRONT = { 1: [2, 3, 5], 2: [6, 3, 1], 3: [1, 5, 2], 4: [5, 6, 1], 5: [4, 1, 6], 6: [3, 5, 2] };
  let index = 0;
  yaws.forEach((yaw, turned) => { for (let top = 1; top <= 6; top++) die(body, glow, index++, edge, rotate(yaw, TOP_VIEW, 0), numbered(top, FRONT[top][turned])); });
  for (let i = 0; i < tumbles; i++) {
    const t = i / tumbles * Math.PI * 2;
    die(body, glow, index++, edge, rotate(t + .5, t * 2 + .6, t + .3), numbered(1, 2));
  }
  for (let value = 0; value < 10; value++) die(body, glow, index++, edge + 2, rotate(0, TOP_VIEW, 0), numbered(5, 4), { value, color: CYAN });
  die(body, glow, index++, edge + 2, rotate(0, TOP_VIEW, 0), numbered(5, 4), { value: 7, color: CRIMSON });
  const ox = index % cols * cell, oy = (index / cols | 0) * cell;
  for (let y = 0; y < cell; y++) for (let x = 0; x < cell; x++) {
    const d = (Math.abs(x + .5 - 30) / 20) ** 3 + (Math.abs(y + .5 - 30) / 18) ** 3;
    if (d < 1) body.put(ox + x, oy + y, '#14040c', d < .6 ? .62 : .35);
  }
  body.save('login_dice.png', `cell ${cell}, 0-17 눈 1~6이 세 방향 / 18-29 구르기 / 30-39 숫자 0~9 / 40 빨간 7 / 41 그림자`);
  glow.save('login_dice_glow.png', '위와 같은 칸의 빛');
}

function puff() {
  const size = 64, frames = 9, layer = new Layer(size * frames, size), SMOKE = ['#8a7c90', '#b8aab4', '#dcd0d0', '#fff6e8'];
  const blobs = [...Array(13).keys()].map(i => ({ angle: i * 2.4 + hash(i, 3), reach: i ? .45 + hash(i, 7) * .55 : 0, size: .7 + hash(i, 11) * .5, late: hash(i, 17) }));
  for (let f = 0; f < frames; f++) {
    const t = f / (frames - 1), spread = 1 - (1 - t) ** 3;
    const at = blobs.map(b => ({ x: size / 2 + Math.cos(b.angle) * b.reach * (6 + spread * 17), y: size / 2 + Math.sin(b.angle) * b.reach * (5 + spread * 14) - t * 7, r: b.size * (f === 0 ? 6 : 11.5) * (t < .35 ? 1 : 1 - ((t - .35) / .65) ** (1 + b.late)) }));
    for (let y = 0; y < size; y++) for (let x = 0; x < size; x++) {
      const hit = at.filter(b => b.r > .8 && Math.hypot(x + .5 - b.x, y + .5 - b.y) < b.r);
      if (!hit.length) continue;
      const lit = Math.max(...hit.map(b => { const nx = (x + .5 - b.x) / b.r, ny = (y + .5 - b.y) / b.r; return clamp(.62 - nx * .35 - ny * .55); }));
      layer.put(f * size + x, y, ramp(SMOKE, f === 0 ? 1 : lit * (1 - t * .25), x, y), t > .6 ? .85 : 1);
    }
  }
  layer.save('login_puff.png', `cell ${size}, ${frames}장`);
}

function star() {
  const size = 21, frames = 6, layer = new Layer(size * frames, size), reach = [1, 4, 8, 10, 6, 3];
  for (let f = 0; f < frames; f++) for (let y = 0; y < size; y++) for (let x = 0; x < size; x++) {
    const dx = Math.abs(x - 10), dy = Math.abs(y - 10), n = reach[f];
    if (dx + dy <= n / 4) layer.put(f * size + x, y, '#ffffff');
    else if ((dx === 0 || dy === 0) && dx + dy <= n) layer.put(f * size + x, y, dx + dy < n * .6 ? '#fff6d0' : '#ffc850');
    else if (dx + dy <= n / 2.6) layer.put(f * size + x, y, '#ffe890');
  }
  layer.save('login_star.png', `cell ${size}, ${frames}장`);
}

function halo() {
  const size = 96, layer = new Layer(size, size);
  layer.each((x, y) => {
    const d = Math.hypot(x + .5 - size / 2, y + .5 - size / 2) / (size / 2), step = Math.floor((1 - d) * 7 + [0, .5, .75, .25][(y & 1) * 2 + (x & 1)]);
    if (step > 0) layer.put(x, y, '#ffc040', step * .1);
  });
  layer.save('login_halo.png');
}

cup(); lid(); dice(); puff(); star(); halo();
