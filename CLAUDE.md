# DICE TOWER : 운명의 주사위

Unity 2D 인크리멘탈 게임 (3일 게임잼, 마감 12/24 15:00, WebGL 빌드 → itch.io).
주사위를 사서 쌓고, 전체를 굴려 골드를 얻고, 업그레이드로 성장한다.
직접 플레이(ROLL 길게 눌러 흔들기 충전) + 방치(자동 굴리기) 이중 구조.
족보(요트다이스), 주사위 희귀도, 강화, 증강, 마일스톤으로 성장하고 한 번의 굴림으로 1e18 골드를 벌면 클리어.

## 기술 스택
- Unity 6.3 (2D), C#, DOTween, TextMeshPro
- 주사위 물리: LowLevelPhysics2D (Box2D v3, GameObject 없는 저수준 API)
- 서버: **PlayFab (Unity SDK 직접 연동, 중간 서버 없음)**
  - 인증: RegisterPlayFabUser / LoginWithEmailAddress, 게스트는 LoginWithCustomID
  - 유저 데이터: Player Data 키 `SaveData` (JSON 한 덩어리)
  - 기획 데이터: Title Data 키 `DiceTable`, `UpgradeTable`, `ComboTable`, `AugmentTable`, `BalanceTable`, `ItemTable` (outgame.md 4절)
- 타깃: **WebGL** (스레드/소켓 사용 금지, 비동기는 async/await 또는 UniTask) → itch.io 배포
- 해상도: **1920×1080 (16:9)**. UI는 Canvas Scaler 기준 해상도 1920×1080, 프로토타입 px 수치는 x1.2로 환산

## 폴더 구조와 의존 방향
```
Assets/02.Scripts/
  Common/    Unity 공용 베이스 클래스 (SingletonBehaviour 등). UnityEngine 사용 가능, 게임 로직은 두지 않는다
  Core/      순수 C#. 게임 전체가 쓰는 계산 (GameState, RollService, EconomyCalculator, NumberFormatter)
  Data/      DTO, SaveData, 테이블 스키마·검증 (`Tables/`, `GameTables`, 읽기 전용 기획 데이터)
  Network/   IApiClient, PlayFabApiClient, MockApiClient, PlayFabAsync (콜백→async 래퍼)
  Outgame/   기능별 폴더/<02.UseCase|03.Manager|04.Domain|05.Repository> (outgame.md 0절, 훅이 강제)
  UI/        화면(View). 이벤트를 구독해 그리고, 입력은 UseCase/Service 호출로 넘긴다
  Ingame/    주사위 통/슈트, 굴리기 상태 머신, 물리(LowLevelPhysics2D), 입력(흔들기 충전)
  Effects/   ObjectPool, CoinFx, FloatingText, 히트스톱, 카메라 셰이크, 오디오(AudioManager)
  App/       조립 지점(GameBootstrapper). 구현체를 만들어 생성자/Construct로 주입하는 유일한 곳
```
의존 방향: `App → (전부)`, `UI → Outgame / Ingame / Effects → Core ← Data`, `Network → Data`, 모두 `Common`을 쓸 수 있다. App 외에는 아무도 App을 참조하지 않는다.
**Core는 Network, UnityEngine을 모른다.** asmdef는 쓰지 않으므로(전부 Assembly-CSharp) 컴파일러가 막아 주지 않는다. pre-commit의 `scripts/check-staged.sh`가 Core의 UnityEngine/DOTween/PlayFab 참조를 텍스트로 검사하니, 코드를 쓸 때 직접 지킨다.
**Core와 Outgame Manager의 경계**: 게임 전체가 쓰는 계산(경제, 굴림, 숫자 표기)은 Core, 기능 하나에만 쓰는 계산은 그 기능의 Manager에 둔다. Manager는 Core를 호출할 수 있다.

## 싱글톤 규칙 (훅이 강제함)
- 싱글톤 MonoBehaviour는 **반드시 `Common/SingletonBehaviour<T>`를 상속**한다. `static Instance`/`_instance`를 직접 만들지 않는다.
- `T`는 자기 자신이다: `public class AuthManager : SingletonBehaviour<AuthManager>`.
- `Awake`/`OnDestroy`가 필요하면 `protected override`로 쓰고 맨 앞에서 `base.Awake()`/`base.OnDestroy()`를 부른다. `private void Awake()`로 쓰면 부모 Awake가 실행되지 않아 인스턴스가 등록되지 않는다. (Unity 메시지를 private으로 쓰는 컨벤션의 예외)
- 검사: PostToolUse 훅과 pre-commit의 `scripts/check-singleton.sh`.

