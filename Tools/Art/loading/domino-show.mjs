// 도미노가 차례로 쓰러졌다가 끝에서부터 다시 선다. 상자를 비스듬히 위에서 본 평행 투영으로 그린다.
import { blend, clamp01, easeIn, shade } from './show-canvas.mjs';

export const DOMINO_FRAMES = 52;
const COUNT = 7, SPACING = 16, SIZE = { thick: 7, wide: 25, tall: 48 };
const YAW = .85, PITCH = .44, ORIGIN = { x: 26, y: 114 };
const FALL_START = 5, FALL_GAP = 2, FALL_FRAMES = 7, RISE_START = 29, RISE_GAP = 2, RISE_FRAMES = 8;
const LEAN = Math.acos(SIZE.thick / SPACING), LAST_LEAN = 1.45;
const FACES = [[6, 1], [2, 5], [4, 3], [5, 5], [1, 4], [3, 6], [6, 6]];
const NEONS = ['#00e5ff', '#ff2bd6', '#ffd400', '#39ff14'];
const PIPS = { 1: [[1, 1]], 2: [[0, 0], [2, 2]], 3: [[0, 0], [1, 1], [2, 2]], 4: [[0, 0], [2, 0], [0, 2], [2, 2]], 5: [[0, 0], [2, 0], [1, 1], [0, 2], [2, 2]], 6: [[0, 0], [2, 0], [0, 1], [2, 1], [0, 2], [2, 2]] };

const project = ([x, y, z]) => {
  const depth = x * Math.sin(YAW) + z * Math.cos(YAW);
  return [ORIGIN.x + x * Math.cos(YAW) - (z - SIZE.wide) * Math.sin(YAW), ORIGIN.y - y * Math.cos(PITCH) - depth * Math.sin(PITCH)];
};

function leanAt(index, frame) {
  const rest = index === COUNT - 1 ? LAST_LEAN : LEAN;
  const fall = easeIn((frame - FALL_START - index * FALL_GAP) / FALL_FRAMES);
  const rise = clamp01((frame - RISE_START - (COUNT - 1 - index) * RISE_GAP) / RISE_FRAMES);
  // 일어설 때는 살짝 지나쳤다가 제자리로 돌아온다.
  const raised = 1 + 1.7 * (rise - 1) ** 3 + .7 * (rise - 1) ** 2;
  return rest * fall * (1 - raised);
}

// 막 부딪혔거나 막 일어선 도미노는 잠깐 더 밝다.
function flashAt(index, frame) {
  const sinceHit = frame - (FALL_START + index * FALL_GAP + FALL_FRAMES), sinceUp = frame - (RISE_START + (COUNT - 1 - index) * RISE_GAP + RISE_FRAMES - 2);
  return Math.max(sinceHit >= 0 ? Math.exp(-sinceHit / 3) : 0, sinceUp >= 0 ? Math.exp(-sinceUp / 3) : 0);
}

function drawFace(canvas, corner, alongU, alongV, colorAt) {
  const [ox, oy] = project(corner), [ux, uy] = project(corner.map((v, i) => v + alongU[i])).map((v, i) => v - [ox, oy][i]), [vx, vy] = project(corner.map((v, i) => v + alongV[i])).map((v, i) => v - [ox, oy][i]);
  const area = ux * vy - uy * vx;
  if (Math.abs(area) < 1) return;
  const xs = [ox, ox + ux, ox + vx, ox + ux + vx], ys = [oy, oy + uy, oy + vy, oy + uy + vy];
  canvas.fill(Math.min(...xs), Math.min(...ys), Math.max(...xs) + 1, Math.max(...ys) + 1, (x, y) => {
    const u = ((x - ox) * vy - (y - oy) * vx) / area, v = ((y - oy) * ux - (x - ox) * uy) / area;
    return u < -.01 || u > 1.01 || v < -.01 || v > 1.01 ? null : colorAt(u, v);
  });
}

function drawDomino(canvas, index, frame) {
  const lean = leanAt(index, frame), sin = Math.sin(lean), cos = Math.cos(lean), flash = flashAt(index, frame), pivot = index * SPACING + SIZE.thick;
  const breathe = .5 + .5 * Math.sin(frame / DOMINO_FRAMES * Math.PI * 4 - index * .7), body = .2 + breathe * .08 + flash * .45, neon = NEONS[index % NEONS.length];
  const at = (thick, tall, wide) => [pivot + thick * cos + tall * sin, -thick * sin + tall * cos, wide];
  const back = at(-SIZE.thick, 0, 0), tallEdge = [SIZE.tall * sin, SIZE.tall * cos, 0], thickEdge = [SIZE.thick * cos, -SIZE.thick * sin, 0], wideEdge = [0, 0, SIZE.wide];
  const white = light => shade('#f2f4ff', light + flash * .2);
  drawFace(canvas, at(-SIZE.thick, SIZE.tall, 0), thickEdge, wideEdge, () => ({ color: white(1), glow: body }));
  drawFace(canvas, back, thickEdge, tallEdge, (u, v) => ({ color: white(u < .12 || v < .03 ? .45 : .58), glow: body * .6 }));
  const face = FACES[index], topLight = .8 + sin * .18;
  drawFace(canvas, back, wideEdge, tallEdge, (u, v) => {
    const isEdge = Math.min(u * SIZE.wide, (1 - u) * SIZE.wide, v * SIZE.tall, (1 - v) * SIZE.tall) < 1;
    if (Math.abs(v - .5) * SIZE.tall < .8 && u > .12 && u < .88) return { color: '#8a86b4', glow: .1 };
    const half = v > .5 ? 0 : 1, localV = (v > .5 ? v - .5 : v) * 2;
    for (const [px, py] of PIPS[face[half]]) {
      const distance = Math.hypot((u - (.24 + px * .26)) * SIZE.wide, (localV - (.2 + py * .3)) * SIZE.tall / 2);
      if (distance < 3) return { color: distance < 1.2 ? blend(neon, '#ffffff', .2 + flash * .3) : neon, glow: .75 + breathe * .35 + flash * .6 };
    }
    return { color: white(isEdge ? topLight * .86 : topLight), glow: body };
  });
}

export function drawDominoes(canvas, frame) {
  for (let index = COUNT - 1; index >= 0; index--) drawDomino(canvas, index, frame);
  const [endX, endY] = project([(COUNT - 1) * SPACING + SIZE.tall, 0, SIZE.wide / 2]), age = frame - (FALL_START + (COUNT - 1) * FALL_GAP + FALL_FRAMES);
  if (age >= 0 && age < 5) for (let i = 0; i < 7; i++) canvas.sparkle(endX - 18 + i * 5, endY - 4 - age * (2 + i % 3) + (i % 2) * 6, [2, 3, 2, 1, 0][age], NEONS[i % 4]);
}
