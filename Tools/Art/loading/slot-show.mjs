// 레버를 당기면 릴이 돌고 과일 사이로 777이 차례로 멈춘 뒤, 7이 번쩍이며 코인이 터져 나온다.
import { blend, clamp01, shade } from './show-canvas.mjs';

export const SLOT_FRAMES = 60;
export const SLOT_LOOP_START = 44;
const BODY = { x0: 34, y0: 22, x1: 122, y1: 122 };
const REEL = { x: 41, y: 40, width: 24, gap: 1, row: 17, rows: 3 };
const PULL_START = 2, PULL_BOTTOM = 7, PULL_END = 13, SPIN_START = 6, STOPS = [21, 28, 35], WIN = 37;
const SPIN_ROWS_PER_FRAME = .85, SYMBOL = 15;
const COIN = { count: 34, period: 16, gravity: .42 };

const inside = (x, y, cx, cy, rx, ry = rx) => ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2 <= 1;
const ball = (x, y, cx, cy, r, base) => inside(x, y, cx, cy, r) ? (inside(x, y, cx - r * .35, cy - r * .35, r * .32) ? '#ffffff' : shade(base, 1.08 - Math.hypot(x - cx + r * .3, y - cy + r * .3) / r * .32)) : null;
// 15x15 칸에 그린 기호. 7은 원본 색 그대로 빛나야 해서 따로 구분한다.
const SYMBOLS = {
  seven: (x, y) => {
    const isStroke = (px, py) => (py >= 1 && py <= 4 && px >= 2 && px <= 12) || (py > 4 && py <= 13 && px >= 11.5 - (py - 3) * .72 && px <= 15.6 - (py - 3) * .72 && px <= 12.4);
    if (isStroke(x, y)) return y <= 2 || isStroke(x + 1, y) && !isStroke(x - 1, y) ? '#ff6a6a' : '#e8142c';
    return [[1, 0], [-1, 0], [0, 1], [0, -1]].some(([dx, dy]) => isStroke(x + dx, y + dy)) ? '#5a0612' : null;
  },
  cherry: (x, y) => ball(x, y, 4, 10.4, 3.5, '#e8203a') ?? ball(x, y, 10.6, 10, 3.5, '#e8203a') ?? (Math.abs(x - (4.4 + (8 - y) * .55)) < .7 && y > 1.5 && y < 8 || Math.abs(x - (10.2 - (7 - y) * .32)) < .7 && y > 1.5 && y < 8 ? '#3a8a2a' : inside(x, y, 11, 2, 2.6, 1.5) ? '#5ac83c' : null),
  lemon: (x, y) => inside(x, y, 7, 7.5, 5.6, 4.4) || inside(x, y, 1.6, 7.5, 1.6, 1.4) || inside(x, y, 12.4, 7.5, 1.6, 1.4) ? (inside(x, y, 5, 5.6, 1.8, 1) ? '#fffbd0' : y > 9.4 ? '#e0a810' : '#ffdc28') : null,
  melon: (x, y) => {
    if (y < 4 || !inside(x, y, 7, 3.5, 7.2, 8.6)) return null;
    if (!inside(x, y, 7, 3.5, 6.2, 7.4)) return '#1e8a3a';
    if (!inside(x, y, 7, 3.5, 5.4, 6.4)) return '#d8f8c0';
    return (y === 6 && (x === 4 || x === 7 || x === 10)) || (y === 8 && (x === 6 || x === 9)) ? '#2a0a12' : '#ff4058';
  },
  grape: (x, y) => [[7, 12], [5, 9.4], [9, 9.4], [3.2, 6.6], [7, 6.6], [10.8, 6.6]].map(([cx, cy]) => ball(x, y, cx, cy, 2.3, '#9a3cf0')).find(Boolean) ?? (inside(x, y, 9, 2.6, 2.6, 1.4) ? '#5ac83c' : Math.abs(x - 7) < .7 && y > 1 && y < 5 ? '#6a4a1c' : null),
  orange: (x, y) => inside(x, y, 9.4, 1.8, 2.4, 1.3) ? '#5ac83c' : ball(x, y, 7, 8, 5.7, '#ff8c14'),
  berry: (x, y) => y >= 1 && y <= 3 && Math.abs(x - 7) < 4.4 - Math.abs(y - 2) ? '#3aa82c' : y > 3 && y < 14 && Math.abs(x - 7) < 5.6 * Math.sqrt(1 - ((y - 5) / 9) ** 2) ? ((x * 2 + y * 3) % 7 === 0 ? '#ffe678' : x < 5 && y < 7 ? '#ff7a8a' : '#e8143c') : null,
};
// 마지막에 멈추는 줄: 가운데가 7, 위아래는 과일.
const STRIPS = [
  ['seven', 'lemon', 'grape', 'cherry', 'orange', 'melon', 'berry'],
  ['seven', 'cherry', 'melon', 'lemon', 'berry', 'orange', 'grape'],
  ['seven', 'orange', 'berry', 'grape', 'melon', 'cherry', 'lemon'],
];

