// 폭죽 동작 시트: node Tools/Art/fireworks.mjs <출력 폴더>
// 색은 게임에서 입힌다. R = 밝기(어두운 꼬리 → 색 → 하얗게 타는 끝), G = 둘째 색이 섞이는 정도, A = 투명도.
// 별 하나하나가 날아간 자취를 그대로 찍어서 줄기가 휘고 끊긴다. 화면에서는 4배로 보인다.
import path from 'node:path';
import { writeRgba } from './pixel-canvas.mjs';

const TAU = Math.PI * 2;
const random = seed => () => {
  seed = (seed + 0x6d2b79f5) | 0;
  let t = Math.imul(seed ^ (seed >>> 15), 1 | seed);
  t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
  return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
};
const hash = (a, b) => { const v = Math.sin(a * 127.1 + b * 311.7) * 43758.5453; return v - Math.floor(v); };
const clamp = v => Math.max(0, Math.min(1, v));
const LEVELS = 6;

function sheet(name, { size, frames, columns, seconds, stars, haze = 0, flash = 0, centerY = size / 2, decorate }) {
  const w = size * columns, h = size * Math.ceil(frames / columns), data = Buffer.alloc(w * h * 4), c = size / 2;
  for (let frame = 0; frame < frames; frame++) {
    const ox = frame % columns * size, oy = Math.floor(frame / columns) * size, t = (frame + .6) / frames * seconds;
    const put = (x, y, level, hue, alpha = 1) => {
      x = Math.floor(c + x); y = Math.floor(centerY + y);
      if (x < 0 || y < 0 || x >= size || y >= size || level <= 0) return;
      const i = ((oy + y) * w + ox + x) * 4, r = Math.ceil(clamp(level) * LEVELS) / LEVELS * 255;
      if (data[i + 3] === 255 && data[i] >= r) return;
      if (alpha < 1 && data[i + 3] >= alpha * 255) return;
      data[i] = r; data[i + 1] = clamp(hue) * 255; data[i + 3] = alpha * 255;
    };
    if (haze) {
      const fade = clamp(1.15 - t / seconds), reach = haze * (1 - Math.exp(-5 * t / seconds));
      for (let y = -c; y < c; y++) for (let x = -c; x < c; x++) {
        const r = Math.hypot(x, y), ray = Math.floor((Math.atan2(y, x) / TAU + .5) * 90);
        const edge = reach * (.45 + .55 * hash(ray, 3));
        if (r > edge) continue;
        const a = Math.round(fade * (1 - r / edge) * (.4 + .6 * hash(ray, 9)) * 6) / 6 * .4;
        if (a > 0) put(x, y, .5, 0, a);
      }
    }
    stars.forEach((star, id) => {
      const age = t - star.delay;
      if (age <= 0) return;
      const wane = clamp((star.life - age) / (star.life * .45));
      if (wane <= 0) return;
      const at = s => {
        const f = 1 - Math.exp(-star.drag * s);
        return [star.x * f, star.y * f + star.gravity * s * s];
      };
      const tail = Math.min(age, star.tail * (.35 + .65 * wane)), steps = Math.max(3, Math.ceil(star.reach * tail / star.life * 5));
      for (let k = steps; k >= 0; k--) {
        const u = k / steps, s = age - u * tail, [x, y] = at(s);
        // 식어 가는 꼬리는 군데군데 꺼진다.
        if (u > .12 && hash(id, Math.floor(s * star.grain)) < star.gaps * (1 - wane * .6)) continue;
        const level = (u < .1 ? 1 : .72 * (1 - u) + .16) * (.45 + .55 * wane);
        put(x, y, level, star.hue + star.hueShift * (1 - u));
        if (star.thick && u < star.thick * wane) { put(x + 1, y, level, star.hue); if (u < star.thick * .5) put(x, y + 1, level, star.hue); }
      }
      if (star.twinkle && wane < .8 && hash(id, frame) < star.twinkle) {
        const [x, y] = at(age), arm = hash(id, 7) < .3 ? 2 : 1;
        for (let k = -arm; k <= arm; k++) { put(x + k, y, k ? .7 : 1, star.hue); put(x, y + k, k ? .7 : 1, star.hue); }
      }
    });
    decorate?.(put, t / seconds, frame);
    if (flash && frame < 3) {
      const r = flash * [1, .75, .3][frame];
      for (let y = -r; y <= r; y++) for (let x = -r; x <= r; x++) {
        const spike = Math.min(Math.abs(x), Math.abs(y)) < 1.2 ? 1.9 : 1;
        if (Math.hypot(x, y) < r * .55 * spike) put(x, y, 1, 0);
      }
    }
  }
  writeRgba(path.join(process.argv[2], `${name}.png`), w, h, data);
  console.log(name, `${w}x${h}`, frames, 'frames');
}

