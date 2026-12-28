// 아이템 뽑기 연출의 그림: node Tools/Art/loot-show.mjs <출력 폴더>
// 실제 크기(1/4)로 그린다. 빛줄기는 LootBeam 셰이더가 그리고, 코인은 마일스톤 코인을 같이 쓴다.
import { draw, saverTo, depthAt } from './pixel-sprite.mjs';

const save = saverTo(process.argv[2]);
const INK = '#1c0a12', BONE = '#fff4d8', GOLD = '#ffd860', AMBER = '#d9982c', BRONZE = '#8a5322';
const WOOD = ['#c46a35', '#a34f26', '#7c3719'];
const WINE = ['#a3283f', '#7d1a30', '#5a1022', '#3c0a18', '#2a0612'];
const metal = (step, last) => step === 0 ? GOLD : step < last ? AMBER : BRONZE;

// 1. 전구를 두른 슬롯머신 틀
const CW = 245, CH = 180, RIM = 13, BULB_GAP = 12;
const bulbs = [];
const across = Math.round((CW - RIM) / BULB_GAP), down = Math.round((CH - RIM) / BULB_GAP);
const spot = (n, count, size) => Math.round(6 + n * (size - RIM) / count);
for (let n = 0; n < across; n++) bulbs.push([spot(n, across, CW), 6]);
for (let n = 0; n < down; n++) bulbs.push([CW - 7, spot(n, down, CH)]);
for (let n = across; n > 0; n--) bulbs.push([spot(n, across, CW), CH - 7]);
for (let n = down; n > 0; n--) bulbs.push([6, spot(n, down, CH)]);
const bulbAt = (x, y) => bulbs.findIndex(([bx, by]) => Math.abs(x - bx) <= 2 && Math.abs(y - by) <= 2);

save('loot_cabinet', draw(CW, CH, (x, y) => {
  const d = depthAt(x, y, CW, CH, 4);
  if (d < 0) return null;
  if (d === 0) return INK;
  if (d < 3) return x + y < (CW + CH) / 2 ? metal(d - 1, 2) : d === 1 ? AMBER : BRONZE;
  if (d < 10) {
    const n = bulbAt(x, y);
    if (n >= 0) { const dx = Math.abs(x - bulbs[n][0]), dy = Math.abs(y - bulbs[n][1]); if (dx + dy < 4) return dx + dy > 2 ? INK : dx + dy === 0 ? AMBER : BRONZE; }
    return d === 3 ? WOOD[0] : d === 9 ? WOOD[2] : (x * 3 + y * 7 + (x >> 3) * 5) % 23 < 2 ? WOOD[2] : WOOD[1];
  }
  if (d === 10) return INK;
  if (d === 11) return AMBER;
  if (d === 12) return INK;
  const wide = Math.hypot((x - CW / 2) / CW, (y - CH * .55) / CH);
  const shade = wide < .24 ? 2 : wide < .42 ? 3 : 4;
  const edge = Math.abs(wide - .24) < .02 || Math.abs(wide - .42) < .02;
  const tone = WINE[edge && (x + y) % 2 ? Math.min(shade + 1, 4) : shade];
  const suit = (x + 6) % 24 < 5 && (y + ((x + 6) % 48 < 24 ? 0 : 12)) % 24 < 5 && Math.abs((x + 6) % 24 - 2) + Math.abs((y + ((x + 6) % 48 < 24 ? 0 : 12)) % 24 - 2) < 3;
  if (suit) return WINE[Math.max(shade - 1, 2)];
  return y % 3 === 2 ? WINE[Math.min(shade + 1, 4)] : tone;
}));

// 전구 불빛 세 장. 차례로 넘기면 불빛이 테두리를 돈다.
const GLOW = 5;
for (let phase = 0; phase < 3; phase++) save(`loot_lamps_${phase}`, draw(CW + GLOW * 2, CH + GLOW * 2, (px, py) => {
  const x = px - GLOW, y = py - GLOW;
  let near = 99;
  bulbs.forEach(([bx, by], n) => { if (n % 3 === phase) near = Math.min(near, Math.hypot(x - bx, y - by)); });
  if (near < 1.1) return '#ffffff';
  if (near < 2.5) return '#ffe9a0';
  if (near < 3.7) return ['#ffb43c', .5];
  return near < 6 ? ['#ff8a2c', .22] : null;
}));

