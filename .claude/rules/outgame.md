# Outgame 규칙

Outgame = 로그인/회원가입, 테이블 로드, 유저 데이터 로드/저장, 로비/업그레이드 UI, 설정, 공용 팝업.
Ingame = 주사위를 굴리는 플레이 루프. Ingame은 Outgame이 만든 `GameState`를 받아서 쓴다.

## 0. 폴더 구조와 계층 (훅이 강제함)
Outgame 코드는 **기능별 폴더**를 만들고, 그 안에 4개 계층 폴더를 둔다. 다른 위치에는 `.cs`를 두지 않는다.
```
Assets/02.Scripts/Outgame/<기능>/      예: Auth, Upgrade, Shop, Save
  02.UseCase/    기능 처리. 확인 → 계산 요청 → 기록 → 지급 같은 흐름을 순서대로 조립한다. 파일명 *UseCase.cs
  03.Manager/    계산 담당. 상태를 들고 규칙에 따라 값을 계산하고, 바뀌면 이벤트로 알린다. 파일명 *Manager.cs
  04.Domain/     값 타입, 테이블/기획 값, 저장소 인터페이스(I*Repository). Repository에서 값을 읽어 오는 약속을 정의한다
  05.Repository/ 저장소 구현(I*Repository 구현체). 실제로 읽고 쓰는 곳. 파일명 *Repository.cs
```
- 의존 방향: `UseCase → Manager → Domain ← Repository`
  - Manager는 UseCase를 모른다. Domain은 UseCase, Manager, 저장소 구현을 모른다(인터페이스만 둔다). Repository는 Domain만 안다.
  - UseCase는 저장소 구현을 직접 쓰지 않고 Manager를 거친다.
- 서버 저장소 구현(05.Repository)은 PlayFab을 직접 쓰지 않고 `IApiClient`를 받아서 쓴다. (PlayFab은 Network 폴더에서만)
- 네임스페이스: `Game.Outgame.<기능>`.
- 화면(View) 스크립트는 Outgame이 아니라 `Assets/02.Scripts/UI/`에 둔다. UI는 UseCase를 호출하고 Manager 이벤트를 구독한다.
- Manager 계산 중 게임 전체가 쓰는 것(경제, 굴림, 숫자 표기)은 Core에 두고 Manager가 호출한다.
- Manager를 싱글톤으로 만들면 `SingletonBehaviour<T>`를 상속한다 (CLAUDE.md 싱글톤 규칙).
- 참고 구현: CapybaraClicker `Outgame/Roulette` (SpinRouletteUseCase / RouletteManager / RouletteRecord·IRouletteRepository / PlayerPrefsRouletteRepository)
- 검사: PreToolUse 훅(위치·파일명, 차단), PostToolUse 훅(계층 의존, 되돌림), pre-commit(`scripts/check-outgame-layers.sh`).

## 1. 부팅 흐름 (명시적 상태 머신)
```
Boot → Login(또는 Register) → LoadTables → LoadUserData → Main
```
- 단계는 `enum BootStep`으로 표현하고, 전환은 `BootFlow` 한 곳에서만 한다.
- 각 단계 실패 시 공용 에러 팝업(재시도/종료)을 띄운다. 다음 단계로 몰래 넘어가지 않는다.
- LoadTables가 성공하기 전에는 Ingame에 진입할 수 없다.

## 2. 서버 호출
- 모든 호출은 `IApiClient`를 통한다. (Register, Login, LoginAsGuest, GetTables, LoadUserData, SaveUserData)
- 구현체는 `PlayFabApiClient`와 `MockApiClient`. 전환은 한 곳(설정/스크립팅 심볼 `USE_MOCK_API`)에서만.
- PlayFab 콜백은 `PlayFabAsync` 래퍼에서 async로 변환한다. 래퍼가 에러를 `ApiResult<T>`(성공 여부, 에러 코드, 메시지)로 바꿔서 반환하고, 호출부는 반드시 성공 여부를 확인한다.
- 타임아웃 약 10초. 재시도는 **읽기 호출(Get/Load)** 에만 최대 2회. 저장은 재시도 시 그 시점의 최신 상태로 다시 직렬화한다.
- **동시 저장 금지**: 저장 중이면 `dirty` 플래그만 세우고, 끝난 뒤 한 번 더 저장한다.

## 3. 유저 데이터 저장
- Player Data 키 `SaveData`에 JSON 한 덩어리. 반드시 `version`(int) 필드를 포함한다.
  - 현재 version 2: v1에 아이템 필드(`ItemIds` 보유, `DiscoveredItemIds` 도감, `ClaimedGiftCount` 받은 선물 상자 수)를 더했다. v1은 `SaveMigrationV1ToV2`가 빈 값으로 옮긴다.
- 저장용 DTO(`SaveData`)와 도메인(`GameState`)을 분리한다: `GameState.ToSaveData()`, `GameState.FromSaveData()`.
- 버전이 다르면 `SaveMigrator`에서 변환한다. 알 수 없는 버전이면 덮어쓰지 말고 에러 처리.
- **저장 시점**: (a) dirty 상태에서 약 20초 주기, (b) 구매/업그레이드 직후, (c) 포커스 잃음/일시정지. 클릭마다 저장 금지.
- WebGL에서는 `OnApplicationQuit`이 불안정하므로 (c)와 (a)에 의존한다.
- 재화(골드)는 PlayFab Virtual Currency가 아니라 `SaveData` 안의 숫자로 관리한다.

