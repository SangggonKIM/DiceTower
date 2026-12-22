// 픽셀 UI 생성기: node Tools/Art/ui-panel.mjs <출력.png> [hud | login | field | button]
// 세로는 실제 크기(1/3)로 그려 늘어나지 않으므로 줄무늬와 나뭇결이 뭉개지지 않는다. 9-slice로 가로만 늘려 쓴다.
// 9-slice 경계(좌우, 상하): hud 18, 175 / login 18, 93 / field 5, 10 / button 5, 11
import fs from 'node:fs';
import zlib from 'node:zlib';

const SHAPE = process.argv[3] ?? 'hud';
const [W, H] = { hud: [48, 352], login: [48, 188], field: [16, 22], button: [16, 24] }[SHAPE];
const GLOW = 4, RADIUS = 6;
const FILL = 0.84; // 안쪽 불투명도: 뒷배경은 비치고 흰 글자는 읽히는 선
const C = h => [1, 3, 5].map(i => parseInt(h.slice(i, i + 2), 16));
const WOOD = ['#a65424', '#b8632f', '#bb6633', '#c47040'].map(C);
const hash = (x, y) => { const s = Math.sin(x * 127.1 + y * 311.7) * 43758.5453; return s - Math.floor(s); };

function panel(x, y) {
  const dx = Math.min(x, W - 1 - x) - GLOW, dy = Math.min(y, H - 1 - y) - GLOW;
  const corner = dx < RADIUS && dy < RADIUS;
  const depth = corner ? Math.floor(RADIUS - Math.hypot(RADIUS - dx - 0.5, RADIUS - dy - 0.5) + 0.25) : Math.min(dx, dy);
  if (depth < 0) return [...C('#ff9c4c'), [0.3, 0.17, 0.09, 0.04][-depth - 1] ?? 0];
  if (depth === 0) return [...WOOD[Math.floor(hash(x >> 1, y >> 1) * WOOD.length)], 1];
  if (depth === 1) return [...C('#7c3c1a'), 1];
  return [...C(['#3a7f5e', '#337755', '#32694f', '#337755'][y % 4]), FILL];
}

// 모서리 두 칸을 깎은 작은 판. rows는 위에서 아래로 안쪽 색을 고른다.
function plate(x, y, edge, rows) {
  const dx = Math.min(x, W - 1 - x), dy = Math.min(y, H - 1 - y);
  if (dx + dy < 2) return [0, 0, 0, 0];
  if (dx === 0 || dy === 0 || dx + dy === 2) return [...C(edge), 1];
  return [...C(rows(y)), 1];
}
const PAINT = {
  hud: panel,
  login: panel,
  field: (x, y) => plate(x, y, '#7c3c1a', row => row < 3 ? '#081c1a' : row === H - 2 ? '#1c4a3c' : '#0e2c28'),
  button: (x, y) => plate(x, y, '#4a1a20', row => row === 1 ? '#ffd48c' : row > H - 5 ? '#a04a24' : row < H / 2 ? '#f0a048' : '#e48c3c'),
};

const raw = Buffer.alloc((W * 4 + 1) * H);
for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
  const [r, g, b, a] = PAINT[SHAPE](x, y);
  raw.set([r, g, b, Math.round(a * 255)], y * (W * 4 + 1) + 1 + x * 4);
}
const chunk = (type, data) => {
  const body = Buffer.concat([Buffer.from(type), data]), o = Buffer.alloc(8 + body.length);
  o.writeUInt32BE(data.length); body.copy(o, 4); o.writeUInt32BE(zlib.crc32(body), 4 + body.length);
  return o;
};
const head = Buffer.alloc(13); head.writeUInt32BE(W); head.writeUInt32BE(H, 4); head[8] = 8; head[9] = 6;
fs.writeFileSync(process.argv[2], Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', head), chunk('IDAT', zlib.deflateSync(raw)), chunk('IEND', Buffer.alloc(0))]));