// 2. 카지노 보물 상자: 닫힘, 빛이 새는 중, 뚜껑이 튀는 순간, 열림 두 장
const BW = 88, BH = 76, FRONT_TOP = 42, FRONT_BOTTOM = 72, LEFT = 10, RIGHT = 77, MID = 43.5;
const inBand = x => x < LEFT + 6 || x > RIGHT - 6;
const frontAt = (x, y) => {
  if (x < LEFT || x > RIGHT || y < FRONT_TOP || y > FRONT_BOTTOM) return null;
  if (x === LEFT || x === RIGHT || y === FRONT_BOTTOM) return INK;
  const lx = Math.abs(x - MID), ly = Math.abs(y - 53);
  if (lx + ly < 11) {
    if (lx + ly > 9) return INK;
    if (lx + ly > 6) return x + y < MID + 52 ? GOLD : AMBER;
    if (lx < 1 && ly < 4 || lx < 2 && ly < 2) return INK;
    return lx + ly > 5 ? INK : '#e23a4a';
  }
  if (y < FRONT_TOP + 5) return y === FRONT_TOP ? BONE : y < FRONT_TOP + 2 ? GOLD : y < FRONT_TOP + 4 ? (x % 6 < 2 ? BONE : AMBER) : BRONZE;
  if (y > FRONT_BOTTOM - 5) return y === FRONT_BOTTOM - 4 ? GOLD : y === FRONT_BOTTOM - 1 ? BRONZE : AMBER;
  if (inBand(x)) { const step = x < MID ? x - LEFT - 1 : RIGHT - 1 - x; return (y - FRONT_TOP) % 9 === 0 && step === 2 ? BONE : step === 5 ? INK : step === 0 ? (x < MID ? GOLD : BRONZE) : AMBER; }
  return (y - FRONT_TOP) % 8 === 7 ? WINE[3] : (y - FRONT_TOP) % 8 === 0 ? WINE[0] : WINE[1];
};
const closedLidAt = (x, y, bottom) => {
  const up = bottom - y, half = up > 21 ? 24 : up > 18 ? 28 : up > 14 ? 31 : up > 8 ? 33.5 : 34.5;
  const dx = Math.abs(x - MID);
  if (up < 0 || up > 23 || dx > half) return null;
  if (up === 23 || dx > half - 1) return INK;
  if (up < 5) return up === 4 ? GOLD : up === 0 ? BRONZE : up > 1 && x % 6 < 2 ? BONE : AMBER;
  if (dx > half - 6) return up > 18 ? GOLD : x < MID ? AMBER : BRONZE;
  if (dx > half - 7) return INK;
  if (dx < 5) return up > 18 ? BONE : dx < 3 ? GOLD : AMBER;
  if (dx < 6) return INK;
  return up > 19 ? '#d8505f' : up > 14 ? WINE[0] : up > 9 ? WINE[1] : WINE[2];
};
const openLidAt = (x, y, top) => {
  const dx = Math.abs(x - MID), dy = y - top, half = 34 + (dy < 14 ? 2 : 0);
  if (dy < 0 || y >= FRONT_TOP || dx > half) return null;
  if (dy === 0 || dx > half - 1) return INK;
  if (dy < 5) return dy === 1 ? BONE : dy < 3 ? GOLD : x % 6 < 2 ? BONE : AMBER;
  if (dx > half - 6) return dx > half - 2 ? BRONZE : x < MID ? GOLD : AMBER;
  if (dx > half - 7 || dy === 5) return INK;
  return dy < 11 ? '#3c0a18' : '#5a1022';
};
const heapAt = (x, y, height, frame) => {
  const dx = Math.abs(x - MID), top = FRONT_TOP - height * (1 - (dx / 29) ** 2) + ((x * 7) % 5 < 2 ? 1 : 0);
  if (dx > 27 || y < top || y >= FRONT_TOP) return null;
  const row = Math.floor((FRONT_TOP - y) / 4), along = (x + (row % 2) * 4) % 8, deep = (FRONT_TOP - y) % 4;
  if ((x * 13 + y * 29 + frame * 17) % 61 < 2) return '#ffffff';
  if (y < top + 1) return BONE;
  return along === 0 ? BRONZE : deep === 0 ? AMBER : deep === 3 && along < 6 ? BONE : GOLD;
};
const shineAt = (x, y, strength) => {
  const dx = Math.abs(x - MID), up = FRONT_TOP - y;
  if (up < 0 || dx > 32 + up * .25) return null;
  const fade = strength * (1 - up / 44);
  return fade <= 0 ? null : [up < 10 ? '#fff4d8' : '#ffd860', Math.round(fade * 6) / 6];
};
const chestFrame = (x, y, frame) => {
  if (frame === 0) return closedLidAt(x, y, FRONT_TOP - 1) ?? frontAt(x, y);
  if (frame === 1) return closedLidAt(x, y, FRONT_TOP - 5) ?? (y >= FRONT_TOP - 4 && y < FRONT_TOP && x > LEFT + 1 && x < RIGHT - 1 ? '#ffffff' : frontAt(x, y));
  if (frame === 2) return closedLidAt(x, y, 25) ?? frontAt(x, y) ?? (x > LEFT + 2 && x < RIGHT - 2 && y > 25 && y < FRONT_TOP ? (y > 32 ? '#ffffff' : BONE) : null);
  return heapAt(x, y, frame === 3 ? 13 : 12, frame) ?? frontAt(x, y) ?? openLidAt(x, y, 13);
};
save('loot_chest', draw(BW * 5, BH, (x, y) => chestFrame(x % BW, y, Math.floor(x / BW))));
save('loot_chest_glow', draw(BW, BH, (x, y) => frontAt(x, y) ? null : shineAt(x, y, .9)));