function reelPosition(reel, frame) {
  const stop = STOPS[reel], settle = 4, travelled = (stop - SPIN_START) * SPIN_ROWS_PER_FRAME;
  if (frame <= SPIN_START) return -travelled - .5 * clamp01((frame - PULL_BOTTOM + 3) / 3) * 0;
  if (frame < stop) return -travelled + (frame - SPIN_START) * SPIN_ROWS_PER_FRAME;
  const age = frame - stop;
  return age < settle ? [.32, .2, -.1, -.04][age] : 0;
}

function drawReels(canvas, frame) {
  const isWon = frame >= WIN, blink = isWon && Math.floor((frame - WIN) / 2) % 2 === 0, height = REEL.row * REEL.rows;
  STRIPS.forEach((strip, reel) => {
    const left = REEL.x + reel * (REEL.width + REEL.gap), position = reelPosition(reel, frame), isSpinning = frame > SPIN_START && frame < STOPS[reel], samples = isSpinning ? 4 : 1;
    canvas.fill(left, REEL.y, left + REEL.width - 1, REEL.y + height - 1, (x, y) => {
      const localY = y - REEL.y, curve = 1 - Math.abs(localY - height / 2 + .5) / (height / 2) * .42, isPayRow = Math.abs(localY - height / 2 + .5) < REEL.row / 2;
      let sum = [0, 0, 0], glow = 0;
      for (let sample = 0; sample < samples; sample++) {
        const at = localY / REEL.row - 1 - position + sample / samples * SPIN_ROWS_PER_FRAME * .8, row = Math.floor(at), name = strip[((row % strip.length) + strip.length) % strip.length];
        const symbol = SYMBOLS[name](x - left - Math.floor((REEL.width - SYMBOL) / 2), Math.floor((at - row) * REEL.row + .001) - 1);
        const paper = isWon && isPayRow ? (blink ? '#fff27a' : '#ffffff') : '#f6ecd6';
        const dim = isWon && !isPayRow ? .38 : 1, isLitSeven = isWon && isPayRow && symbol;
        if (isLitSeven) glow = 1.4; else if (isWon && isPayRow) glow = blink ? .75 : .5; else glow = .1;
        sum = sum.map((v, k) => v + shade(isLitSeven && blink ? blend(symbol, '#ff5030', .35) : symbol ?? paper, curve * dim)[k] / samples);
      }
      return { color: sum, glow };
    });
  });
}

function drawCabinet(canvas, frame) {
  const { x0, y0, x1, y1 } = BODY, isWon = frame >= WIN, reelRight = REEL.x + (REEL.width + REEL.gap) * 3 - 2, reelBottom = REEL.y + REEL.row * REEL.rows - 1;
  canvas.fill(x0, y0, x1, y1, (x, y) => {
    const corner = Math.min(x - x0, x1 - x) + Math.min(y - y0, y1 - y) < 3, edge = Math.min(x - x0, x1 - x, y - y0, y1 - y);
    if (corner) return null;
    return edge < 2 ? { color: '#ffc83c', glow: .3 } : shade('#b0142c', 1.15 - (x - x0) / (x1 - x0) * .45 - (y - y0) / (y1 - y0) * .2);
  });
  // 간판
  canvas.fill(x0 + 8, 5, x1 - 8, 30, (x, y) => Math.min(x - x0 - 8, x1 - 8 - x) + (y - 5) < 4 ? null : Math.min(x - x0 - 8, x1 - 8 - x, y - 5) < 2 ? { color: '#ffc83c', glow: .4 } : '#2a0a34');
  canvas.text('JACKPOT', Math.round((x0 + x1) / 2) - 27, 12, n => isWon ? ((n + frame) % 3 ? '#ffe600' : '#ffffff') : frame % 14 < 7 === n % 2 < 1 ? '#ff6ad8' : '#a03a90', isWon ? 1.2 : .6, 2);
  for (let i = 0; i < 12; i++) {
    const isLit = isWon ? (i + Math.floor(frame / 2)) % 2 === 0 : (i + Math.floor(frame / 3)) % 4 === 0, y = y0 + 12 + (i % 6) * 9, x = i < 6 ? x0 + 3 : x1 - 4;
    canvas.fill(x, y, x + 1, y + 1, isLit ? '#fff6c0' : '#7a4a14', isLit ? 1.2 : 0);
  }
  canvas.fill(REEL.x - 2, REEL.y - 2, reelRight + 2, reelBottom + 2, { color: '#ffc83c', glow: isWon ? .9 : .25 });
  canvas.fill(REEL.x - 1, REEL.y - 1, reelRight + 1, reelBottom + 1, '#1a0a14');
  // 버튼과 코인 받침
  ['#00e5ff', '#ffe600', '#39ff14'].forEach((c, i) => canvas.fill(50 + i * 21, 97, 63 + i * 21, 101, (x, y) => y === 101 ? shade(c, .45) : { color: shade(c, .85), glow: .35 }));
  canvas.fill(48, 107, 108, 117, (x, y) => Math.min(x - 48, 108 - x, y - 107, 117 - y) < 1 ? { color: '#ffc83c', glow: .3 } : '#12060e');
}

