// 수량 버튼(카지노 칩, 스페이드): node Tools/Art/shop-buttons.mjs <출력 폴더>
// 실제 크기(1/2)로 그린다. 한 칸이 기준 해상도 2px이다. 윤곽선을 두르지 않고 같은 재료의 밝고 어두운 색으로만 나눈다.
import path from 'node:path';
import { C, writeRgba } from './pixel-canvas.mjs';

const OUT = process.argv[2];
const CHIP = 38, SPADE_W = 30, SPADE_H = 32, GLOW_STEPS = 5;
// 빛이 옆 패널 테두리를 넘지 않는 폭.
const CHIP_GLOW = 5, SPADE_GLOW = 4;
const PURPLE = { light: '#5a3f8c', base: '#3d2963', shade: '#2b1d41' };
const CREAM = { light: '#fffdf2', base: '#eaebe3', shade: '#c4bfd0' };
const NAVY = { light: '#4b4f86', base: '#19182a', mid: '#2a2a4a' };

function draw(w, h, colorAt) {
  const data = Buffer.alloc(w * h * 4);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
    const c = colorAt(x, y);
    if (c) data.set([...C(c[0]).map(Math.round), Math.round((c[1] ?? 1) * 255)], (y * w + x) * 4);
  }
  return { w, h, data };
}
const save = (name, s) => { writeRgba(path.join(OUT, `${name}.png`), s.w, s.h, s.data); console.log(name, `${s.w}x${s.h}`); };
const solid = (s, x, y) => x >= 0 && y >= 0 && x < s.w && y < s.h && s.data[(y * s.w + x) * 4 + 3] > 0;

// 칩은 돌아가므로 빛의 방향을 그리지 않는다. 바깥 띠, 크림색 블록 8개, 안쪽 고리, 글자를 얹는 크림색 가운데.
const chip = draw(CHIP, CHIP, (x, y) => {
  const dx = x + .5 - CHIP / 2, dy = y + .5 - CHIP / 2, r = Math.hypot(dx, dy);
  if (r > 18.9) return null;
  if (r <= 12.6) return [r > 11.6 ? CREAM.shade : CREAM.base];
  if (r <= 13.7) return [PURPLE.shade];
  const turn = Math.atan2(dy, dx) / (Math.PI / 4), across = Math.abs(turn - Math.round(turn)) * (Math.PI / 4) * r;
  if (across < 2.9) return [r > 17.8 ? CREAM.shade : r > 14.8 ? CREAM.light : CREAM.base];
  return [r > 17.8 ? PURPLE.shade : r > 15 && r <= 16.4 ? PURPLE.light : PURPLE.base];
});

// 줄마다 가운데에서 잰 반너비. 위가 뾰족하고, 아래는 받침이 벌어진다.
const HEART = [1, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 14, 15, 15, 15, 15, 15, 14, 13, 11];
const FOOT = [2, 2, 2, 3, 3, 4, 6, 6];
const spadeAt = (x, y) => {
  const cx = x + .5 - SPADE_W / 2, half = y < HEART.length ? HEART[y] : FOOT[y - HEART.length];
  if (Math.abs(cx) > half) return null;
  if (y >= 21 && y < HEART.length && Math.abs(cx) > 2 && Math.abs(cx) < y - 19) return null;
  return cx;
};
function spade(isUp) {
  return draw(SPADE_W, SPADE_H, (x, y) => {
    const row = isUp ? y : SPADE_H - 1 - y, cx = spadeAt(x, row);
    if (cx === null) return null;
    // 왼쪽 위 어깨를 따라 비스듬히 스치는 빛. 뒤집어도 왼쪽 위에서 온다.
    const slope = isUp ? x + y : x - y, along = isUp ? x - y : x + y;
    const edge = isUp ? slope - 17 : slope + 6, isGlint = isUp ? along > -10 && along < 1 : Math.abs(x - 6) < 2 && y > 9 && y < 17;
    if (!isUp) return [isGlint ? (x < 7 && y > 10 && y < 16 ? NAVY.light : NAVY.mid) : NAVY.base];
    return [isGlint && edge >= 3 && edge <= 6 ? (edge <= 5 && along > -8 && along < -1 ? NAVY.light : NAVY.mid) : NAVY.base];
  });
}

// 그림 둘레로 번지는 빛. 색은 Image가 입힌다.
function halo(s, glow) {
  const w = s.w + glow * 2, h = s.h + glow * 2;
  return draw(w, h, (x, y) => {
    let near = 1e9;
    for (let j = -glow; j <= glow; j++) for (let i = -glow; i <= glow; i++) if (solid(s, x - glow + i, y - glow + j)) near = Math.min(near, Math.hypot(i, j));
    const a = Math.ceil(Math.max(0, 1 - near / glow) ** 1.4 * GLOW_STEPS) / GLOW_STEPS;
    return a > 0 ? ['#ffffff', a] : null;
  });
}
const flash = s => draw(s.w, s.h, (x, y) => (solid(s, x, y) ? ['#ffffff'] : null));

const GLYPHS = {
  R: ['1110', '1001', '1001', '1110', '1100', '1010', '1001'], E: ['111', '100', '100', '110', '100', '100', '111'], S: ['0111', '1000', '1000', '0110', '0001', '0001', '1110'], T: ['111', '010', '010', '010', '010', '010', '010'],
  // +10과 MAX는 두 칸 굵기로 더 크게 쓴다.
  '+': ['000000', '000000', '001100', '001100', '111111', '111111', '001100', '001100', '000000'],
  1: ['0110', '1110', '1110', '0110', '0110', '0110', '0110', '1111', '1111'],
  0: ['011110', '111111', '110011', '110011', '110011', '110011', '110011', '111111', '011110'],
  M: ['1100011', '1110111', '1111111', '1111111', '1101011', '1100011', '1100011', '1100011', '1100011'],
  A: ['011110', '111111', '110011', '110011', '111111', '111111', '110011', '110011', '110011'],
  X: ['110011', '110011', '111111', '011110', '001100', '011110', '111111', '110011', '110011'],
};
function word(text) {
  const rows = Array.from({ length: GLYPHS[text[0]].length }, (_, y) => [...text].map(ch => GLYPHS[ch][y]).join('0'));
  return draw(rows[0].length, rows.length, (x, y) => (rows[y][x] === '1' ? [PURPLE.shade] : null));
}

const up = spade(true), down = spade(false);
save('shop_chip', chip); save('shop_chip_halo', halo(chip, CHIP_GLOW)); save('shop_chip_flash', flash(chip));
save('shop_spade_up', up); save('shop_spade_up_halo', halo(up, SPADE_GLOW)); save('shop_spade_up_flash', flash(up));
save('shop_spade_down', down); save('shop_spade_down_halo', halo(down, SPADE_GLOW)); save('shop_spade_down_flash', flash(down));
save('shop_word_reset', word('RESET')); save('shop_word_ten', word('+10')); save('shop_word_max', word('MAX'));