// 3. 도는 햇살과 당첨 별빛. 색은 게임에서 입힌다.
const RAYS = 176;
save('loot_rays', draw(RAYS, RAYS, (x, y) => {
  const dx = x + .5 - RAYS / 2, dy = y + .5 - RAYS / 2, r = Math.hypot(dx, dy);
  const turn = (Math.atan2(dy, dx) / Math.PI / 2 + 1) * 12 % 1;
  const fade = 1 - r / (RAYS / 2);
  return fade <= 0 || turn > .5 ? null : ['#ffffff', Math.ceil(fade * 6) / 6];
}));
const STAR = 64;
save('loot_star', draw(STAR, STAR, (x, y) => {
  const dx = x + .5 - STAR / 2, dy = y + .5 - STAR / 2, r = Math.hypot(dx, dy), angle = Math.atan2(dy, dx);
  const tip = n => Math.abs(((angle / Math.PI / 2 + 1) * n + .5) % 1 - .5) * 2;
  const long = 31 - tip(8) * 24, short = 24 - tip(16) * 9;
  const reach = Math.max(long, short);
  if (r > reach) return null;
  return r > reach - 2 ? '#8c272b' : r > reach - 5 ? '#ff7a2c' : r > 21 ? AMBER : r > 19 ? GOLD : r > 18 ? INK : (Math.floor(r / 3) % 2 ? '#7d1a30' : '#6a1428');
}));

// 4. 카드, 고른 카드 테두리, 바꿀 칸, 버튼
const plate = (w, h, cut, faceAt) => draw(w, h, (x, y) => {
  const d = depthAt(x, y, w, h, cut);
  if (d < 0) return null;
  if (d === 0) return INK;
  if (d < 3) return x + y < (w + h) / 2 ? (d === 1 ? GOLD : AMBER) : (d === 1 ? AMBER : BRONZE);
  return d === 3 ? INK : faceAt(x, y, d);
});
save('loot_card', plate(85, 83, 3, (x, y, d) => {
  if (d === 5 && (x + y) % 2) return BRONZE;
  if (y < 41) return y % 2 ? '#3c0a18' : '#4a0b1b';
  if (y === 41) return AMBER;
  return y % 2 ? '#240710' : '#2a0812';
}));
save('loot_card_pick', draw(93, 91, (x, y) => {
  const d = depthAt(x, y, 93, 91, 4);
  return d < 0 || d > 3 ? null : d === 0 ? ['#ffb43c', .5] : d < 3 ? BONE : GOLD;
}));
save('loot_slot', plate(22, 22, 2, (x, y) => y % 2 ? '#240710' : '#2a0812'));
save('loot_button', plate(40, 18, 2, (x, y, d) => y > 12 ? WINE[3] : d === 4 && y < 6 ? '#c43a50' : y % 2 ? WINE[1] : '#86203a'));
