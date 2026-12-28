// 도감·설정·클리어 창과 아이템 칸의 그림: node Tools/Art/casino-popups.mjs <출력 폴더>
// 창은 실제 크기의 1/4, 오른쪽 패널에 놓이는 아이템 칸(slot_*)과 도감 책(codex_book)은 1/3로 그린다.
import { AMBER, BONE, BRONZE, createCabinet, GOLD, INK } from './casino-cabinet.mjs';
import { depthAt, draw, saverTo } from './pixel-sprite.mjs';

const save = saverTo(process.argv[2]);
const WINE = ['#8c272b', '#7a1226', '#65021e', '#470216', '#2a0410'];
const TEAL = ['#17797d', '#0f6166', '#0a4c51', '#083a3f', '#06282d'];
const PURPLE = ['#523470', '#3f2756', '#2f1c40', '#221430', '#170d22'];
const DARK = '#1c0b0b', KHAKI = '#c1bd8f', RED = '#8c272b', MAGENTA = '#6e0752';

// 1. 틀
const saveCabinet = (name, cabinet) => {
  save(`${name}_cabinet`, cabinet.frame);
  cabinet.lamps.forEach((lamp, phase) => save(`${name}_lamps_${phase}`, lamp));
};
saveCabinet('codex', createCabinet(280, 250, TEAL));
saveCabinet('settings', createCabinet(190, 175, PURPLE));
saveCabinet('clear', createCabinet(200, 165, WINE));

// 2. 공용 판. 가운데가 가로로 같은 무늬라 9-slice로 늘린다.
const bevel = (x, y, w, h, d) => x + y < (w + h) / 2 ? (d === 1 ? GOLD : AMBER) : (d === 1 ? AMBER : BRONZE);
const plate = (w, h, cut, faceAt) => draw(w, h, (x, y) => {
  const d = depthAt(x, y, w, h, cut);
  if (d < 0) return null;
  if (d === 0 || d === 3) return INK;
  return d < 3 ? bevel(x, y, w, h, d) : faceAt(x, y, d);
});
save('popup_sign', plate(24, 18, 3, (x, y, d) => d === 4 ? WINE[0] : y % 2 ? WINE[2] : WINE[1]));
save('popup_plate', draw(16, 16, (x, y) => {
  const d = depthAt(x, y, 16, 16, 2);
  return d < 0 ? null : d === 0 ? BRONZE : d === 1 ? INK : [y % 2 ? '#140707' : DARK, .92];
}));
save('popup_button', plate(24, 22, 3, (x, y, d) => y > 16 ? WINE[3] : d === 4 && y < 6 ? '#c43a50' : y % 2 ? '#8c272b' : '#9b2f34'));

// 빛 한 줄기. 비스듬한 띠가 그림 위를 지나간다.
save('popup_gleam', draw(20, 48, (x, y) => {
  const along = x - (47 - y) * .2;
  return along >= 1 && along < 6 ? ['#ffffff', .5] : along >= 8 && along < 10 ? ['#ffffff', .32] : null;
}));

// 포커칩: 둘레에 자국 여덟 개, 아래 두 줄은 두께
const chipAt = (x, y, size, rim, shade, hole) => {
  const at = yy => {
    const dx = x + .5 - size / 2, dy = yy + .5 - size / 2, r = Math.hypot(dx, dy) / (size / 2);
    if (r > 1) return null;
    if (r > 1 - 2.2 / size) return INK;
    if (r < .52) return hole;
    if (r < .52 + 2.2 / size) return GOLD;
    const turn = ((Math.atan2(dy, dx) / Math.PI * 3 + .5) % 1 + 1) % 1;
    return Math.min(turn, 1 - turn) < .2 ? BONE : dy > 2 ? shade : rim;
  };
  return at(y);
};
const CROSS = ['x...x', 'xx.xx', '.xxx.', 'xx.xx', 'x...x'];
save('popup_close', draw(17, 19, (x, y) => {
  const c = CROSS[y - 6]?.[x - 6];
  if (c === 'x') return BONE;
  return chipAt(x, y, 17, RED, WINE[2], WINE[3]) ?? (y > 8 && chipAt(x, y - 2, 17, 1, 1, 1) ? INK : null);
}));