function drawLever(canvas, frame) {
  const pull = frame < PULL_START ? 0 : frame <= PULL_BOTTOM ? Math.sin((frame - PULL_START) / (PULL_BOTTOM - PULL_START) * Math.PI / 2) : Math.max(0, Math.cos((frame - PULL_BOTTOM) / (PULL_END - PULL_BOTTOM) * Math.PI / 2));
  const x = 132, pivotY = 74, ballY = pivotY - Math.cos(pull * 2.35) * 32, radius = 5 + Math.sin(pull * 2.35) * 1.4;
  canvas.fill(123, pivotY - 8, 129, pivotY + 8, (px, py) => Math.min(py - pivotY + 8, pivotY + 8 - py) < 1 ? '#7a4a14' : shade('#ffc83c', 1.1 - (px - 123) * .09));
  canvas.fill(129, pivotY - 3, x + 2, pivotY + 3, (px, py) => shade('#c8ccdc', 1 - Math.abs(py - pivotY) * .15));
  canvas.fill(x - 1, Math.min(ballY, pivotY), x + 1, Math.max(ballY, pivotY), px => shade('#e8ecff', px === x - 1 ? 1 : px === x ? .8 : .5));
  canvas.disc(x, ballY, radius, (px, py) => ({ color: Math.hypot(px - x + 2, py - ballY + 2) < 1.6 ? '#ffffff' : shade('#ff1e32', 1.05 - Math.hypot(px - x + 2, py - ballY + 2) / radius * .35), glow: .6 }));
}

function drawCoin(canvas, x, y, spin, fade) {
  const width = Math.max(.6, Math.abs(Math.cos(spin)) * 4);
  canvas.fill(x - 4, y - 4, x + 4, y + 4, (px, py) => {
    const r = ((px - x) / width) ** 2 + ((py - y) / 4) ** 2;
    return r > 1.05 ? null : { color: shade(r > .62 ? '#d88a14' : px - x + py - y < -1 ? '#fff6b0' : '#ffd23c', fade), glow: .55 * fade };
  });
}

function drawCoinBurst(canvas, frame) {
  const age = frame - WIN;
  if (age < 0) return;
  for (let i = 0; i < COIN.count; i++) {
    const born = i % COIN.period, isFirstBurst = i % 3 !== 0, delay = isFirstBurst ? born % 4 : born;
    const life = (age - delay + COIN.period * 4) % COIN.period;
    if (age < delay) continue;
    const random = Math.sin(i * 78.233) * 43758.5453 % 1, spread = (random - .5 * Math.sign(random)) * 2, angle = -Math.PI / 2 + ((i * .618) % 1 - .5) * 2.7, speed = 4.6 + Math.abs(spread) * 2.2;
    const x = 78 + Math.cos(angle) * speed * life, y = 60 + Math.sin(angle) * speed * life + COIN.gravity * life * life / 2, margin = Math.min(x, y, 159 - x, 127 - y);
    if (margin < 5) continue;
    if (life > COIN.period - 4 || margin < 9) canvas.sparkle(x, y, Math.max(1, Math.min(3, COIN.period - life)), '#ffe678');
    else drawCoin(canvas, x, y, life * .9 + i, 1);
  }
  if (age < 5) canvas.sparkle(78, 65, [26, 40, 32, 20, 8][age], '#fff6c0');
}

export function drawSlotMachine(canvas, frame) {
  drawLever(canvas, frame);
  drawCabinet(canvas, frame);
  drawReels(canvas, frame);
  drawCoinBurst(canvas, frame);
}
