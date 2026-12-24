// AUTO·SPEED 버튼: node Tools/Art/auto-button.mjs <출력 폴더>
// 실제 크기(1/2)로 그린다. 판과 게이지 틀은 9-slice, 게이지 칸 채움은 가로로 늘려 쓴다. 글자와 숫자는 그려 넣지 않는다.
import { depthAt, draw, drawRows, saverTo } from './pixel-sprite.mjs';

const save = saverTo(process.argv[2]);
const INK = '#1c0a12', BONE = '#fff4d8', GOLD = '#ffd860', AMBER = '#d9982c', BRONZE = '#8a5322';

save('auto_plate', draw(24, 25, (x, y) => {
  const d = depthAt(x, y, 24, 25, 3);
  if (d < 0) return null;
  if (d === 0) return INK;
  if (d === 1) return y < 12 ? AMBER : BRONZE;
  return d === 2 ? '#2a0612' : y < 12 ? '#5a1022' : '#4a0b1b';
}));

// 둘레에 자국이 박힌 칩. 켜지면 마젠타(게이지와 같은 색), 꺼지면 회색.
const CHIPS = {
  on: { rim: '#b01e84', shade: '#6e0752', mark: BONE, hole: '#2a0620' },
  off: { rim: '#6a657c', shade: '#4a4658', mark: '#b3aebf', hole: '#2b2836' },
};
const SIZE = 29;
for (const [name, c] of Object.entries(CHIPS)) save(`auto_chip_${name}`, draw(SIZE, SIZE + 1, (x, y) => {
  const dx = x + .5 - SIZE / 2, dy = y + .5 - SIZE / 2, r = Math.hypot(dx, dy) / (SIZE / 2);
  if (r > 1) return y > 14 && Math.hypot(dx, dy - 1) <= SIZE / 2 ? INK : null;
  if (r > .92) return INK;
  if (r < .74) return c.hole;
  if (r < .8) return c.shade;
  const turn = ((Math.atan2(dy, dx) / Math.PI * 4) % 1 + 1) % 1;
  return Math.min(turn, 1 - turn) < .2 ? c.mark : c.rim;
}));

save('auto_track', draw(12, 11, (x, y) => {
  const d = depthAt(x, y, 12, 11, 1);
  return d < 0 ? null : d === 0 ? (y < 5 ? '#120409' : BRONZE) : '#2a0620';
}));
save('auto_cell', draw(6, 9, (x, y) => (y === 0 ? '#1a0313' : '#3a0a2c')));
// 차오르는 칸은 오른쪽 끝(액체의 앞면)이 밝다. 다 찬 칸은 더 밝은 분홍에 윗면 빛.
save('auto_fill', draw(6, 9, (x, y) => (x === 5 ? '#ffb0e4' : y === 0 ? '#e04ab0' : y > 6 ? '#6e0752' : '#a5167a')));
save('auto_filled', draw(6, 9, (x, y) => (y === 0 || (y === 2 && x > 0 && x < 4) ? '#ffc4ea' : y === 1 || y === 3 ? '#ff6fcb' : y > 6 ? '#a5167a' : '#ea3fae')));
save('auto_flash', draw(6, 9, () => BONE));

const lamp = c => drawRows(['.kkkk.', 'koooak', 'kowoak', 'koooak', 'kaaaak', '.kkkk.'], { k: INK, ...c });
save('auto_lamp_on', lamp({ o: '#4cff6c', a: '#1f9c4a', w: '#e8ffd8' }));
save('auto_lamp_off', lamp({ o: '#6b1220', a: '#450a16', w: '#a8323e' }));

const BODY = ['kkkkkkkkkkkkk', 'kGGGGGGGGGGak', 'kGggggggggggk'.replace(/g(?=k$)/, 'a'), 'kggggkkkgggak', 'kggggkkkgggak', 'kgggggkggggak', 'kgggggkggggak', 'kbbbbbbbbbbbk', '.kkkkkkkkkkk.'];
const COLORS = { k: INK, G: GOLD, g: AMBER, a: '#b87a24', b: BRONZE, s: '#c9c2d4', S: '#8d87a0' };
// 열려도 크기가 같게 닫힌 쪽은 위 두 줄을 비워 둔다.
save('auto_lock', drawRows(['.............', '.............', '...kkkkkkk...', '..ksssssSSk..', '..kskkkkkSk..', '..ksk...kSk..', '..ksk...kSk..', ...BODY], COLORS));
save('auto_lock_open', drawRows(['...kkkkkkk...', '..ksssssSSk..', '..kskkkkkSk..', '..ksk...kSk..', '..ksk...kkk..', '..ksk........', '..ksk........', ...BODY], COLORS));
