// 로딩 화면 연출 생성기: node Tools/Art/loading-shows.mjs <출력 폴더>
// 실제 크기(1/3)로 그린다. 한 줄에 8장, 초당 20장으로 재생한다.
import { saveShow } from './loading/show-canvas.mjs';
import { CHIP_FRAMES, drawChips } from './loading/chip-show.mjs';
import { DOMINO_FRAMES, drawDominoes } from './loading/domino-show.mjs';
import { saveRays } from './loading/rays.mjs';
import { ROULETTE_FRAMES, ROULETTE_LOOP_START, drawRoulette } from './loading/roulette-show.mjs';
import { SLOT_FRAMES, SLOT_LOOP_START, drawSlotMachine } from './loading/slot-show.mjs';

const OUT = process.argv[2];
saveShow(OUT, 'loading_chip', CHIP_FRAMES, drawChips);
saveShow(OUT, 'loading_roulette', ROULETTE_FRAMES, drawRoulette);
saveShow(OUT, 'loading_slot', SLOT_FRAMES, drawSlotMachine);
saveShow(OUT, 'loading_domino', DOMINO_FRAMES, drawDominoes);
saveRays(OUT, 'loading_rays');
console.log('반복 시작 장', { loading_roulette: ROULETTE_LOOP_START, loading_slot: SLOT_LOOP_START });