## 4. 기획 데이터 (Title Data)
- 키 6개 (목록은 `Data/Tables/TableKeys.All` 한 곳):
  - `DiceTable` 주사위·희귀도 / `UpgradeTable` 강화 / `ComboTable` 족보·연출 단계 / `AugmentTable` 증강·획득 조건
  - `BalanceTable` 시작값, 주사위 가격 공식, 마일스톤, 게이지 등급, PERFECT, Genesis 상한, 배속 등 전역 수치
  - `ItemTable` 아이템 16종·인벤토리 크기·선물 상자 주사위 수 공식(`GiftBaseDice × k^GiftExponent`)
- 부팅 때 한 번 받아 `GameTables.TryCreate`로 파싱·검증(테이블별 `Validate` + 테이블 간 Id 참조)한 뒤 보관한다. 이후 읽기 전용.
- JSON은 `JsonUtility`로 읽는다: 키 = C# public 필드 이름(PascalCase), 루트는 객체, 열거값은 문자열(`Rarities`, `DiceEffects` 등 상수와 비교).
- 업그레이드 비용 공식 파라미터(`BaseCost`, `Growth`)와 효과 수치는 테이블 컬럼이다. 코드에 상수로 두지 않는다.
- Mock 모드에서는 `Assets/07.Datas/Resources/MockTables/<키>.json`을 읽는다. 이 파일이 원본이고, PlayFab Title Data에는 같은 내용을 그대로 붙여 넣는다.
- 테이블 파싱 실패 시 기본값으로 대체하지 말고 부팅 에러로 처리한다.
- **한 번 배포한 행(Id)은 지우거나 Id를 바꾸지 않는다.** 대상: `DiceTable`, `UpgradeTable`, `AugmentTable`, `ItemTable`의 Id(SaveData가 Id로 참조하는 행).
  - 이유: 저장 기록에 테이블에 없는 Id가 남으면 기본값으로 넘어가지 않고 에러로 처리하므로(예: `RollService`), 그 유저는 굴리거나 불러올 수 없게 된다.
  - 더 쓰지 않는 행은 남겨 둔 채 등장 가중치(`Weight`)를 0으로 하거나 선택지에서 빠지게 한다. Id 이름 변경은 삭제와 같으므로, 필요하면 새 Id를 추가하고 `SaveMigrator`로 옛 Id를 새 Id로 옮긴다.
  - 테이블 JSON을 고치는 커밋에서는 기존 Id가 빠지지 않았는지 diff로 확인한다.

## 5. UI
- Outgame UI는 상태를 직접 바꾸지 않고 Service를 호출한다. 화면 갱신은 이벤트(`OnGoldChanged`, `OnUpgradePurchased`)로 한다.
- 로딩/에러 팝업은 공용 하나만 쓴다. 화면마다 따로 만들지 않는다.
- 버튼 연타 방지: 서버 호출 중에는 해당 버튼을 비활성화한다.

## 6. 인증과 보안
- 계정은 **이메일 + 비밀번호** 또는 **게스트**다(사용자명 없음). 로그인 버튼 하나로 로그인을 먼저 시도하고, 가입되지 않은 계정이면 자동 가입한다(`LoginOrRegisterUseCase`). 가입이 "이미 있는 이메일"로 실패하면 비밀번호 오류로 안내한다.
- 입력 규칙은 `ISpecification<string>` 명세로 두고 `AccountRules` 한 곳에서 쓴다(화면의 입력 즉시 검사와 로그인 직전 검사가 같은 규칙). 이메일 `이름@도메인.끝`(앞뒤 공백 제거·소문자), 비밀번호 8~30자 + 영문·숫자 각 1개 이상.
- 게스트(`LoginAsGuestUseCase`)는 기기에 저장한 임의 번호로 `LoginWithCustomID`를 호출하고, 저장은 이메일 계정과 똑같이 서버에 한다. 번호는 `BrowserGuestIdRepository`가 웹에서 `localStorage`에 둔다(`PlayerPrefs`는 itch.io에 빌드를 올릴 때마다 주소가 바뀌어 사라진다). 브라우저 기록을 지우면 그 게스트로 돌아갈 수 없다. PlayFab 타이틀 설정에서 LoginWithCustomID의 계정 생성을 허용해야 한다.
- 로그인/가입은 자동 재시도하지 않는다(2절). 실패하면 화면에 이유를 보이고 버튼을 다시 연다.
- 비밀번호를 로그에 찍거나 `PlayerPrefs`에 저장하지 않는다.
- 서버 시크릿(`DeveloperSecretKey`)은 어디에도 커밋하지 않는다. (Husky.Net pre-commit 훅이 검사한다)
- 클라이언트가 Player Data를 쓰는 구조라 값 조작이 가능하다. 잼 범위에서는 허용하고, README에 "서버 검증은 CloudScript/Azure Functions로 확장 가능"이라고 명시한다.

## 7. 에러 처리 체크리스트 (코드를 쓸 때마다 확인)
- 네트워크 끊김/타임아웃 시 게임이 멈추지 않는가?
- 로그인 실패(중복 계정, 잘못된 비밀번호)에 사용자가 이해할 메시지가 나오는가?
- 저장 실패 시 `dirty`가 유지되어 다음 주기에 다시 시도하는가?
- 중복 호출(연타, 동시 저장)을 막았는가?
