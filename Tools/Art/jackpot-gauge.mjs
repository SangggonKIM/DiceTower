// 흔들기 게이지(간판 룰렛): node Tools/Art/jackpot-gauge.mjs <출력 폴더>
// 실제 크기(1/3)로 그린다. 판 그림은 모두 같은 크기이고 아래 가운데(CX, 바닥)가 회전 중심이다.
// 칸 그림은 반원 전체로 그려 두고, 등급 경계는 PixelArc.shader가 BalanceTable 값으로 자른다. 검은 윤곽선은 두르지 않는다.
import path from 'node:path';
import { C, mix, writeRgba } from './pixel-canvas.mjs';

const OUT = process.argv[2];
const W = 144, H = 72, CX = W / 2, RIM = 62, RIM_IN = 54, POCKET = 48, HUB = 22, BULBS = 19, BULB_R = 58, HALO = 9;
const GRADES = {
  weak: { dim: ['#101d4a', '#15265c', '#1b3278'], lit: ['#1d55d8', '#2f74ff', '#7fc0ff'] },
  good: { dim: ['#07301f', '#0b3d27', '#125a37'], lit: ['#119a3e', '#22cf52', '#9dffa0'] },
  perfect: { dim: ['#573c08', '#6d4d0c', '#8f6814'], lit: ['#f0a818', '#ffd02e', '#fff6a8'] },
  too_hard: { dim: ['#3a0918', '#4c0f20', '#6d1a2c'], lit: ['#b8142c', '#ee2c44', '#ff9a8c'] },
};
const NEON = '#35dcf6', NEON_LOW = '#17809c';

const sheet = (w, h, at) => {
  const data = Buffer.alloc(w * h * 4);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const c = at(x, y); if (c) data.set([...(Array.isArray(c[0]) ? c[0] : C(c[0])).map(Math.round), Math.round((c[1] ?? 1) * 255)], (y * w + x) * 4); }
  return { w, h, data };
};
const save = (name, s) => { writeRgba(path.join(OUT, `gauge_${name}.png`), s.w, s.h, s.data); console.log(name, `${s.w}x${s.h}`); };
// r: 중심에서의 거리, turn: 왼쪽 끝 0 → 오른쪽 끝 180
const dial = at => sheet(W, H, (x, y) => { const dx = x + .5 - CX, up = H - y - .5; return at(Math.hypot(dx, up), 180 - Math.atan2(up, dx) * 180 / Math.PI, x, y); });

for (const [id, tones] of Object.entries(GRADES)) for (const [state, [low, base, light]] of Object.entries(tones)) {
  save(`sector_${id}${state === 'lit' ? '_lit' : ''}`, dial((r, turn) => {
    if (r > RIM_IN || r < HUB) return null;
    const pocket = Math.floor(turn / 6), toSpoke = Math.abs(turn / 12 - Math.round(turn / 12)) * 12 * Math.PI / 180 * r;
    if (r > POCKET) return [r > RIM_IN - 1 ? low : pocket % 2 ? light : low];
    if (r > POCKET - 1) return [light];
    if (toSpoke < .5 && r < POCKET - 3) return [r < HUB + 11 ? light : mix(base, light, .45)];
    return [r < HUB + 8 ? low : base];
  }));
}

const rimTone = (r, turn, bright) => {
  if (r > RIM || r <= RIM_IN) return null;
  if (r > RIM - 1 || r <= RIM_IN + 1) return [bright ? '#fff6cf' : NEON];
  const [top, body, low] = bright ? ['#fff0a0', '#ffd84c', '#f0b030'] : ['#e8b048', '#c88830', '#94581e'];
  return [r > RIM - 2.4 ? top : r < RIM_IN + 2.4 ? low : body];
};
save('rim', dial((r, turn) => rimTone(r, turn, false)));
save('rim_bright', dial((r, turn) => rimTone(r, turn, true)));
save('halo', dial(r => { const far = r - RIM; if (far <= 0 || far > HALO) return null; return ['#ffffff', Math.ceil((1 - far / HALO) ** 1.6 * 5) / 5 * .8]; }));

const bulbs = Array.from({ length: BULBS }, (_, i) => { const a = Math.PI * (1 - (i + .5) / BULBS); return [Math.floor(CX + Math.cos(a) * BULB_R), Math.floor(H - Math.sin(a) * BULB_R)]; });
const bulbSheet = draw => sheet(W, H, (x, y) => { for (const [bx, by] of bulbs) { const dx = x - bx, dy = y - by; const c = draw(dx, dy); if (c) return c; } return null; });
save('bulbs_off', bulbSheet((dx, dy) => (Math.abs(dx) <= 1 && Math.abs(dy) <= 1 ? [dx + dy < 0 ? '#7a4a20' : '#5a3014'] : null)));
save('bulbs_on', bulbSheet((dx, dy) => {
  if (Math.abs(dx) <= 1 && Math.abs(dy) <= 1) return [dx + dy <= 0 ? '#ffffff' : '#fff2a8'];
  const far = Math.hypot(dx, dy); return far < 2.4 ? ['#ffe680', .75] : far < 3.3 ? ['#ffc24a', .4] : null;
}));
// 결과 연출: 테두리를 한 바퀴 도는 불빛과 튀는 별
save('bulbs_glare', bulbSheet((dx, dy) => { const far = Math.hypot(dx, dy); return far < 2.4 ? ['#ffffff'] : far < 3.7 ? ['#fff2a8', .85] : null; }));
save('star', sheet(9, 9, (x, y) => { const dx = Math.abs(x - 4), dy = Math.abs(y - 4); if (dx + dy <= 1) return ['#ffffff']; if ((dx === 0 && dy <= 4) || (dy === 0 && dx <= 4)) return ['#ffe680']; return dx + dy <= 2 ? ['#ffc83c'] : null; }));
save('core', dial((r, turn) => (r > HUB ? null : r > HUB - 1 ? [NEON] : r > HUB - 2 ? ['#0a1838'] : r > HUB - 3 ? [NEON_LOW] : [r > 12 ? '#10143a' : '#0b0d28'])));