// 3. 도감 카드 60x42
const CARD_W = 60, CARD_H = 42;
const rayAt = (x, y, cx, cy, count) => ((Math.atan2(y + .5 - cy, x + .5 - cx) / Math.PI / 2 + 1) * count) % 1 < .5;
const codexCard = (rim, felt) => draw(CARD_W, CARD_H, (x, y) => {
  const d = depthAt(x, y, CARD_W, CARD_H, 3);
  if (d < 0) return null;
  if (d === 0 || d === 3) return INK;
  if (d < 3) return x + y < (CARD_W + CARD_H) / 2 ? rim[d - 1] : rim[d];
  if (y === 19) return rim[1];
  if (y > 19) return y % 2 ? '#140707' : DARK;
  const near = Math.hypot(x + .5 - CARD_W / 2, (y + .5 - 11) * 1.3);
  const tone = near < 11 ? 0 : near < 20 ? 1 : 2;
  return felt[Math.min(tone + (rayAt(x, y, CARD_W / 2, 11, 14) ? 0 : 1) + (y % 2), 4)];
});
save('codex_card', codexCard([BRONZE, '#6b3d1c', '#4a2912'], TEAL));
save('codex_card_owned', codexCard([GOLD, AMBER, BRONZE], WINE));
save('codex_card_picked', codexCard(['#ff8ae0', '#c43aa0', MAGENTA], ['#a02a80', '#86186a', MAGENTA, '#4c0439', '#300224']));
const MARK = ['.xxxx.', 'xx..xx', '....xx', '...xx.', '..xx..', '......', '..xx..', '..xx..'];
save('codex_card_back', draw(CARD_W, CARD_H, (x, y) => {
  const d = depthAt(x, y, CARD_W, CARD_H, 3);
  if (d < 0) return null;
  if (d === 0 || d === 3) return INK;
  if (d < 3) return d === 1 ? BRONZE : '#6b3d1c';
  if (d === 5) return AMBER;
  if (d === 4) return WINE[3];
  const dx = Math.abs(x + .5 - CARD_W / 2), dy = Math.abs(y + .5 - CARD_H / 2);
  if (dx * .8 + dy < 12) {
    if (MARK[y - 17]?.[x - 27] === 'x') return GOLD;
    return dx * .8 + dy > 10.6 ? GOLD : dx * .8 + dy > 9.4 ? INK : WINE[4];
  }
  const a = (x + y) % 8, b = (x - y + 80) % 8;
  return a === 0 || b === 0 ? WINE[0] : a === 4 && b === 4 ? AMBER : y % 2 ? WINE[3] : WINE[2];
}));
save('codex_badge', draw(11, 11, (x, y) => {
  const r = Math.hypot(x - 5, y - 5);
  if (r > 5.5) return null;
  if (r > 4.5) return INK;
  const tick = [[3, 5], [4, 6], [5, 5], [6, 4], [7, 3], [3, 6], [4, 7], [5, 6], [6, 5], [7, 4]].some(([tx, ty]) => tx === x && ty === y);
  return tick ? INK : r > 3.4 ? BONE : x + y < 10 ? GOLD : AMBER;
}));
for (const lit of [false, true]) save(`codex_bulb_${lit ? 'on' : 'off'}`, draw(11, 11, (x, y) => {
  const r = Math.hypot(x - 5, y - 5);
  if (r < 3.3) return lit ? (r < 1.5 ? '#ffffff' : r < 2.5 ? '#ffe9a0' : GOLD) : r < 1.5 ? '#6b3d1c' : '#40210f';
  if (r < 4.2) return INK;
  return lit && r < 5.6 ? ['#ff8a2c', .4] : null;
}));

// 4. 설정: LED 막대, 칩 손잡이, 레버
const LEDS = 20;
save('settings_led', draw(LEDS * 5, 5, (x, y) => {
  if (x % 5 === 4) return null;
  const n = Math.floor(x / 5);
  const [light, body] = n < 11 ? ['#3fb0a8', '#17797d'] : n < 16 ? [GOLD, '#bc9549'] : ['#ff7a5c', '#c4323a'];
  return y === 0 ? light : y === 4 ? [body, .75] : body;
}));
save('settings_led_off', draw(LEDS * 5, 5, (x, y) => x % 5 === 4 ? null : y === 0 ? '#0b0508' : '#2a1626'));
save('settings_chip', draw(15, 15, (x, y) => {
  const spade = ['..x..', '.xxx.', 'xxxxx', 'x.x.x', '.xxx.'][y - 5]?.[x - 5];
  return spade === 'x' ? GOLD : chipAt(x, y, 15, RED, '#6d1a24', WINE[4]);
}));
for (const [name, lane] of [['off', ['#0b0508', '#1a0d1c', '#221430']], ['on', ['#6d1a24', '#a8323a', '#c4323a']]]) save(`settings_switch_${name}`, draw(34, 17, (x, y) => {
  const d = depthAt(x, y, 34, 17, 5);
  return d < 0 ? null : d === 0 || d === 2 ? INK : d === 1 ? (y < 8 ? AMBER : BRONZE) : y < 5 ? lane[0] : lane[1 + y % 2];
}));
save('settings_switch_knob', draw(17, 17, (x, y) => {
  const r = Math.hypot(x - 8, y - 8);
  if (r > 8.4) return null;
  if (r > 7.4) return INK;
  if (r > 5.6) return x + y < 16 ? GOLD : BRONZE;
  if (r > 4.8) return INK;
  return x + y < 13 ? BONE : x + y < 20 ? KHAKI : '#948f63';
}));

