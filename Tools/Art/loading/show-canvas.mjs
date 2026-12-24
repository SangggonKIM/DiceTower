// 로딩 연출용 작은 캔버스. 픽셀마다 색과 발광 세기를 따로 두고, 저장할 때 발광을 번지게 해 투명한 빛 무리로 굽는다.
import path from 'node:path';
import { C, F3, writeRgba } from '../pixel-canvas.mjs';

export const W = 160, H = 128;
const COLUMNS = 8;
const HALOS = [{ radius: 2, strength: .55 }, { radius: 8, strength: .75 }];
const HALO_LEVELS = 14;
const BAYER = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];
const clampByte = v => Math.max(0, Math.min(255, Math.round(v)));

export const rgb = c => Array.isArray(c) ? c : C(c);
export const shade = (c, f) => rgb(c).map(v => Math.min(255, v * f));
export const blend = (a, b, t) => rgb(a).map((v, i) => v + (rgb(b)[i] - v) * t);
export const clamp01 = v => Math.max(0, Math.min(1, v));
export const easeOut = v => 1 - (1 - clamp01(v)) ** 3;
export const easeIn = v => clamp01(v) ** 2;

export class ShowCanvas {
  constructor() {
    this.color = new Float32Array(W * H * 3);
    this.glow = new Float32Array(W * H * 3);
    this.isOn = new Uint8Array(W * H);
  }

  put(x, y, c, glow = 0) {
    x = Math.round(x); y = Math.round(y);
    if (x < 0 || y < 0 || x >= W || y >= H) return;
    const a = rgb(c), i = y * W + x;
    for (let k = 0; k < 3; k++) { this.color[i * 3 + k] = a[k]; this.glow[i * 3 + k] = a[k] * glow; }
    this.isOn[i] = 1;
  }

  // 그림은 그대로 두고 빛만 더한다.
  shine(x, y, c, amount) {
    x = Math.round(x); y = Math.round(y);
    if (x < 0 || y < 0 || x >= W || y >= H) return;
    const a = rgb(c), i = (y * W + x) * 3;
    for (let k = 0; k < 3; k++) { if (this.isOn[i / 3]) this.color[i + k] += a[k] * amount; this.glow[i + k] += a[k] * amount; }
  }

  fill(x0, y0, x1, y1, colorAt, glow = 0) {
    for (let y = Math.floor(y0); y <= y1; y++) for (let x = Math.floor(x0); x <= x1; x++) {
      const c = typeof colorAt === 'function' ? colorAt(x, y) : colorAt;
      if (c) this.put(x, y, c.color ?? c, c.glow ?? glow);
    }
  }

  disc(cx, cy, r, colorAt, glow = 0) {
    this.fill(cx - r, cy - r, cx + r, cy + r, (x, y) => (x - cx) ** 2 + (y - cy) ** 2 > (r + .25) ** 2 ? null : typeof colorAt === 'function' ? colorAt(x, y) : colorAt, glow);
  }

  polygon(points, colorAt, glow = 0) {
    const xs = points.map(p => p[0]), ys = points.map(p => p[1]);
    this.fill(Math.min(...xs), Math.min(...ys), Math.max(...xs) + 1, Math.max(...ys) + 1, (x, y) => {
      let inside = false;
      points.forEach((a, i) => { const b = points[(i + 1) % points.length]; if ((a[1] <= y) !== (b[1] <= y) && x < a[0] + (y - a[1]) * (b[0] - a[0]) / (b[1] - a[1])) inside = !inside; });
      return inside ? (typeof colorAt === 'function' ? colorAt(x, y) : colorAt) : null;
    }, glow);
  }

  text(word, x, y, c, glow = 0, scale = 1) {
    [...word].forEach((letter, n) => [...F3[letter]].forEach((bit, i) => {
      if (bit === '1') this.fill(x + (n * 4 + i % 3) * scale, y + Math.floor(i / 3) * scale, x + (n * 4 + i % 3 + 1) * scale - 1, y + (Math.floor(i / 3) + 1) * scale - 1, typeof c === 'function' ? c(n) : c, typeof glow === 'function' ? glow(n) : glow);
    }));
  }

  // 네 갈래 반짝임. size 0이면 그리지 않는다.
  sparkle(x, y, size, c = '#ffffff') {
    for (let d = -size; d <= size; d++) {
      const fade = 1 - Math.abs(d) / (size + 1);
      this.put(x + d, y, blend('#000000', c, .4 + fade * .6), fade);
      this.put(x, y + d, blend('#000000', c, .4 + fade * .6), fade);
    }
  }

  bake() {
    const halo = new Float32Array(W * H * 3), out = Buffer.alloc(W * H * 4);
    for (const { radius, strength } of HALOS) blur(this.glow, radius).forEach((v, i) => { halo[i] += v * strength; });
    for (let i = 0; i < W * H; i++) {
      const light = [halo[i * 3], halo[i * 3 + 1], halo[i * 3 + 2]];
      if (this.isOn[i]) { out.set([0, 1, 2].map(k => clampByte(this.color[i * 3 + k] + light[k] * .45)), i * 4); out[i * 4 + 3] = 255; continue; }
      const x = i % W, y = Math.floor(i / W), peak = Math.max(...light);
      // 빛 무리가 칸 끝에서 네모나게 잘려 보이지 않게 가장자리로 갈수록 줄인다.
      const edge = clamp01(Math.min(x, y, W - 1 - x, H - 1 - y) / 10);
      const level = Math.floor(clamp01(peak / 255) * edge * HALO_LEVELS + (BAYER[(y & 3) * 4 + (x & 3)] + .5) / 16) / HALO_LEVELS;
      if (level > 0) { out.set(light.map(v => clampByte(v / peak * 255)), i * 4); out[i * 4 + 3] = clampByte(level * 255); }
    }
    return out;
  }
}

function blur(source, radius) {
  const weights = Array.from({ length: radius * 2 + 1 }, (_, i) => Math.exp(-((i - radius) ** 2) / (radius * radius * .5))), total = weights.reduce((a, b) => a + b);
  const pass = (from, step, position, size) => {
    const to = new Float32Array(from.length);
    for (let i = 0; i < W * H; i++) for (let j = 0; j < weights.length; j++) {
      const at = position(i) + j - radius;
      if (at < 0 || at >= size) continue;
      const o = (i + (j - radius) * step) * 3;
      for (let k = 0; k < 3; k++) to[i * 3 + k] += from[o + k] * weights[j] / total;
    }
    return to;
  };
  return pass(pass(source, 1, i => i % W, W), W, i => Math.floor(i / W), H);
}

export function saveShow(folder, name, frameCount, drawFrame) {
  const rows = Math.ceil(frameCount / COLUMNS), sheetW = W * COLUMNS, sheet = Buffer.alloc(sheetW * H * rows * 4);
  for (let frame = 0; frame < frameCount; frame++) {
    const canvas = new ShowCanvas();
    drawFrame(canvas, frame);
    const baked = canvas.bake(), x = frame % COLUMNS * W, y = Math.floor(frame / COLUMNS) * H;
    for (let row = 0; row < H; row++) baked.copy(sheet, ((y + row) * sheetW + x) * 4, row * W * 4, (row + 1) * W * 4);
  }
  writeRgba(path.join(folder, `${name}.png`), sheetW, H * rows, sheet);
  console.log(`${name}.png`, `${sheetW}x${H * rows}`, `cell ${W}x${H}, ${frameCount}장`);
}