// 구 모양으로 퍼지는 별. 앞뒤로 날아가는 것은 짧게 보여서 안쪽이 저절로 찬다.
function ball(count, seed, make) {
  const next = random(seed);
  return Array.from({ length: count }, (_, i) => {
    const turn = i * 2.39996 + next() * .5, lift = (i + .5) / count, spread = Math.sqrt(1 - (1 - lift) ** 2);
    const star = { drag: 3.2, gravity: 6, tail: .3, life: .9, delay: 0, hue: 0, hueShift: 0, thick: 0, gaps: .35, grain: 40, twinkle: 0, ...make(spread, next, i) };
    star.x = Math.cos(turn) * star.reach; star.y = Math.sin(turn) * star.reach;
    return star;
  });
}
// 납작한 바퀴 모양. 줄기 수가 또렷하게 보인다.
function wheel(count, seed, make) {
  const next = random(seed);
  return Array.from({ length: count }, (_, i) => {
    const turn = (i + next() * .35) / count * TAU;
    const star = { drag: 3.4, gravity: 6, tail: .35, life: .9, delay: 0, hue: 0, hueShift: 0, thick: 0, gaps: .3, grain: 40, twinkle: 0, ...make(i, next) };
    star.x = Math.cos(turn) * star.reach; star.y = Math.sin(turn) * star.reach;
    return star;
  });
}