// 5. 아이템 칸 23x23과 도감 책 19x17
const SUITS = [
  ['...x...', '..xxx..', '.xxxxx.', 'xxxxxxx', 'xx.x.xx', '...x...', '..xxx..'],
  ['.xx.xx.', 'xxxxxxx', 'xxxxxxx', '.xxxxx.', '..xxx..', '...x...', '.......'],
  ['...x...', '..xxx..', '.xxxxx.', 'xxxxxxx', '.xxxxx.', '..xxx..', '...x...'],
  ['..xxx..', '..xxx..', 'xx.x.xx', 'xxxxxxx', 'xx.x.xx', '...x...', '..xxx..'],
];
SUITS.forEach((suit, n) => save(`slot_empty_${n}`, draw(23, 23, (x, y) => {
  const d = depthAt(x, y, 23, 23, 3);
  if (d < 0) return null;
  if (d === 0 || d === 3) return INK;
  if (d < 3) return x + y < 22 ? (d === 1 ? '#a38052' : '#7a5a35') : (d === 1 ? '#6b4a2a' : '#4a2f1a');
  if (suit[y - 8]?.[x - 8] === 'x') return '#521419';
  return y === 4 || x === 4 ? '#0d0406' : y % 2 ? '#260b10' : '#2e0d13';
})));
save('slot_filled', draw(23, 23, (x, y) => {
  const d = depthAt(x, y, 23, 23, 3);
  if (d < 0) return null;
  if (d === 0 || d === 3) return INK;
  if (d < 3) return bevel(x, y, 23, 23, d);
  const r = Math.hypot(x - 11, y - 11);
  return WINE[Math.min((r < 5 ? 0 : r < 8 ? 1 : 2) + y % 2, 4)];
}));
save('slot_halo', draw(33, 33, (x, y) => {
  const d = depthAt(x, y, 33, 33, 6);
  return d < 0 || d > 6 ? null : ['#ffb43c', [.1, .2, .32, .48, .7, .9, .9][d]];
}));
save('slot_plate', draw(12, 7, (x, y) => {
  const d = depthAt(x, y, 12, 7, 1);
  return d < 0 ? null : d === 0 ? AMBER : '#140707';
}));
const BOOK_W = 23, BOOK_H = 17;
const closedBook = (x, y) => {
  const left = 4, right = 18;
  if (x < left || x > right || y > 16) return null;
  if (x === left || x === right || y === 0 || y === 16) return INK;
  if (y > 13) return y === 14 ? INK : x < 7 ? WINE[2] : x % 2 ? BONE : KHAKI;
  if (x < 7) return x === 6 ? WINE[3] : WINE[1];
  if ((x > 15 && (y < 3 || y > 11)) || (x > 14 && x < 17 && (y === 1 || y === 13))) return GOLD;
  const diamond = Math.abs(x - 11.5) + Math.abs(y - 7) ;
  return diamond < 2 ? BONE : diamond < 4 ? GOLD : diamond < 5 ? WINE[3] : y % 2 ? RED : '#9b2f34';
};
const openBook = (x, y, lift) => {
  const side = Math.abs(x - 11), top = 3 - Math.round(Math.sin(side / 11 * Math.PI) * 2);
  if (y < top || y > top + 12 || side > 11) return null;
  if (side === 11 || y === top || y === top + 12) return INK;
  if (side === 10 || y === top + 11) return RED;
  if (side === 0) return '#948f63';
  if (lift && x > 11 && x < 17 && y < top + 9) return x === 16 ? '#948f63' : '#ffffff';
  const line = (y - top) % 3 === 0 && side > 2 && side < 9;
  return x < 11 && side > 3 && side < 8 && y > top + 2 && y < top + 8 ? (Math.abs(side - 5.5) + Math.abs(y - top - 5) < 2.6 ? GOLD : KHAKI) : line ? BRONZE : BONE;
};
save('codex_book', draw(BOOK_W * 3, BOOK_H, (x, y) => {
  const frame = Math.floor(x / BOOK_W), at = x % BOOK_W;
  return frame === 0 ? closedBook(at, y) : openBook(at, y, frame === 1);
}));
