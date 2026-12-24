// 도는 룰렛에 다트가 날아와 정가운데에 꽂히고, 맞은 자리에서 번진 빛이 숫자 칸과 붉은 테두리를 켠다.
import { blend, clamp01, easeIn, shade } from './show-canvas.mjs';

export const ROULETTE_FRAMES = 52;
export const ROULETTE_LOOP_START = 34;
const TURN = Math.PI * 2;
const WHEEL = { x: 66, y: 64, radius: 58, rimInner: 51, pocketOuter: 49, pocketInner: 29, hub: 9 };
const NUMBERS = ['0', '32', '15', '19', '4', '21', '2', '25', '17', '34', '6', '27'];
const POCKET = { green: ['#0c5c3c', '#39ff8a'], red: ['#7a1020', '#ff3b4e'], black: ['#191428', '#7a5cff'] };
const THROW_START = 12, HIT = 19, FULLY_LIT = 27;
const DART_LENGTH = 50, DART_ANGLE = .62;

const pocketOf = i => POCKET[i === 0 ? 'green' : i % 2 ? 'red' : 'black'];

function wheelTurnAt(frame) {
  const speed = .3, brakeFrames = 7, braking = clamp01((frame - HIT) / brakeFrames);
  return Math.min(frame, HIT) * speed + speed * brakeFrames * (braking - braking * braking / 2);
}

function drawWheel(canvas, frame) {
  const turn = wheelTurnAt(frame), wave = (frame - HIT) * 9, isPulsing = frame >= FULLY_LIT, pulse = isPulsing ? .5 + .5 * Math.cos((frame - FULLY_LIT) / 6 * TURN) : 0;
  const { x: cx, y: cy, radius } = WHEEL;
  const pocketLight = (i, r) => {
    if (frame < HIT) return 0;
    if (!isPulsing) return clamp01((wave - r) / 14);
    return (i + Math.floor((frame - FULLY_LIT) / 3)) % 2 ? .55 : 1;
  };
  canvas.disc(cx, cy, radius, (x, y) => {
    const dx = x - cx, dy = y - cy, r = Math.hypot(dx, dy), angle = ((Math.atan2(dx, -dy) - turn) % TURN + TURN) % TURN, sheen = 1 + (-dx - dy) / radius * .18;
    if (r > WHEEL.rimInner) {
      const lit = frame < HIT ? .25 : clamp01((wave - r + 10) / 10) * (.75 + pulse * .25), tube = 1 - Math.abs(r - (radius + WHEEL.rimInner) / 2) / 4;
      return { color: blend(shade('#5c0a14', sheen), blend('#ff1e32', '#ffd0c8', clamp01(tube) * .7), .25 + lit * .75), glow: lit * 1.25 };
    }
    if (r > WHEEL.pocketOuter) return { color: shade('#e0a83c', sheen), glow: .15 };
    if (r > WHEEL.pocketInner) {
      const at = angle / TURN * NUMBERS.length, i = Math.floor(at), light = pocketLight(i, r), [dim, bright] = pocketOf(i);
      const isDivider = Math.min(at - i, 1 - at + i) * TURN / NUMBERS.length * r < .7;
      return isDivider ? { color: shade('#e0a83c', sheen), glow: .1 + light * .3 } : { color: blend(shade(dim, sheen), bright, light * .8), glow: light * .55 };
    }
    if (r > WHEEL.pocketInner - 2) return { color: shade('#e0a83c', sheen), glow: .15 };
    if (r > WHEEL.hub + 2) {
      const spoke = Math.abs(((angle / TURN * 6) % 1) - .5) * r;
      return spoke < 1.1 ? shade('#e0a83c', sheen) : shade('#6a3420', sheen * (.75 + r / 60));
    }
    const ring = Math.floor(r / 3);
    return ring >= 3 ? shade('#e0a83c', sheen) : { color: ring % 2 ? '#fff4dc' : '#ff1e32', glow: frame >= HIT ? .8 : .35 };
  });
  NUMBERS.forEach((number, i) => {
    const at = (i + .5) / NUMBERS.length * TURN + turn, middle = (WHEEL.pocketInner + WHEEL.pocketOuter) / 2, light = pocketLight(i, middle);
    canvas.text(number, Math.round(cx + Math.sin(at) * middle - (number.length * 4 - 1) / 2), Math.round(cy - Math.cos(at) * middle - 2), blend('#c8bcd8', '#ffffff', light), .1 + light * .9);
  });
}

function drawDart(canvas, frame) {
  if (frame < THROW_START) return;
  const flight = easeIn((frame - THROW_START) / (HIT - THROW_START)), size = 2.4 - flight * 1.4, sinceHit = frame - HIT;
  const wobble = sinceHit >= 0 ? Math.sin(sinceHit * 2.1) * .2 * Math.exp(-sinceHit / 4) : 0, angle = DART_ANGLE + wobble;
  const tipX = 190 + (WHEEL.x - 190) * flight, tipY = 150 + (WHEEL.y - 150) * flight, along = [Math.cos(angle), Math.sin(angle)], across = [-along[1], along[0]];
  const at = (a, b) => [tipX + (along[0] * a + across[0] * b) * size, tipY + (along[1] * a + across[1] * b) * size];
  const strip = (from, to, half, c, glow) => canvas.polygon([at(from, -half), at(to, -half), at(to, half), at(from, half)], c, glow);
  canvas.polygon([at(33, 0), at(38, -9), at(DART_LENGTH, -10), at(47, 0)], '#00d8ff', .55);
  canvas.polygon([at(33, 0), at(38, 9), at(DART_LENGTH, 10), at(47, 0)], '#ff2bd6', .55);
  strip(0, 9, .75, '#e8ecff', .3);
  strip(8, 24, 2.3, (x, y) => (Math.floor(((x - tipX) * along[0] + (y - tipY) * along[1]) / size) % 4 < 1 ? '#7a5a1c' : '#ffd050'), .2);
  strip(9, 23, .7, '#fff6c8', .5);
  strip(24, 42, 1.1, '#f4f0ff', .25);
}

export function drawRoulette(canvas, frame) {
  drawWheel(canvas, frame);
  drawDart(canvas, frame);
  const age = frame - HIT;
  if (age >= 0 && age < 6) {
    canvas.sparkle(WHEEL.x, WHEEL.y, [22, 30, 24, 16, 9, 4][age]);
    for (let i = 0; i < 16; i++) {
      const direction = i / 16 * TURN + .2, reach = 10 + age * 8;
      for (let d = 0; d < 5 - age * .6; d++) canvas.put(WHEEL.x + Math.cos(direction) * (reach + d), WHEEL.y + Math.sin(direction) * (reach + d), i % 2 ? '#ffe600' : '#ffffff', 1);
    }
  }
}