// 작은 꽃불. 굵은 줄기 몇 개와 하얗게 타는 끝
sheet('firework_spark', {
  size: 56, frames: 12, columns: 4, seconds: .8, flash: 5,
  stars: [
    ...wheel(16, 11, (i, next) => ({ reach: 21 + next() * 6, tail: .34, life: .62 + next() * .18, thick: i % 2 ? .25 : 0 })),
    ...wheel(10, 12, (i, next) => ({ reach: 10 + next() * 4, tail: .2, life: .5 + next() * .15 })),
  ],
});
sheet('firework_dots', {
  size: 64, frames: 12, columns: 4, seconds: .85, flash: 5,
  stars: ball(54, 21, (spread, next) => ({ reach: 29 * spread, tail: .14 + next() * .1, life: .55 + next() * .3, thick: .5, gaps: .5 })),
});
// 국화. 가는 줄기가 빽빽하고 가운데 색이 다르다.
sheet('firework_chrysanthemum', {
  size: 144, frames: 18, columns: 6, seconds: 1.25, flash: 11, haze: 50,
  stars: [
    ...ball(170, 31, (spread, next) => ({ reach: 68 * (.72 + .28 * next()) * (.35 + .65 * spread), tail: .5, life: .8 + next() * .4, drag: 3.6, gravity: 7, thick: next() < .3 ? .2 : 0, gaps: .28 })),
    ...ball(60, 32, (spread, next) => ({ reach: 27 * spread, tail: .3, life: .7 + next() * .3, hue: 1, drag: 3.6, gravity: 5 })),
  ],
});
// 이중 고리. 바깥 고리와 안쪽 공의 색이 다르다.
sheet('firework_ring', {
  size: 144, frames: 18, columns: 6, seconds: 1.2, flash: 10, haze: 34,
  stars: [
    ...wheel(46, 41, (i, next) => ({ reach: 61 + next() * 7, tail: .26, life: .85 + next() * .3, thick: .55, gaps: .3 })),
    ...wheel(30, 42, (i, next) => ({ reach: 44 + next() * 4, tail: .16, life: .7 + next() * .2, hue: .5, gaps: .5 })),
    ...ball(70, 43, (spread, next) => ({ reach: 30 * spread, tail: .16, life: .8 + next() * .3, hue: 1, thick: .4 })),
  ],
});
// 별. 가운데 큰 십자 빛이 남고 점무늬 고리가 여러 겹 퍼진다.
sheet('firework_star', {
  size: 144, frames: 18, columns: 6, seconds: 1.2, flash: 12, haze: 40,
  stars: [
    ...wheel(24, 51, (i, next) => ({ reach: 50 + (i % 2) * 14 + next() * 4, tail: .3, life: .95 + next() * .2, thick: .45, gaps: .2 })),
    ...wheel(40, 52, (i, next) => ({ reach: 54 + next() * 14, tail: .05, life: .9 + next() * .3, twinkle: .3 })),
    ...wheel(30, 53, (i, next) => ({ reach: 33 + next() * 5, tail: .07, life: .8 + next() * .3, hue: 1 })),
  ],
  decorate(put, t, frame) {
    const glow = clamp(1.25 - t * 1.35), arm = (frame % 2 ? 25 : 21) * glow;
    if (glow < .15) return;
    for (let y = -30; y <= 30; y++) for (let x = -30; x <= 30; x++) {
      const ax = Math.abs(x), ay = Math.abs(y), long = Math.max(ax, ay), near = Math.min(ax, ay);
      const cross = long < arm && near < (1 - long / arm) * 4.5, slant = Math.abs(ax - ay) < 1.6 && long < arm * .55;
      if (cross || slant) put(x, y, near < 1.2 && long < arm * .8 ? 1 : .75, 0);
    }
  },
});
// 버드나무. 큰 줄기가 하얗게 타며 멀리 날아가다 휘어 떨어지고, 금가루가 남아 반짝인다.
sheet('firework_willow', {
  size: 256, centerY: 112, frames: 30, columns: 6, seconds: 2.3, flash: 17, haze: 92,
  stars: [
    ...wheel(26, 61, (i, next) => ({ reach: 84 + next() * 20, tail: .5, life: 1.7 + next() * .5, drag: 2.5, gravity: 10, thick: .55, gaps: .14, grain: 26 })),
    ...wheel(22, 62, (i, next) => ({ reach: 52 + next() * 14, tail: .4, life: 1.5 + next() * .4, drag: 2.7, gravity: 10, thick: .35, gaps: .2, grain: 26 })),
    ...ball(44, 63, (spread, next) => ({ reach: 34 * spread, tail: .28, life: 1.2 + next() * .5, drag: 2.7, gravity: 10, hue: .7 })),
    ...ball(90, 64, (spread, next) => ({ reach: 100 * spread * (.5 + .5 * next()), tail: .03, life: 1.9 + next() * .4, drag: 2.2, gravity: 9, hue: .3, twinkle: .28, gaps: .9 })),
  ],
});

// 솟는 불씨. 위가 머리고 꼬리는 토막토막 끊긴다.
sheet('firework_rocket', {
  size: 40, frames: 4, columns: 4, seconds: 1, stars: [],
  decorate(put, t, frame) {
    for (let k = 0; k < 30; k++) {
      if (k > 5 && hash(Math.floor(k / 3), frame) < .2 + k / 45) continue;
      const level = k < 4 ? 1 : .85 - k / 42, x = k > 12 && hash(k, frame + 5) < .3 ? 1 : 0;
      put(x, k - 18, level, 0);
      if (k < 9) put(x - 1, k - 18, level, 0);
    }
  },
});
