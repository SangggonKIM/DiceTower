// 반투명 UI 패널(9-slice) 생성기: node Tools/Art/ui-panel.mjs <출력.png> [가로 세로]
// 기본 32x32, 9-slice 경계 14px. 둥근 모서리는 경계 안에만 있어 어떤 크기로 늘려도 픽셀이 찌그러지지 않는다.
import fs from 'node:fs';
import zlib from 'node:zlib';

const [out, w = 32, h = 32] = [process.argv[2], ...process.argv.slice(3).map(Number)];
const NIGHT = [0x1a, 0x1a, 0x2e], NAVY = [0x16, 0x21, 0x3e], BLUE = [0x0f, 0x34, 0x60];
const RADIUS = 8; // 테두리 두께(7px)보다 커야 안쪽 줄까지 함께 둥글어진다
const FILL = 0.74; // 안쪽 불투명도: 뒷배경은 비치고 흰 글자는 읽히는 선

function pixel(x, y) {
  const dx = Math.min(x, w - 1 - x), dy = Math.min(y, h - 1 - y), corner = dx < RADIUS && dy < RADIUS;
  const depth = corner ? Math.floor(RADIUS - Math.hypot(RADIUS - dx - 0.5, RADIUS - dy - 0.5) + 0.25) : Math.min(dx, dy);
  if (depth < 0) return [0, 0, 0, 0];
  if (depth === 0) return [...NIGHT, 0.95];
  if (depth <= 3) return [...BLUE, 0.95];
  if (depth <= 5) return [...NAVY, 0.95];
  if (depth === 6) return [...NIGHT, 0.95];
  return [...NIGHT, FILL];
}

const raw = Buffer.alloc((w * 4 + 1) * h);
for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
  const [r, g, b, a] = pixel(x, y);
  raw.set([r, g, b, Math.round(a * 255)], y * (w * 4 + 1) + 1 + x * 4);
}
const chunk = (type, data) => {
  const body = Buffer.concat([Buffer.from(type), data]), o = Buffer.alloc(8 + body.length);
  o.writeUInt32BE(data.length); body.copy(o, 4); o.writeUInt32BE(zlib.crc32(body), 4 + body.length);
  return o;
};
const head = Buffer.alloc(13); head.writeUInt32BE(w); head.writeUInt32BE(h, 4); head[8] = 8; head[9] = 6;
fs.writeFileSync(out, Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', head), chunk('IDAT', zlib.deflateSync(raw)), chunk('IEND', Buffer.alloc(0))]));
