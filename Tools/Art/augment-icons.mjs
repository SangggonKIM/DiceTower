// 증강 아이콘 8종(16x16, 아이템 아이콘과 같은 크기): node Tools/Art/augment-icons.mjs <출력 폴더>
// 파일 이름은 AugmentTable의 Id. 화면에서는 3배로 보인다.
import path from 'node:path';
import { C, writeRgba } from './pixel-canvas.mjs';

const SIZE = 16;
// 재질마다 윤곽 · 그늘 · 바탕 · 밝은 면 순서
const INK = {
  k: '#3b0f24', r: '#9c1f38', R: '#de3b45', P: '#ff8074',
  n: '#1b2150', b: '#2b52b0', B: '#3f8cf0', S: '#8fd0ff',
  o: '#40241f', g: '#b0641e', G: '#eda32c', Y: '#ffd94a', L: '#fff6c2',
  d: '#12341f', e: '#1f7a35', E: '#4fbb45', M: '#a6ec7a',
  v: '#33204f', w: '#b7a5cf', W: '#efe7f7', '@': '#ffffff',
  c: '#6b3fb8', m: '#a35bf0',
};
const ICONS = {
  // 홀수 눈(3)이 나온 빨간 주사위가 속도선을 끌고 달린다.
  odd_rush: `
................
................
.....kkkkkkkkkk.
....kPPPPPPPPPRk
.PP.kPRRRRRRRRrk
....kPR@@RRRRRrk
....kPR@@RRRRRrk
PPP.kPRRR@@RRRrk
....kPRRR@@RRRrk
....kPRRRRR@@Rrk
.PP.kPRRRRR@@Rrk
....kPRRRRRRRRrk
....kRrrrrrrrrrk
.....kkkkkkkkkk.
................
................`,
  // 짝수 눈(4)이 나온 파란 주사위가 물결을 탄다.
  even_flow: `
...nnnnnnnnnn...
..nSSSSSSSSSBn..
..nSBBBBBBBBbn..
..nSB@@BB@@Bbn..
..nSB@@BB@@Bbn..
..nSBBBBBBBBbn..
..nSB@@BB@@Bbn..
..nSB@@BB@@Bbn..
..nSBBBBBBBBbn..
..nBbbbbbbbbbn..
...nnnnnnnnnn...
.SS...SSS...SS..
S@@S.S@@@S.S@@S.
BSSBSBSSSBSBSSBS
bBBbBbBBBbBbBBbB
.bb..bbbbb..bb..`,
  // 돛단배
  yacht_club: `
.......oo.......
......oRRo......
.....ooRo.......
.....@oo........
....@@oWo.......
....@@oWWo......
...@@@oWWwo.....
...@@@oWWWwo....
..@@@@oWWWWwo...
..@@@@oWWWWWwo..
.....ooooooooo..
.ooooGGGGGGGGoo.
.oLYYYYYYYYYGo..
..oYGGGGGGGgo...
SSSoooooooooSSSS
BBSSBBBSSBBBSSBB`,
  // 창문이 빨강 셋, 파랑 둘인 집(셋 + 둘)
  full_house_plus: `
.......kk.......
......kPRk.kkk..
.....kPRRRkrrk..
....kPRRRRRkrk..
...kPRRRRRRRkk..
..kPRRRRRRRRRk..
.kPRRRRRRRRRRRk.
.kkkkkkkkkkkkkk.
..oLWWWWWWWWwo..
..oWRRWRRWRRwo..
..oWRRWRRWRRwo..
..oWWWWWWWWWwo..
..oWWBBWWBBWwo..
..oWWBBWWBBWwo..
..owwwwwwwwwwo..
..oooooooooooo..`,
  // 한 칸씩 이어 올라가는 계단과 화살표
  straight_plus: `
..........ddddd.
..........dMMEd.
.........dddMEd.
........dMEdMEd.
.......dMEd.ddd.
......dMEd......
.....dEEd.nnnnn.
......dd..nSSBn.
.......vvvvSBbn.
.......vmmcSBbn.
....kkkkmccSBbn.
....kPPRmccSBbn.
.oooPRRrmccSBbn.
.oLYPRRrmccSBbn.
.oYGPRRrmccSBbn.
.oooookkkvvvnnn.`,
  // 같은 눈 주사위 셋이 뭉친 더미
  group_up: `
....vvvvvvvv....
...vWWWWWWWwv...
...vWWWWWWWwv...
...vWWWRRWWwv...
...vWWWRRWWwv...
...vWWWWWWWwv...
...vwwwwwwwwv...
.vvvvvvvvvvvvvv.
vWWWWWwvvWWWWWwv
vWWWWWwvvWWWWWwv
vWWRRWwvvWWRRWwv
vWWRRWwvvWWRRWwv
vWWWWWwvvWWWWWwv
vWWWWWwvvWWWWWwv
vwwwwwwvvwwwwwwv
.vvvvvv..vvvvvv.`,
  // 반짝이는 금 주사위와 금화
  midas: `
.............L..
.............L..
...........LL@LL
.............L..
.ooooooooo...L..
oLLLLLLLLYo.....
oLYYYYYYYGo.....
oLYooYYYYGo.....
oLYooYYYYGoooo..
oLYYYYYYYGoLLYo.
oLYYYYooYoLYoYGo
oLYYYYooYoLYoYGo
oLYYYYYYYoYYoGGo
oYGGGGGGGGoYGGo.
.ooooooooo.ooo..
................`,
  // 눈 6 주사위와 다시 굴리는 화살표
  lucky_six: `
....ddddddddd...
...dMMMMMMMMMd..
..dMMddddddMMMd.
...dd.....ddMMd.
.vvvvvvvvvv.dMMd
vWWWWWWWWWWvdMMd
vWWeeWWeeWddMMdd
vWWeeWWeeWdMMMMd
vWWWWWWWWWwdMMd.
vWWeeWWeeWwvdd..
vWWeeWWeeWwv....
vWWWWWWWWWwv....
vWWeeWWeeWwv....
vWWeeWWeeWwv....
vwwwwwwwwwwv....
.vvvvvvvvvv.....`,
};

for (const [augmentId, art] of Object.entries(ICONS)) {
  const rows = art.trim().split('\n');
  if (rows.length !== SIZE || rows.some(row => row.length !== SIZE)) throw new Error(`${augmentId}: ${rows.length}줄, ${rows.map(row => row.length)}`);
  const sprite = Buffer.alloc(SIZE * SIZE * 4);
  rows.forEach((row, y) => [...row].forEach((ink, x) => { if (ink !== '.') sprite.set([...C(INK[ink]), 255], (y * SIZE + x) * 4); }));
  writeRgba(path.join(process.argv[2], `${augmentId}.png`), SIZE, SIZE, sprite);
}
console.log(Object.keys(ICONS).join(' '), `${SIZE}x${SIZE}`);