## 핵심 규칙 (어기지 말 것)
1. **로직과 화면 분리**: 계산과 상태는 Core(순수 C#). View는 이벤트(`OnDieLanded(value, isCrit)` 등)를 구독해 그리기만 한다. View에서 GameState를 직접 수정하지 않고 Service를 호출한다.
2. **서버 접근은 `IApiClient`로만**. UI/Ingame/Core에서 `PlayFab` 네임스페이스를 직접 쓰지 않는다. 개발 중에는 `MockApiClient`로 오프라인 동작이 가능해야 한다.
3. **수치 하드코딩 금지**: 주사위 능력치, 업그레이드 비용(`base × growth^level`)은 반드시 Title Data 테이블에서 읽는다.
4. **풀링 필수**: 코인, 플로팅 숫자, 파티클, 주사위 이펙트에 `Instantiate/Destroy` 금지. `ObjectPool`을 사용한다.
5. **숫자는 `double`**, 표시는 `NumberFormatter` 한 곳에서만 (K/M/B/T/Qa/Qi 영문 단위로 3자리마다 축약, 유효숫자 3개).
6. **시크릿 금지**: PlayFab `DeveloperSecretKey` 등 서버 시크릿은 코드/저장소/로그에 절대 넣지 않는다. TitleId만 허용.
7. **주사위 물리는 `UnityEngine.LowLevelPhysics2D`(Box2D v3)** 로 처리한다. 주사위마다 GameObject/Rigidbody2D/Collider2D를 만들지 않는다.
   - 물리 월드/바디는 Ingame에서만 다룬다. 물리는 움직임만 담당하고, 눈금·점수는 착지(바디 sleep) 이벤트를 받은 Core `RollService`가 결정한다.
   - 렌더링은 풀링된 SpriteRenderer를 바디 위치에 동기화하거나 인스턴싱으로 그린다.
   - 코인, 플로팅 숫자, UI 같은 연출은 **DOTween**(DOJump/DOMove)으로 처리한다. 물리를 쓰지 않는다.
   - 최대 주사위 수(약 700개) 기준으로 WebGL(싱글 스레드) 성능을 확인한다.

## 기획 원본 (Notion) — 반드시 따를 것
게임 기획은 노션 **DiceTower 기획서**가 원본이다. 작업 전에 읽고, 기획이 확정 변경되면 노션을 갱신한다.
@.claude/rules/notion-spec.md

## Outgame 상세 규칙
@.claude/rules/outgame.md

## 버튼 움직임
- 씬의 모든 버튼·토글에는 `ButtonMotionPresenter`(`UI/Common/Motion`)가 올림·눌림·출렁임을 자동으로 붙인다. 새 버튼도 따로 연결하지 않는다. 자기 연출이 있는 버튼(ROLL, LOGIN, 게스트 플레이)만 인스펙터 `_selfMovingButtons`에 넣는다.
- 세기는 `Assets/07.Datas/button_feel.asset`에서 정한다(긴 변의 길이에 따라 작은 버튼·큰 버튼의 느낌을 섞는다). `UnaffordablePress`를 붙인 구매 버튼은 골드가 모자랄 때 누르면 좌우로 흔들린다.
- 버튼마다 다른 연출은 `ButtonReactionView`를 상속해 그 위에 겹친다: 빛 `ButtonGlowView`, 칩 회전 `ChipSpinView`, 스페이드 튐 `SpadeHopView`(수량 버튼 RESET·+10·MAX는 칩, 줄이기·늘리기는 스페이드). 버튼 자신은 투명한 클릭 영역이고 자식 그림만 움직인다. 그림은 `Tools/Art/shop-buttons.mjs`로 다시 만든다.
- 프리팹 안의 버튼이나 실행 중에 만드는 버튼이 자기 연출을 가지면 `SelfMovingButton`을 붙여 공통 출렁임에서 뺀다(강화 줄).
- 주사위 구매 버튼은 `UI/Shop/CoinButton`(프리팹 `CoinBuyButton`, 그림 `Tools/Art/coin-button.mjs`)이고, 연출은 구매를 기다리게 하지 않는다. 다시 누르면 연출만 처음부터 돈다.
- 버튼 자신의 크기를 바꾸는 다른 연출은 `DOPunchScale`처럼 지금 크기에서 시작하지 말고 목표 크기를 정해서 쓴다(`ScalePulse`). 마우스가 올라가 커진 크기가 원래 크기로 굳는다.

## 마우스 커서
- 커서는 `GameCursorView`(`UI/Cursor`, 프리팹 `GameCursor`)가 그린다. 웹에서는 게임이 그리면 프레임만큼 늦게 따라오므로, 스페이드·룰렛 커서는 `BrowserCursorView`가 자세별로 구운 그림을 브라우저 커서로 넘긴다(`BrowserCursor.jslib`, 웹 템플릿의 `--game-cursor`). 화면 끝에 걸칠 때와 에디터에서는 게임이 직접 그린다.
- 브라우저 커서는 128px까지만 되어, 넘으면 줄여서 굽는다(큰 화면의 룰렛). 커서 그림을 바꾸면 Read/Write를 켜 둔다(굽는 데 필요).

## 강화 패널
- 줄 전체가 버튼이다(`UpgradeRowView`, 프리팹 `UpgradeRow`). 가격 칩 `UpgradeChipView`, 레벨 숫자판 `LevelBoardView`, MAX 도장 `MaxStampView`, 날아가는 칩 `ChipFlightView`(미리 만든 3개를 돌려 쓴다)로 나뉜다. 저장 중에 누른 구매는 `UpgradePanelView`가 기억했다가 저장이 끝나면 처리한다.
- 강화마다 다른 소품·짧은 설명·반응 소리는 `07.Datas/UpgradeLooks/upgrade_looks.asset`에서 정한다. 새 강화는 `UpgradePropView`를 상속한 소품 프리팹(`03.Prefabs/UI/UpgradeProps`)과 여기에 한 줄을 더한다. 짧은 설명의 숫자는 `UpgradeTable`과 맞춘다.
- MAX 명패(`MaxUpgradeButtonView`)는 지금 골드로 살 수 있는 만큼 한 번에 올리고 저장은 한 번만 한다(`UpgradeManager.CreateMaxQuote`). 마우스를 올리면 최대 레벨 자리에 오를 레벨 수, 칩에 총비용을 보인다.
- 불러온 레벨과 MAX는 연출 없이 끝난 모습으로 보인다. 그림은 `Tools/Art/upgrade-board.mjs`로 다시 만든다.

## AUTO·SPEED 버튼
- `UI/Hud/AutoRoll`: 칩(`AutoRollChipView`)에 남은 시간, 옆에 7칸 게이지(`AutoRollGaugeView`), 해금 전에는 자물쇠(`AutoRollLockView`). 남은 시간은 `IAutoRollToggle.RemainingSeconds`만 읽고 화면에서 따로 세지 않는다. 그림은 `Tools/Art/auto-button.mjs`로 다시 만든다.
- SPEED 버튼(`GameSpeedToggleView`)은 같은 판에 배속 글자와 계기판(`UI/Hud/Speed/SpeedDialView`)을 얹는다. 눈금 등과 바늘 각도는 배속 단계 수에 맞춰 정해지고, 단계 색은 `GameSpeedToggleView`, 바늘 움직임은 `SpeedDialView` 인스펙터에서 조절한다. 배속이 바뀔 때 `sfx_speed_dial`이 나고 빠를수록 음이 높다. 바늘은 각도마다 그린 55장짜리 시트이고 `Tools/Art/speed-button.mjs`로 다시 만든다.
- 두 버튼에 마우스를 올리면 하는 일과 지금 상태를 말풍선 하나로 보인다(`RollOptionTooltipPresenter`). 누르거나 단축키로 바꾸면 글도 따라 바뀐다.

## 오디오
- 구조: `Effects/Audio/AudioManager`가 모든 재생과 사용자 볼륨의 입구다. LoginScene 루트에 하나 있고(`SingletonBehaviour`, `DontDestroyOnLoad`) 씬이 바뀌어도 남는다.
  - 효과음: `SfxVoicePool`이 미리 만든 AudioSource를 돌려 쓴다. 전체 최대 동시 재생 수는 AudioManager 인스펙터 `_maxSfxVoices`(기본 16). 넘치면 가장 오래된 소리를 끊는다.
    - 재생 순간의 세기·음높이는 `PlaySfx(sfx, SfxShape)`로 얹는다. 값은 코드가 아니라 SO가 정한다: 이어지는 소리의 음 상승은 `PitchLadderData`(`pitch_ladder_*`), 세기(0~1)에 따른 볼륨·음높이는 `SfxIntensityData`(`sfx_intensity_*`).
    - 주사위 수백 개가 한꺼번에 내는 소리는 `SfxData`의 동시 재생 제한과 최소 간격으로 줄인다. 쉴 새 없이 몰려 서로를 끊는 소리(엔딩 폭죽)는 `_minHeardSeconds`로 최소한 울릴 시간을 지킨다.
    - 피치를 `SfxShape.AtPitch`로 직접 정하면 SO의 랜덤 피치는 쓰지 않는다.
    - 이어지는 소리는 `SfxLoopVoicePool`의 전용 자리(AudioManager 인스펙터 `_maxSfxLoops`, 기본 4)에서 나서 짧은 효과음에 밀려 끊기지 않는다. 한 번에 하나면 `ISfxLoopPlayer`(흔들기, 불), 여러 개를 따로 다루려면 `ISfxLoopVoicePlayer`(시작할 때 받은 `SfxLoopHandle`로만 바꾸고 멈춘다. 자리가 다른 소리에 넘어가면 옛 손잡이는 듣지 않는다).
    - 소리와 화면 맞추기: `SfxData`의 `_hitSeconds`(타격)는 클립 시작부터 핵심 소리까지의 시간이다. 시각이 정해진 연출은 `Sequence.InsertSfx(타격 시각, ...)`로 그만큼 먼저 재생하고, 언제 일어날지 모르는 순간(착지, 눈 공개, 덮개 열림)은 `PlaySfxFromHit`로 앞을 건너뛴다. 클립의 일부만 쓸 때는 `SfxSpan`(시작·줄이기 시작·끝), 연출을 건너뛰면 `StopSfx`(줄이는 시간을 정하려면 `StopSfx(sfx, 초)`).
    - 소리와 맞물리는 간격·음높이·화면 시각(777, 로딩 뒤 원 열림, 승급, 폭죽, 공짜 주사위, 아이템 교체, NEW, 보너스 줄의 드르릉 박자)은 `sfx_sync_timings.asset`(`SfxSyncTimings`) 한 곳에서 조절한다. 볼륨과 타격은 각 `SfxData`에 있다.
    - 개발용 메뉴 `DiceTower > SFX 테스트`(`App/Editor/SfxTestWindow`): Play 모드에서 하나씩·이어서 듣고 값을 바로 고친다. Editor 폴더라 빌드에 들어가지 않는다.
  - 게임 화면 효과음은 `UI/Audio`의 Presenter가 이벤트를 듣고 낸다: `RollSfxPresenter`(흔들기·던지기·착지·눈 공개), `RollScoreSfxPresenter`(주사위가 SUM에 쌓일 때는 틱 `sfx_pip_collect`가 첫 주사위에서 마지막 주사위까지 점점 크고 높아지고(`sfx_intensity_pip_collect`), 전광판 밑에 보너스 줄이 붙을 때는 `sfx_bonus_hit`가 반음씩, 최대 +12까지 올라가고, 다음 줄이 오기 전에 들어가는 박까지만(최대 세 박) 들린다. 마지막 줄은 세 박을 다 때리고 넷째 박 자리에 확인음, 다음 굴림에 처음으로. 족보 줄에는 `sfx_combo_line`, 배수 줄(xN)에는 띠링 한 음인 `sfx_score_rise`를 도-미-솔-도-미로 올려 가며 이어 치고(음과 간격은 `sfx_sync_timings`의 Score Bonus), 평소 최종 점수에는 `sfx_score_jump`가 겹친다), `PurchaseSfxPresenter`(골드가 줄면 구매음), `ButtonSfxPresenter`(씬의 모든 버튼·토글 클릭음, 새 버튼도 자동. `ConfirmButton`을 붙인 카드 선택·확정 버튼은 확인음 `sfx_gauge_good`, `UnaffordablePress`를 붙인 구매 버튼은 골드가 모자랄 때 오류음), `MilestoneSfxPresenter`(`MilestoneBeltView`의 연출 순서대로: 이전 보상이 연기로 사라짐 `sfx_chest_vanish`, 빛이 날아감 `sfx_milestone_energy`, 상자 덜컹 `sfx_milestone_charge`, 벨트 `sfx_belt_move`(벨트가 멈추면 끊음), 뚜껑이 들리는 순간 `sfx_chest_open`, 다 열리면 `sfx_milestone`, 코인 착지 `sfx_milestone_coin`), `AugmentSfxPresenter`(선택창 열림·선택), `AugmentGlassSfxPresenter`(증강 술잔. `ILiquorEvents`·`IAugmentIceEvents`가 알리는 순간에 차오름 `sfx_glass_pour`, 가득 참 `sfx_glass_full`, 빠짐 `sfx_glass_drain`, 얼음이 술에 닿음 `sfx_ice_drop`, 바닥에 닿음 `sfx_ice_clink`, 중첩 `sfx_ice_stack`(음은 `pitch_ladder_ice_stack`). 저장된 술과 얼음을 되살릴 때는 소리를 내지 않는다), `ItemSfxPresenter`(선물 상자 입장·개봉, 개봉 직후 빛나는 소리 `sfx_gift_shine`(늦추는 시간은 `sfx_sync_timings`의 선물 상자), 획득 카드, 아이템 발동. 배율 8 이상은 큰 발동음), `EndingSfxPresenter`(JACKPOT), `HatchSfxPresenter`(골드 패널 밑 덮개 열림, 주사위 떨어짐, 공짜 주사위가 쏟아지는 소리. 통 뚜껑, 스윙, 던진 통이 내려앉는 소리는 `TubLidView`·`TubShakeEffects`가 직접 낸다), `ExplosiveSfxPresenter`(EXPLOSIVE가 옆 주사위 눈을 올릴 때 `sfx_explosive_burst`, 한 굴림에서 이어 터질수록 두 반음씩 상승). 로그인 화면은 `LoginSfxPresenter`(글자 치기·지우기, 오류 번호 공개).
    - 로딩 화면 연출 4종은 미리 그린 그림을 초당 20장으로 넘기는 것이라, 소리의 시점을 그림의 장 번호로 적는다(`sfx_loading_show_*.asset`, `LoadingShowSfxData`: 장 번호·피치 증가·루프 구간·LOADING 글자 소리). `LoadingShowView`가 그림을 바꾼 프레임에 알리면 `LoadingSfxPresenter`가 낸다(되풀이할 때 볼륨 배율, 늦은 소리 허용 장 수, 도중에 끝날 때 페이드는 LoadingScene의 `LoadingScreen` 인스펙터). 그림 시트를 다시 만들면(`Tools/Art/loading`) 장 번호도 함께 고친다. 클립은 LoginScene의 `LoadingSfxPreloader`가 미리 풀어 둔다. 씬을 읽는 동안에는 화면이 끊겨 연출과 소리가 건너뛰어지므로, `MainSceneTransition`이 검은 화면에서 프레임이 매끄러워지면 브라운관을 켜고(`CrtScreenView`), 다 켜진 뒤 게임 씬을 읽기 시작하고, 다시 매끄러워지면 연출을 첫 장부터 넘긴다. ROLL 슬롯머신과 같은 녹음을 쓰는 5종은 볼륨을 따로 정하려고 `sfx_loading_*`로 나눴다.
    - 주사위 패널(`UI/Hud/DiceBoard`)의 점수판 소리는 `DiceScoreboardView`가 직접 낸다(카드가 넘어갈 때마다 `sfx_board_flip`, 음은 `pitch_ladder_score`. 판이 튕길 때 `sfx_board_bounce`, 많이 살수록 크고 낮다(`sfx_intensity_board_bounce`)). 전시대에 주사위가 들어오는 소리 `sfx_stand_arrive`는 `DiceShowcaseView`가 흔한 종류부터 차례로 내고, 세기는 전시대 연출과 같은 값을 쓴다(`sfx_intensity_stand_arrive`). 한꺼번에 들어온 개수별 연출 세기는 `Assets/07.Datas/DiceBoard/dice_arrival_tiers.asset`, 희귀도별 전시대 화려함은 `dice_stand_looks.asset`에서 정한다. 전시대에 마우스를 올리면 바로 아래에 `DiceTooltipView`가 이름·희귀도·능력(`DiceTable`의 `Description`)을 보인다(이름·설명 말풍선은 `UI/Common/Tooltip`의 `NamedTooltipView`를 상속한다. 튕김과 글자 일렁임은 여기서 낸다). 희귀도별 글자 재질(빛, CRT, 스치는 빛, Legendary는 무지개)과 튀고 일렁이는 세기는 `07.Datas/DiceBoard/dice_tooltip_looks.asset`에서 정한다. 그림은 `Tools/Art/dice-board.mjs`로 다시 만든다(윤곽선 없이 패널의 펠트·나무·황동 색으로 그린다).
    - 게이지 등급 소리는 `ShakeGradeEffects`의 등급별 `_sfx`에서 정한다. 가장 큰 타격(게이지 PERFECT, 목표 점수 돌파)은 `IPerfectHit`(`PerfectHitEffects`) 하나가 소리·BGM 낮춤·히트스톱·흔들림·플래시를 같은 프레임에 낸다.
    - 흔들기 게이지 소리는 `GaugeSfx`(`UI/Hud/Gauge`)가 낸다: 칸이 바뀔 때 `sfx_slot_stop`(볼륨 0.3), 약함 `sfx_gauge_weak`, PERFECT `sfx_dart_hit` 뒤 전구가 켜질 때 `sfx_wheel_light_up`, TOO HARD `sfx_gauge_too_hard`(튕기는 소리까지 들어 있어 첫 충돌에 한 번만 내고, 바늘이 튕기는 시각 `GaugeResultEffects`의 `_bounceContactSeconds`를 클립에 맞춘다. 클립을 바꾸면 함께 고친다).
    - JACKPOT 전광판 소리는 `JackpotBoardSfx`(`UI/Hud/Jackpot`)가 낸다: NEW BEST! `sfx_new_best`, 새 전구마다 피치가 0.04씩 최대 1.6까지 오르는 `sfx_bulb_on`, 테두리가 빨갛게 바뀔 때 `sfx_board_hot`. 저장된 기록을 불러올 때는 소리를 내지 않는다.
    - ROLL 버튼 슬롯머신 소리는 `SlotSfx`(`UI/Hud/Slot`)가 낸다: 누르는 순간 레버 `sfx_slot_lever`, 도는 동안 게이지만큼 빨라지고 음이 오르는 틱 `sfx_slot_tick`, 릴이 하나씩 설 때 두 반음씩 오르는 `sfx_slot_stop`, 다 멈추면 등급 단계(`RollSlotPresenter`의 `_tiers`)의 `_payoutSfx`(GOOD `sfx_wheel_win`, PERFECT `sfx_slot_jackpot`), PERFECT에서 글자 물결이 다시 지나갈 때마다 음이 오르는 `sfx_wheel_light_up`. 빨라지는 속도가 게이지를 따라야 하고 덜그럭 루프가 루프 자리를 쓰고 있어서, 릴 도는 소리는 루프가 아니라 휠 소리에서 잘라 낸 딱 소리 세 개를 틱으로 잇는다. 게이지 GOOD·PERFECT 소리는 이 위에 그대로 겹친다.
    - 희귀도 소리(Uncommon~Legendary)는 `RarityRevealEffects`의 희귀도별 `_sfx`에서 정한다.
    - 움직임과 한 몸인 소리는 그 연출이 직접 낸다: 로그인 시퀀스(`LoginCinematicView`의 연기·통 흔들기 루프, `DiceCupView`), 로딩 화면의 브라운관이 켜지고 꺼짐(`CrtScreenView`: `sfx_crt_on`, `sfx_crt_off`), 로딩이 끝나고 게임 화면이 원으로 열림(`SceneOpeningView`: 다 열리는 순간이 `sfx_scene_open`의 타격), 승급(`RankUpEffects`·`RankUpCascade`), LUCKY SIX(`LuckySixEffects`: 6이 이어 나올수록 음이 오르는 `sfx_lucky_six`, 다시 튀는 `sfx_lucky_six_toss`), 폭죽(`FireworkLauncher`), 전광판 불(`ScoreFireEffects`: 붙는 소리 `sfx_fire_ignite`, 타는 동안 `sfx_fire_loop`, 점수가 더 뛸 때 `sfx_fire_flare`(세기는 `sfx_intensity_fire`), 정산이 시작되면 `sfx_fire_out`), 아이템 교체·버리기(`ItemSwapEffects`), 도감 NEW 도장(`ItemNewStampEffects`), 구매 수량 올리기(`QuantityRaiseEffects`: 한 번에 올린 개수 단계(1 / 10 / 30개 이상)마다 도미노 흔들림·조각과 `sfx_quantity_rattle`의 볼륨·음높이·횟수를 인스펙터 `_tiers`에서 정한다).
  - 배경음: `BgmChannel`이 이전 곡 페이드 아웃 → 새 곡 페이드 인을 맡는다. 실제 시간으로 흘러서 히트스톱(timeScale 0) 중에도 진행된다.
    - `BgmData`에 인트로 클립이 있으면 인트로를 한 번 재생하고 루프 클립으로 끊김 없이 넘어간다(`PlayScheduled`). `PlayBgmLoop`는 인트로를 건너뛴다.
    - 곡은 재생할 때만 메모리에 올리고 끝나면 내린다(4분 곡 하나가 풀면 약 100MB). BGM 클립은 Preload Audio Data를 끈다.
    - WebGL용 AAC는 클립 맨 앞 약 10ms가 비고 끝이 1024샘플 단위로 채워진다. 그래서 루프 클립은 끝에 앞부분 20ms를 겹쳐 넣고(`BgmData`의 `_loopOverlapSeconds`), 길이를 44.1kHz 1024샘플의 배수로 만든다. WebGL에서는 `BgmWebAudio.jslib`가 겹친 만큼 앞을 건너뛰고 돈다.
  - 물속 효과: 설정 창이 열려 있는 동안 `IBgmMuffler`로 배경음에만 저역 필터와 볼륨 감소를 건다. 값은 AudioManager 인스펙터 `_bgmMuffleSettings`. WebGL은 Unity 오디오 필터·믹서 효과가 동작하지 않아서 `Assets/Plugins/WebGL/BgmWebAudio.jslib`가 Web Audio 필터를 끼운다(8초 이상인 소리를 배경음으로 본다).
  - 타격음 순간에는 `IBgmDucker`로 배경음을 잠깐 낮춘다(기본 6dB, 0.2초). 값은 AudioManager 인스펙터 `_bgmDuckSettings`.
  - 곡 전환: 로그인~로딩은 `bgm_title`(`GameBootstrapper`, 로딩 화면이 끝나기 전에 `MainSceneTransition`이 페이드 아웃), 게임은 `bgm_main`, 엔딩은 `bgm_ending`, KEEP ROLLING 뒤는 `bgm_main` 루프(`UI/Audio/GameSceneBgmPresenter`).
  - 믹서: `Assets/06.Audio/GameAudioMixer.mixer`. Master 아래 BGM·SFX 그룹, 노출 파라미터 `MasterVolume` / `BGMVolume` / `SFXVolume`. 모든 AudioSource는 BGM 또는 SFX 그룹으로 출력한다.
- **모든 사운드는 AudioManager로 재생한다.** 게임 코드에서 AudioSource를 직접 만들거나 `AudioSource.PlayClipAtPoint`를 쓰지 않는다. 쓰는 쪽은 `ISfxPlayer` / `ISfxLoopPlayer` / `IBgmPlayer` / `IBgmMuffler` / `IBgmDucker`(Common), 볼륨은 `IAudioVolume`(Core)을 Construct로 주입받는다. `AudioManager.Instance`를 직접 잡지 않는다.
- **새 사운드는 SO 에셋으로 추가한다** (`SfxData`, `BgmData`, 메뉴 Create > DiceTower > Audio). 사용하는 쪽은 `[SerializeField] private SfxData _itemGetSfx;`처럼 SO를 참조한다. 문자열 이름이나 `Resources.Load`로 찾지 않는다.
- 볼륨, 피치, 동시 재생 개수, 페이드 값은 코드가 아니라 SO나 AudioManager 인스펙터에서 조절한다. SO의 토글이 꺼진 세부 값은 인스펙터에서 비활성화된다(`ToggledBy` 속성).
- 사용자 볼륨은 믹서 파라미터(dB = `Log10(max(v, 0.0001)) × 20`, 0은 -80dB)로, 페이드는 AudioSource 볼륨으로 처리한다. 둘을 섞지 않는다. 사용자 볼륨 저장(PlayerPrefs)은 `Outgame/Settings`가 맡는다.
- 에셋 위치와 이름: SFX SO는 `Assets/06.Audio/Sfx/`, BGM SO는 `Assets/06.Audio/Bgm/`, 클립 파일은 각 폴더의 `Clips/`. 에셋 이름은 노션 15-1 사운드 ID 그대로(소문자 스네이크, 예: `sfx_ui_click`, `bgm_main`).
- 새 SFX 추가 순서: (1) 클립을 `Assets/06.Audio/Sfx/Clips/`에 넣는다 → (2) `Sfx/`에서 Create > DiceTower > Audio > SFX, 이름을 사운드 ID로 → (3) 클립·볼륨·랜덤 볼륨/피치·동시 재생 제한 설정 → (4) 재생할 View/연출에 `[SerializeField] SfxData` 필드를 두고 씬에서 연결, `ISfxPlayer`는 조립 지점에서 주입.
  - 예: `_sfxPlayer.PlaySfx(_itemGetSfx);`
- 새 BGM 추가 순서: 같은 방식으로 `Bgm/`에 Create > DiceTower > Audio > BGM, 루프·페이드 인/아웃 설정 → `IBgmPlayer`로 재생.
  - 예: `_bgmPlayer.PlayBgm(_mainBgm);` (같은 곡을 다시 요청하면 처음부터 재시작하지 않는다), 정지는 `_bgmPlayer.StopBgm();`
- SO나 클립이 비어 있으면 예외 없이 경고 로그만 남기고 재생하지 않는다. WebGL은 첫 입력 이후에만 소리가 나므로 `BgmChannel`은 브라우저가 소리를 허용할 때까지 기다렸다가 인트로부터 시작한다.

## 아이템·증강 아이콘
- 아이콘 그림은 16×16 PNG 한 장이다. 아이템은 `04.Sprites/Items`(이름 = ItemTable의 `Icon`), 증강은 `04.Sprites/Augments`(이름 = 증강 Id, `Tools/Art/augment-icons.mjs`로 생성). 이름으로 찾는 일은 `IconLibrary`를 상속한 `ItemIconLibrary`·`AugmentIconLibrary`가 맡는다.
- 움직임과 빛은 아이콘 Image에 붙은 `LivingIconView`(`UI/Common/Icon`)와 `PixelIcon` 셰이더가 낸다. 가진 것은 `Wake`, 없는 것은 `Sleep`, 발동·획득·마우스 올림은 `Flare`. Transform은 칸 튐·카드 뒤집기가 쓰므로 메시만 움직인다.
- 아이콘별 움직임·빛 색·반짝임 간격은 `07.Datas/IconLooks/icon_looks.asset`, 움직임 자체는 `icon_motion_*.asset`(곡선)에서 조절한다. 새 아이콘은 라이브러리와 `icon_looks`에 한 줄씩 더한다. `icon_looks`에 없으면 멈춘 그림으로 보인다.
- 증강 아이콘의 빛 색은 연출 글자 팔레트 8색을 하나씩 쓰고, 재질은 `AugmentIconCrt.mat`(가로줄, 색 번짐, 훑는 띠)이다. 와인·틸처럼 어두운 색도 밝게 빛나게 하는 정도는 이 재질의 Light Evenness에서 정한다. 아이템 아이콘은 CRT가 없는 `PixelIcon.mat`을 쓴다.

## 골드 간판(TOTAL GOLD / THIS ROLL)
- 두 패널은 전구를 두른 카지노 간판이다. 그림은 `Tools/Art/marquee-sign.mjs`로 만들어 `04.Sprites/UI/Marquee`에 둔다(네온이 아니라 나무 틀과 백열전구 색). 테두리를 도는 불빛은 `MarqueeLight.mat`(`PixelButtonLight` 셰이더), 글자의 은은한 빛은 `ANISFontPack12 SDF - Marquee Glow.mat`에서 조절한다.
- 간판 전체의 움직임은 `MarqueeSignView`(`UI/Hud`) 한 곳이 낸다: 골드가 들어오거나 점수가 뛰면 `Pop(세기)`(튕김, 기울기, 전구가 한꺼번에 켜짐), 골드를 쓰거나 새로 굴리면 `Dip()`(눌림). 크기를 따로 바꾸지 않는다.
- 숫자의 빛과 약한 브라운관 느낌(가로줄, 색 번짐, 떨림)은 `NeonGlowText` 셰이더의 CRT 값으로 낸다. 재질은 `ANISFontPack12 SDF - Marquee Gold Number`(총 골드), `Marquee Roll Number`(이번 굴림), `Marquee Hot Number`(불이 붙었을 때).
- 불이 붙었을 때 간판이 비치는 정도는 `PixelFire.mat`의 Panel Cover에서 정한다.

## 흔들기 게이지(잭팟 룰렛)
- 간판 룰렛 자리에 겹쳐 뜨는 `HudCanvas/JackpotGauge`(`UI/Hud/Gauge`)다. 칸 각도는 `BalanceTable`의 등급 기준으로 정하고 밝힐 칸은 `ShakeGradeCalculator`에 묻는다. 등장·퇴장은 `GaugeShowMotion`, 등급별 결과 연출은 `GaugeResultEffects`, 등급별 글자와 색은 `JackpotGaugeView` 인스펙터에서 조절한다.
- 그림은 `Tools/Art/jackpot-gauge.mjs`, PERFECT에서 번쩍이는 간판 글자 빛은 `Tools/Art/sign-glow.mjs`로 다시 만든다. 예전 막대 게이지(`ShakeGaugeView`, 씬의 꺼진 `ShakeGauge`)는 쓰지 않는다.

## JACKPOT 전광판
- THIS ROLL 밑의 `HudCanvas/JackpotBoard`(`UI/Hud/Jackpot`)가 목표와 최고 기록을 전구 줄로 보여 준다. 전구 수와 켜진 수는 `EconomyCalculator.CalculatePowerOfTen`으로 구하고, 목표와 기록은 `RecordGoalManager`에서 읽는다. NEW BEST! 시간과 빨간 테두리로 바뀌는 전구 수는 `JackpotBoardView`, 켜지는 간격과 흐르는 빠르기는 `JackpotBulbRowView` 인스펙터에서 조절한다.
- 통과 주사위를 가리지 않게 중첩 캔버스(`TowerBack` 3)로 통 뒷유리 앞, 주사위 뒤에 그린다. 그림은 컵받침과 함께 `Tools/Art/jackpot-board.mjs`로 다시 만든다.
- 굴림 수(ROLLS)와 누적 획득(EARNED)은 설정 창의 `RollStatsView`가 보여 준다.

## 말풍선
- 강화·마일스톤·술잔 말풍선의 글자 재질과 움직임은 `07.Datas/TooltipLooks/tooltip_look_panel.asset`에서 정한다. 자리가 정해진 말풍선은 `PointedTooltipView`, 마우스 감지는 투명한 Image에 붙인 `HoverArea`를 쓴다.
- 마일스톤 상자 둘은 배달마다 역할을 바꾸므로, 벨트의 왼쪽(현재 배수)·오른쪽(다음 배수) 자리에서 마우스를 받는다(`MilestoneTooltipPresenter`). 술잔은 얼음 뒤에서 받아 번 골드와 다음 증강 기준을 보인다(`AugmentGoldTooltipPresenter`). 떠 있는 증강에 올리면 효과, 고른 횟수, 쌓인 지금 효과를 보인다(`AugmentTooltipPresenter`. 설명 줄 수에 맞춰 위로 늘어난다).
- 주사위 패널 점수판에 마우스를 올리면 보유 수, 다음 마일스톤까지 남은 수, 최대 수를 한 번에 보인다(`DiceCountTooltipPresenter`). 수량 버튼(줄이기, 늘리기, RESET, +10, MAX)은 얼마씩 바뀌는지 보이고, 구매·승급 패널이 말풍선 하나를 같이 쓴다(`QuantityTooltipPresenter`). 수량 숫자(도미노)에 올리면 지금 고른 주사위 수를 보이고, 수량이 바뀌면 따라 바뀐다(`SelectedQuantityTooltipPresenter`).

## 점수판 숫자
- 숫자 카드 그림(`Tools/Art/dice-board.mjs`)의 숫자는 흰색·회색이고, 색·빛·CRT는 `BoardCard` 셰이더가 자리별 머티리얼(`BoardOwned`, `BoardRemaining`, `BoardCapacity`)로 입힌다. 가운데 숫자는 어두운 보라라서 밝은 보랏빛을 뒤에 깔아 읽히게 한다.
- 평소의 물결은 `CardWaveView`가 카드 높이만 움직인다. 크기와 기울기는 넘김·튕김(`FlipCardView`)이 쓴다.
- 카드 면은 반투명한 어두운 갈색(`#1C0B0B`)이다. 카드를 매단 스프링(`CardSpringView`, `BoardSpring` 셰이더)은 카드의 높이·크기·기울기를 따라 늘고 흔들린다. 숫자를 가리지 않게 카드보다 뒤에 그리고, 카드 위쪽을 옅게 해서 비치게 한다.

## 증강 술잔(게이지)
- 왼쪽 패널의 증강 게이지는 위스키 잔이다(`UI/Augment/Glass`). `AugmentGlassView`가 게이지를 술의 높이로 바꾸고(차오름, 가득 참 → 바닥으로 빠짐), `AugmentIceBoxView`가 보유 증강을 `AugmentIceView`로 띄운다. 얼음은 `ILiquorSurface`로만 수면을 읽고 출렁임을 일으킨다.
- 잔 안쪽 모양은 `09.Materials/WhiskyLiquor.mat` 값 하나로 셰이더와 `GlassShape`가 같이 쓴다. 잔 그림(`Tools/Art/augment-glass.mjs`)을 바꾸면 이 값도 맞춘다. 수면 식은 셰이더의 `surface`와 `LiquorPose.SurfaceAt`이 같아야 한다.
- 술잔 아래 좌표와 크기는 모두 술잔 그림의 픽셀 단위다(`Glass` 오브젝트가 3배 확대). 출렁임·시간·물방울은 `AugmentGlassView`, 떠 있는 느낌은 `AugmentIce` 프리팹 인스펙터에서 조절한다.

## 증강 카드(선택창)
- 선택창은 `AugmentHandView`(`UI/Augment`)가 나눠 주기 → 고르기 → 받기 순서로 움직인다. 고르는 단계가 아니면 입력을 받지 않고, 받는 연출이 끝난 뒤에 `AugmentChoiceView`가 증강을 더한다. 연출은 모두 배속·일시정지와 무관한 실제 시간이다.
- 카드 한 장은 역할별로 나뉜다(`UI/Augment/Card`): 제자리 자세 `CardPoseMotion`, 자리를 오가는 움직임 `CardTravelMotion`, 빛 `CardFaceLight`(머티리얼 복사본은 여기서만 만든다), 원근 기울임 `CardTiltMesh`, 앞뒷면과 그림 속 움직임 `AugmentCardFaceView`. 시간·각도·크기는 `07.Datas/AugmentCards/augment_card_feel.asset`에서 조절한다.
- 증강 Id와 카드 그림·강조 단어·이름 색은 `augment_card_arts.asset`에서 잇는다. 여기에 없는 증강은 예전 아이콘 카드로 보인다.
- 그림(카드 8장, 16장짜리 동작 시트, 뒷면, NEW! 딱지, 받기 버튼)은 `Tools/Art/augment-cards.mjs`로 다시 만든다. 시트는 96×136 격자로 자른다.
- 소리: 내려앉을 때 `sfx_card_deal`, 뒤집힐 때 `sfx_card_flip`(점수판 넘김과 같은 녹음), 열림과 받기는 기존 `AugmentSfxPresenter`.

## 아이템 뽑기 연출(획득 카드)
- 선물 상자를 연 굴림이 끝나면 `LootShowView`(`UI/Item/Loot`)가 상자 낙하 → 덜컹 → 뚜껑 터짐(빛줄기·코인) → 아이템 릴 정지 → 카드 순서로 약 1.3초 보여 준다. 화면을 누르면 바로 카드로 넘어가고, 배속·일시정지와 무관한 실제 시간이다.
- 역할: 상자 `LootChestView`, 빛줄기와 릴 `LootReelView`(하나면 가운데, 둘이면 양쪽이 당첨), 코인 `LootCoinFountain`(미리 놓은 72개를 돌려 쓴다), 테두리 전구 `LootLampsView`. 릴은 카드 아이콘 자리에서 멈추고 카드가 이어받으므로 카드 배치를 바꿔도 따로 맞출 것이 없다. 카드 선택은 그대로 `ItemRewardView`가 맡는다.
- 시각과 틱 음 상승은 `sfx_sync_timings`의 Item Draw, 코인 수·번쩍임·흔들림은 `LootShowView` 인스펙터, 빛줄기의 줄무늬와 CRT 세기는 `09.Materials/LootBeam.mat`에서 조절한다. 그림은 `Tools/Art/loot-show.mjs`로 다시 만든다.
- 소리: 낙하 `sfx_gift_enter`, 덜컹 `sfx_milestone_charge`, 터짐 `sfx_chest_open`, 코인 `sfx_coin`, 릴 틱 `sfx_slot_tick`, 둘 중 먼저 멈춘 릴 `sfx_slot_stop`, 당첨 `sfx_slot_jackpot` 뒤에 기존 `sfx_item_get`과 NEW 도장.

## 카지노 창(도감·설정·GAME CLEAR)과 아이템 칸
- 세 창은 전구를 두른 같은 틀을 쓴다. 틀은 `Tools/Art/casino-cabinet.mjs`(획득 창과 공용), 나머지 그림은 `Tools/Art/casino-popups.mjs`로 다시 만들어 `04.Sprites/UI/CasinoPopup`에 둔다.
- 열고 닫는 움직임은 `PopupMotionView`(`UI/Common/Motion`)가 낸다. `PopupToggle.IsOpen`은 닫는 순간 바로 false가 되고, 화면은 퇴장이 끝난 뒤 꺼진다.
- 도감(`UI/Item/Codex`): 열 때마다 `CodexDealView`가 카드를 나눠 주고, 찾은 아이템만 앞면으로 뒤집힌다. 못 찾은 아이템은 뒷면으로 남는다. 찾은 수는 `CodexBulbRowView`의 전구가 보인다.
- 설정: 볼륨은 칩이 구르는 LED 줄(`VolumeChipView`)이고 한 칸을 넘을 때마다 틱이 난다(음 높이는 `SettingsView` 인스펙터). 음소거는 `MuteSwitchView`.
- GAME CLEAR: `ClearStatsView`가 통계를 한 줄씩 올리고, 마지막 줄 뒤에 코인과 KEEP ROLLING 버튼을 낸다.
- 아이템 칸의 후광과 훑는 빛은 `ItemSlotDecorView`, 도감 버튼의 책장은 `CodexBookView`가 낸다.
- 소리: 창이 열리고 닫힘 `sfx_popup_open`·`sfx_popup_close`(`PopupMotionView`가 직접 낸다. 새 창은 `GameSceneComposer`의 `_popupMotions`에 넣는다), 도감 카드 깔기 `sfx_card_spread`, 음소거 `sfx_mute_switch`(`ButtonSfxPresenter`의 `_silentToggles`로 클릭음을 뺀다). 나머지는 기존 효과음을 다시 쓴다(`sfx_card_flip`, `sfx_slot_tick`, `sfx_score_rise`, `sfx_slot_jackpot`).

## 화면 CRT
- 게임 화면 전체의 약한 가로줄·가장자리 색 번짐·번지는 빛은 `09.Materials/ScreenCrt.mat`에서 조절한다(휘어짐 기본 0). `Settings/Renderer2D_Crt.asset`의 Full Screen Pass가 그리고, GameScene의 Main Camera만 이 렌더러(1번)를 쓴다. 로그인·로딩 화면에는 걸리지 않는다.

## 주사위 셰이더
- 통 안 주사위와 전시대 주사위는 `PixelDice` 셰이더(CRT 주사선, RGB 번짐, 네온 가장자리)로 그린다. 희귀도별 재질과 후광 세기는 `07.Datas/DiceLooks/dice_glows.asset`, 전시대 재질은 `dice_stand_looks.asset`에서 고른다. 효과 세기는 `DiceCrt`·`DicePrism` 머티리얼에서 조절한다.
- Legendary(GENESIS)는 `DicePrism` 재질이라 테이블의 `Color` 대신 무지갯빛으로 칠한다. 셰이더를 못 쓰는 폭죽은 `PrismPalette`에서 색을 뽑는다.
- 통 안 주사위의 움직임은 `DiceTubRenderer`가 그릴 때만 얹는다(물리와 눈은 그대로다). 부딪히면 젤리처럼 눌렸다 출렁이고(`DiceJellyMotion`), 굴리지 않을 때는 왼쪽에서 오른쪽으로 물결이 지나간다(`DiceIdleWave`). 세기와 간격은 `DiceTubRenderer` 인스펙터에서 조절한다.

## 폭죽과 클리어 마무리
- 폭죽은 미리 그린 그림(`Tools/Art/fireworks.mjs` → `04.Sprites/Effects/Fireworks`)을 넘겨 그린다. 그림에는 밝기와 둘째 색의 섞임만 들어 있고 색은 `PixelFirework` 셰이더가 입힌다. 모양별 장 수·속도는 `07.Datas/Fireworks/firework_style_*`, 색은 `firework_palette`에서 정한다.
- 크기(`FireworkSize`: Small, Big, Giant)마다 쓰는 모양, 흔들림, 번쩍임, 줌, 기울임, 히트스톱, 볼륨은 `FireworkBurstSpawner` 인스펙터의 `_tiers`에서 정한다. 도감 완성과 NEW RECORD 축하(`BannerFireworkCelebration`)도 같은 폭죽을 쓴다.
- 엔딩 순서: 주사위가 층별로 터짐(`EndingFireworks`) → 암전, 거대 폭죽, 16연발, 거대 폭죽 3발(`EndingFinale`) → 다 사그라든 뒤 통계 패널. 패널 뒤와 KEEP ROLLING 뒤에는 폭죽을 쏘지 않는다. `EndingFinale`의 `_giantRiseSeconds`는 Giant 단계의 로켓 상승 시간과 같아야 배너와 폭발이 맞는다.
- 엔딩 동안 숨길 HUD와 열리지 않게 잠글 창(설정, 도감)은 `EndingHudHider` 인스펙터에 넣는다.
- 소리: 암전 `sfx_lights_out`, 거대 로켓 `sfx_finale_rise`(끊기는 때가 폭발 순간에 오게 `EndingFinale`이 예약하고, 길이는 `_giantRisePitch`로 맞춘다), 거대 폭죽 `sfx_firework_giant`(Giant 단계의 `_ownBurstSfx`. 비운 단계는 공통 `sfx_firework_burst`).
- 카메라 줌과 기울임은 `CameraKickView`(`ICameraKick`) 한 곳에서만 바꾼다. 흔들려도 화면 끝이 드러나지 않게 GameScene Main Camera의 배경색을 배경 그림 가장자리 색에 맞춰 두었다.

## 연출 글자
- 배너, 게이지 등급, 떠오르는 글자, 보너스 줄, GIFT!, NEW!, JACKPOT, GAME CLEAR 같은 연출 글자는 글자 면은 본 화이트(`#F0E6CB`), 빛은 글자 색(vertex color)으로 그린다. 색은 팔레트(와인 `#65021E`, 마젠타 `#6E0752`, 빨강 `#8C272B`, 골드 `#BC9549`, 브론즈 `#A38052`, 틸 `#0A4C51`, 카키 `#C1BD8F`)에서 고른다. 골드 간판의 숫자는 따로 정한다.
- 재질은 `PressStart2P SDF - Effect Glow`, `ANISFontPack12 SDF - Effect Glow`, 통 안에서 떠오르는 글자는 `PressStart2P SDF - Glow`이고, 빛과 CRT 세기도 여기서 조절한다(`NeonGlowText` 셰이더).
- 희귀도별 글자 색은 `07.Datas/DiceLooks/rarity_text_colors.asset`, 족보 단계 색은 `ComboTable`에서 정한다. 튀고 출렁이는 움직임은 `TextPopMotion`(`UI/Common/Motion`)을 붙인다.
- 가운데 큰 배너(`HudCanvas/ScreenBanner`)는 중첩 캔버스(`FX` 20)로 떠오르는 점수 글자(`FX` 10)와 폭죽보다 앞에 그린다. 팝업(`Popup`)보다는 뒤다.
- 버튼에 적힌 글자(구매·승급, 설정, 도감, AUTO, SPEED, 배속)는 `ANISFontPack12 SDF - Button Glow`·`NeoDunggeunmo SDF - Button Glow`(약한 골드 빛과 CRT)를 쓰고, `TextSwayView`로 약하게 일렁인다. 화면 CRT가 한 번 더 겹치므로 작은 글자의 색 번짐은 낮게 둔다. 켜진 글자는 본 화이트, 꺼진 글자는 밝은 브론즈(`#B8935C`)다.

## 작업 방식
- 큰 변경 전에는 접근 방식을 3~5줄로 먼저 설명하고 시작한다.
- 한 번에 한 기능. 파일 여러 개를 건드리면 어떤 파일을 왜 바꾸는지 먼저 말한다.
- 새 패키지/플러그인 추가는 먼저 물어본다.
- 씬/프리팹은 Unity MCP(에디터)로 수정하는 것을 우선한다. 에디터가 연결되지 않았으면 YAML을 직접 편집해도 되지만, 그 씬이 에디터에 열려 있지 않은지 먼저 확인하고 바꾼 내용을 알린다. 기존 `.meta`의 guid는 바꾸지 않는다.
- Claude는 Unity 컴파일을 직접 확인할 수 없다. 코드를 쓴 뒤 컴파일 에러가 날 만한 지점(using, 네임스페이스, asmdef 참조)을 짚어 준다.
- 주석은 "코딩 컨벤션 > 설계 원칙"을 따른다. 한국어로 작성 가능.
- **기능 구현 전**: 이번 작업에 필요한 공통 베이스 클래스·인터페이스 목록(이름, 역할, 위치)을 5줄 안팎으로 먼저 제안하고, 사용자 확인 후 베이스 → 기능 순으로 구현한다. 구현 뒤 설계 원칙 위반(주석, 모호한 이름, 구체 클래스 직접 참조, 복사된 코드)을 스스로 점검해 보고한다.
- 문제를 해결했을 때는 노션 [DEVLOG](https://app.notion.com/p/568fd17a6b318358b13b8199d92098ee)에 **문제 → 원인 → 해결 → 결과** 순으로 짧게 추가할 것을 제안한다. (포트폴리오/면접용)

## 커밋 / 린트 (Husky.Net 훅이 강제함)
- **커밋 메시지**: `type(scope): 설명` 형식. type은 `asset | build | chore | ci | docs | feat | fix | perf | refactor | revert | style | test` 중 하나. scope는 선택, 파괴적 변경은 `type!:`. 설명은 한국어 가능.
  - 예: `feat(ingame): 공중 탭으로 눈금 보너스 추가`, `fix(outgame): 저장 중 중복 호출 방지`, `asset: 주사위 스프라이트 추가`
- **pre-commit**에서 `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`이 실행된다. 경고 이상이 남아 있으면 커밋이 막힌다.
  - 코드를 쓸 때 `Tools/Lint`의 규칙(.editorconfig/분석기)을 위반하지 않게 작성한다.
  - 자동 수정: `dotnet format Tools/Lint/Lint.csproj --severity warn`
- pre-commit은 `scripts/check-staged.sh`도 실행한다: 시크릿, `.meta` 짝, Core 레이어 의존, Network 밖 PlayFab 사용을 차단하고 `Instantiate/Destroy`는 경고한다. 의도한 경우 줄 끝에 `// allow-instantiate`.
- 커밋은 사용자가 요청할 때만 한다. 훅을 `--no-verify`로 우회하지 않는다.

## 코딩 컨벤션
`.editorconfig` + `dotnet format`이 **`Assets/02.Scripts/**/*.cs`** 에 대해 강제한다. (Unity 생성 코드/서드파티는 대상 아님)
- **들여쓰기**: 공백 4칸. 여는 중괄호는 항상 새 줄(Allman).
- **접근 제한자 명시** (IDE0040, warning): 인터페이스 멤버를 제외한 모든 타입/멤버에 `public`/`private` 등을 생략하지 않는다. Unity 메시지도 `private void Awake()`로 쓴다.
- **이름 규칙** (IDE1006, warning):
  - private 필드 → `_camelCase` (`[SerializeField] private` 포함)
  - private const → `PascalCase`
  - private static readonly → `PascalCase`
- 위 규칙에 없는 것은 프로젝트 관례: 네임스페이스 `Game.*`, public 멤버 PascalCase, 인터페이스 `I` 접두사, 비동기 메서드 `Async` 접미사, `async void` 금지, MonoBehaviour는 얇게(로직은 Core 서비스).
- 에디터가 새로 만드는 스크립트 템플릿은 `void Start()`처럼 접근 제한자가 없으므로 항상 `private`을 붙인다.
- **검증**: 코드를 쓰거나 고친 뒤 `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 실행한다. 실패하면 `dotnet format Tools/Lint/Lint.csproj --severity warn`으로 자동 수정하고, 이름 규칙처럼 자동 수정이 안 되는 항목은 직접 고친다.

```csharp
namespace Game.Core
{
    public class GoldService
    {
        private const int MaxDiceCount = 100;
        private static readonly string SaveKey = "SaveData";

        private readonly GameState _state;

        public GoldService(GameState state)
        {
            _state = state;
        }

        public double Gold
        {
            get { return _state.Gold; }
        }
    }
}
```

### 설계 원칙 (위 규칙·레이어 규칙과 충돌하면 위 규칙이 우선)
- **주석**: 기본은 쓰지 않는다. 코드만 읽어서 알 수 없는 "왜"(우회한 이유, 플랫폼 제약, 비직관적 선택, 테이블 값의 해석 공식)만 한두 줄로 쓴다. 무엇을 하는지 설명, 메서드 요약(`/// <summary>`), 구역 구분, 주석 처리된 죽은 코드는 금지. 주석이 필요하면 먼저 이름 변경이나 메서드 분리로 해결할 수 있는지 본다.
- **이름은 도메인 언어로**: 이름만 읽어도 기능이 판단되게 게임 용어(Dice, Roll, Gold, Combo, Upgrade 등)를 그대로 쓴다. 메서드는 동사 + 대상(`RollAllDice`, `CalculateComboBonus`, `PurchaseUpgrade`), bool은 `Is/Has/Can`으로 시작. `Manager/Helper/Util/Data/Info/Process/Handle`처럼 모호한 이름은 역할을 앞에 붙일 때만 쓴다(Outgame `03.Manager/*Manager`는 outgame.md 0절 규칙이라 예외). 약어·한 글자 변수 금지(루프 인덱스 제외). 매직 넘버는 이름 있는 상수로 빼고, 기획 수치는 테이블에서 읽는다.
- **스크립트 크기와 역할**: `.cs` 파일 하나는 **500줄을 넘기지 않는다**(빈 줄·using 포함). 한 스크립트는 **기능 하나만** 맡는다(예: 입력 처리, 물리 동기화, 점수 계산, 화면 그리기를 한 파일에 섞지 않는다). 500줄에 가까워지거나 클래스 이름에 "그리고"가 붙어야 설명된다면, 기능 단위로 클래스를 나눈 뒤 조립 지점에서 주입해 연결한다. `partial class`로 파일만 쪼개는 것은 분리로 치지 않는다.
- **SOLID와 낮은 결합도**:
  - 단일 책임: 클래스는 이유 하나로만 바뀌고, 메서드는 한 가지 일만 짧게.
  - 개방-폐쇄: 새 주사위·족보·업그레이드는 기존 코드 수정 없이 구현체 추가로 확장한다(`IDiceEffect`, `IComboRule`, `IUpgradeEffect` 전략 패턴). 테이블 문자열 → 구현체 매핑은 레지스트리 한 곳에서.
  - 리스코프 치환: 오버라이드가 부모 계약을 깨지 않는다(예외 던지기·동작 제거 금지).
  - 인터페이스 분리: 큰 인터페이스 하나보다 역할별 작은 인터페이스. 사용하는 쪽은 필요한 것만 의존한다.
  - 의존성 역전: 구체 클래스 대신 인터페이스에 의존하고 생성자 주입으로 받는다. MonoBehaviour는 `Construct(...)` 메서드로 받고, 조립은 조립 지점(BootFlow 등) 한 곳에서만 한다. `FindObjectOfType`, 정적 접근, `X.Instance`로 다른 클래스를 직접 잡지 않는다(싱글톤은 `SingletonBehaviour<T>`로 만들 수 있지만 사용하는 쪽은 주입받는다).
  - 클래스 간 통신은 인터페이스 호출이나 이벤트로 한다. 양방향 직접 참조 금지.
- **보일러플레이트는 공통 베이스로**: 풀링 객체 생성/반환/초기화, View 바인딩/구독/해제, 서비스 초기화/정리, 비동기 호출 래핑과 에러 처리는 기능 구현 전에 공통 베이스 클래스로 먼저 만든다. 구체 클래스는 달라지는 부분만 구현한다(템플릿 메서드, 확장 지점은 `protected abstract`/`protected virtual`). 상속은 "코드 재사용 + 같은 종류"일 때만, 깊이는 최대 2단계(베이스 → 구현). 동작이 갈리는 부분은 인터페이스 + 조합으로 푼다. 같은 코드가 두 번째로 필요해지면 복사하지 말고 베이스나 공통 컴포넌트로 올린다.

## 개발 우선순위 (3일)
1일: 구조 세팅 + 로그인 → 테이블 로드 → 굴려서 골드 저장까지 세로로 얇게 관통 + WebGL 빌드 확인
2일: 흔들기 충전, 착지 PERFECT, 족보/희귀도/증강, 업그레이드 확장, 저장 주기 정리
3일(15시 마감): 연출 마무리, 프로파일링/풀링 개선, 웹 빌드 최종 확인, itch.io 업로드, 문서화