save('hub', sheet(15, 15, (x, y) => { const dx = x - 7, dy = y - 7, r = Math.hypot(dx, dy); if (r > 7.2) return null; if (r > 6) return ['#94581e']; const shine = Math.hypot(dx + 2, dy + 2); return [shine < 1.6 ? '#fffbe0' : shine < 4 ? '#ffd84c' : dx + dy > 5 ? '#b87428' : '#e0a038']; }));
// 바늘: 아래 가운데가 회전 중심이다.
save('needle', sheet(9, 50, (x, y) => { const along = 49 - y, half = along < 4 ? 3.2 : 3.2 * (1 - (along - 4) / 47) + .4, dx = x - 4; if (Math.abs(dx) > half) return null; return [dx < 0 ? '#ffffff' : dx < 1 ? '#fff2d8' : '#d8b8a0']; }));

const PLATE_W = 82, PLATE_H = 17;
for (const [name, tones] of [['plate', ['#e8b048', '#94581e', '#0c1030', '#141a44', NEON]], ['plate_bright', ['#fff6cf', '#ffc83c', '#8a1026', '#b8182e', '#ff8a7a']]]) {
  save(name, sheet(PLATE_W, PLATE_H, (x, y) => {
    const ex = Math.min(x, PLATE_W - 1 - x), ey = Math.min(y, PLATE_H - 1 - y), cut = ex + ey;
    if (cut < 2) return null;
    if (ex < 2 || ey < 2 || cut < 5) return [y < PLATE_H / 2 && (ey < 1 || ex < 1 || cut < 4) ? tones[0] : ey < 1 || ex < 1 ? tones[1] : mix(tones[0], tones[1], .5)];
    if (ex < 3 || ey < 3 || cut < 7) return [tones[4], .9];
    return [y % 4 === 1 ? tones[3] : tones[2]];
  }));
}

const GLYPHS = {
  A: '01110 10001 10001 11111 10001 10001 10001', B: '11110 10001 10001 11110 10001 10001 11110', C: '01111 10000 10000 10000 10000 10000 01111', D: '11110 10001 10001 10001 10001 10001 11110',
  E: '11111 10000 10000 11110 10000 10000 11111', F: '11111 10000 10000 11110 10000 10000 10000', G: '01111 10000 10000 10011 10001 10001 01111', H: '10001 10001 10001 11111 10001 10001 10001',
  I: '01110 00100 00100 00100 00100 00100 01110', J: '00111 00010 00010 00010 00010 10010 01100', K: '10001 10010 10100 11000 10100 10010 10001', L: '10000 10000 10000 10000 10000 10000 11111',
  M: '10001 11011 10101 10101 10001 10001 10001', N: '10001 11001 10101 10101 10011 10001 10001', O: '01110 10001 10001 10001 10001 10001 01110', P: '11110 10001 10001 11110 10000 10000 10000',
  Q: '01110 10001 10001 10001 10101 10010 01101', R: '11110 10001 10001 11110 10100 10010 10001', S: '01111 10000 10000 01110 00001 00001 11110', T: '11111 00100 00100 00100 00100 00100 00100',
  U: '10001 10001 10001 10001 10001 10001 01110', V: '10001 10001 10001 10001 10001 01010 00100', W: '10001 10001 10001 10101 10101 11011 10001', X: '10001 10001 01010 00100 01010 10001 10001',
  Y: '10001 10001 01010 00100 00100 00100 00100', Z: '11111 00001 00010 00100 01000 10000 11111', 0: '01110 10001 10011 10101 11001 10001 01110', 1: '00100 01100 00100 00100 00100 00100 01110',
  2: '01110 10001 00001 00110 01000 10000 11111', 3: '11110 00001 00001 01110 00001 00001 11110', 4: '00010 00110 01010 10010 11111 00010 00010', 5: '11111 10000 11110 00001 00001 10001 01110',
  6: '01110 10000 10000 11110 10001 10001 01110', 7: '11111 00001 00010 00100 00100 00100 00100', 8: '01110 10001 10001 01110 10001 10001 01110', 9: '01110 10001 10001 01111 00001 00001 01110',
  '.': '00000 00000 00000 00000 00000 01100 01100', '!': '00100 00100 00100 00100 00100 00000 00100', x: '00000 00000 10001 01010 00100 01010 10001',
};
// 시트 순서는 PixelLabelView가 쓰는 글자 순서와 같다: 0-9 A-Z . ! x
const ORDER = [...'0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ.!x'];
save('glyphs', sheet(ORDER.length * 7, 9, (x, y) => { const rows = GLYPHS[ORDER[Math.floor(x / 7)]].split(' '), gx = x % 7 - 1, gy = y - 1; return rows[gy]?.[gx] === '1' ? ['#ffffff'] : null; }));
