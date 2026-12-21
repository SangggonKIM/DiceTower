# Outgame 규칙

Outgame = 로그인/회원가입, 테이블 로드, 유저 데이터 로드/저장, 로비/업그레이드 UI, 설정, 공용 팝업.
Ingame = 주사위를 굴리는 플레이 루프. Ingame은 Outgame이 만든 `GameState`를 받아서 쓴다.

## 1. 부팅 흐름 (명시적 상태 머신)
```
Boot → Login(또는 Register) → LoadTables → LoadUserData → Main
```
- 단계는 `enum BootStep`으로 표현하고, 전환은 `BootFlow` 한 곳에서만 한다.
- 각 단계 실패 시 공용 에러 팝업(재시도/종료)을 띄운다. 다음 단계로 몰래 넘어가지 않는다.
- LoadTables가 성공하기 전에는 Ingame에 진입할 수 없다.

## 2. 서버 호출
- 모든 호출은 `IApiClient`를 통한다. (Register, Login, GetTables, LoadUserData, SaveUserData)
- 구현체는 `PlayFabApiClient`와 `MockApiClient`. 전환은 한 곳(설정/스크립팅 심볼 `USE_MOCK_API`)에서만.
- PlayFab 콜백은 `PlayFabAsync` 래퍼에서 async로 변환한다. 래퍼가 에러를 `ApiResult<T>`(성공 여부, 에러 코드, 메시지)로 바꿔서 반환하고, 호출부는 반드시 성공 여부를 확인한다.
- 타임아웃 약 10초. 재시도는 **읽기 호출(Get/Load)** 에만 최대 2회. 저장은 재시도 시 그 시점의 최신 상태로 다시 직렬화한다.
- **동시 저장 금지**: 저장 중이면 `dirty` 플래그만 세우고, 끝난 뒤 한 번 더 저장한다.

## 3. 유저 데이터 저장
- Player Data 키 `SaveData`에 JSON 한 덩어리. 반드시 `version`(int) 필드를 포함한다.
- 저장용 DTO(`SaveData`)와 도메인(`GameState`)을 분리한다: `GameState.ToSaveData()`, `GameState.FromSaveData()`.
- 버전이 다르면 `SaveMigrator`에서 변환한다. 알 수 없는 버전이면 덮어쓰지 말고 에러 처리.
- **저장 시점**: (a) dirty 상태에서 약 20초 주기, (b) 구매/업그레이드 직후, (c) 포커스 잃음/일시정지. 클릭마다 저장 금지.
- WebGL에서는 `OnApplicationQuit`이 불안정하므로 (c)와 (a)에 의존한다.
- 재화(골드)는 PlayFab Virtual Currency가 아니라 `SaveData` 안의 숫자로 관리한다.

## 4. 기획 데이터 (Title Data)
- 키: `DiceTable`, `UpgradeTable` (JSON 문자열). 부팅 때 한 번 받아 `TableRepository`에 보관한다. 이후 읽기 전용.
- 업그레이드 비용 공식 파라미터(`baseCost`, `growth`)와 효과 수치는 테이블 컬럼이다. 코드에 상수로 두지 않는다.
- Mock 모드에서는 `Resources/MockTables/*.json`을 읽는다. 스키마는 실제 Title Data와 동일하게 유지한다.
- 테이블 파싱 실패 시 기본값으로 대체하지 말고 부팅 에러로 처리한다.

## 5. UI
- Outgame UI는 상태를 직접 바꾸지 않고 Service를 호출한다. 화면 갱신은 이벤트(`OnGoldChanged`, `OnUpgradePurchased`)로 한다.
- 로딩/에러 팝업은 공용 하나만 쓴다. 화면마다 따로 만들지 않는다.
- 버튼 연타 방지: 서버 호출 중에는 해당 버튼을 비활성화한다.

## 6. 인증과 보안
- 회원가입/로그인은 PlayFab 이메일 또는 사용자명 + 비밀번호. 비밀번호를 로그에 찍거나 `PlayerPrefs`에 저장하지 않는다.
- 서버 시크릿(`DeveloperSecretKey`)은 어디에도 커밋하지 않는다. (Husky.Net pre-commit 훅이 검사한다)
- 클라이언트가 Player Data를 쓰는 구조라 값 조작이 가능하다. 잼 범위에서는 허용하고, README에 "서버 검증은 CloudScript/Azure Functions로 확장 가능"이라고 명시한다.

## 7. 에러 처리 체크리스트 (코드를 쓸 때마다 확인)
- 네트워크 끊김/타임아웃 시 게임이 멈추지 않는가?
- 로그인 실패(중복 계정, 잘못된 비밀번호)에 사용자가 이해할 메시지가 나오는가?
- 저장 실패 시 `dirty`가 유지되어 다음 주기에 다시 시도하는가?
- 중복 호출(연타, 동시 저장)을 막았는가?
