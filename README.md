# DICE TOWER : 운명의 주사위

주사위를 사서 통에 쌓고, 흔들어 던지고, 착지한 눈의 족보로 골드를 버는 네온 픽셀 인크리멘탈 게임.
한 번의 굴림으로 **1Qi(1e18) 골드**를 벌면 클리어한다.

- 3일 게임잼 출품작 (Unity 6.3, WebGL → itch.io)
- 기획 원본: 노션 「DiceTower 기획서」

## 플레이 영상

![DICE TOWER 플레이 영상](docs/media/gameplay-preview.webp)

초반, 아이템 뽑기, 중반, 클리어 순서다. 소리가 있는 원본은 [영상 내려받기(mp4, 54초)](docs/media/gameplay.mp4?raw=true)로 볼 수 있다.

## 조작

| 입력 | 동작 |
| --- | --- |
| ROLL / SPACE 짧게 | 빠른 굴림 |
| ROLL / SPACE 길게 → 떼기 | 흔들기 충전. 노란 구간(PERFECT)에서 떼면 골드 x2 |
| A | 자동 굴리기 켜기/끄기 (AUTO ROLL 강화 해금 후) |
| S | 배속 x1 / x2 / x3 / x5 |

## 기술 스택

- Unity 6.3 (2D), C#, DOTween, TextMeshPro
- 주사위 물리: `UnityEngine.LowLevelPhysics2D` (Box2D v3). 주사위마다 GameObject를 만들지 않고, 풀링한 스프라이트를 바디 위치에 맞춘다. 최대 694개.
- 서버: PlayFab Unity SDK 직접 연동 (이메일·게스트 로그인, Player Data `SaveData`, Title Data 기획 테이블 6종)

## 구조

```
Assets/02.Scripts/
  Common/   공용 베이스(ViewBase, ComponentPool)와 연출 인터페이스
  Core/     순수 C# 게임 계산 (굴림, 족보, 경제, 숫자 표기). UnityEngine을 참조하지 않는다
  Data/     테이블 스키마·검증, SaveData와 버전 변환
  Network/  IApiClient, PlayFabApiClient, MockApiClient
  Outgame/  기능별 UseCase / Manager / Domain / Repository (로그인, 테이블, 저장, 상점, 강화, 증강, 아이템)
  Ingame/   굴림 상태 머신(RollFlow), 통 물리, 입력, 통 안 연출
  Effects/  풀링 연출 (플로팅 텍스트, 날아가는 점·동전, 파티클, 빛기둥, 폭죽, 화면 흔들림·히트스톱)
  UI/       화면(View). 이벤트를 구독해 그리고 입력은 UseCase로 넘긴다
  App/      조립 지점 (GameBootstrapper, GameSceneComposer)
```

- 계산은 Core, 화면은 이벤트 구독만 한다. 구현체 생성과 주입은 App 한 곳에서만 한다.
- 수치는 Title Data 테이블(`Assets/07.Datas/Resources/MockTables/*.json`이 원본)에서 읽는다. 물리 손맛 튜닝값만 `DiceTubSettings` ScriptableObject에 둔다.
- 커밋 전 훅(Husky.Net)이 린트, 레이어 의존, 시크릿, Outgame 계층 규칙을 검사한다. 세팅은 `SETUP.md`.

## 실행

- 에디터에서는 어느 씬을 열어도 LoginScene부터 시작한다.
- 서버 없이 실행: 스크립팅 심볼에 `USE_MOCK_API`를 추가하면 `MockApiClient`가 테이블을 Mock JSON에서 읽고 저장을 PlayerPrefs에 한다.

## 서버 보안에 대해

클라이언트가 PlayFab Player Data를 직접 쓰는 구조라 저장 값을 조작할 수 있다. 게임잼 범위에서는 허용했고,
서버 검증은 PlayFab CloudScript(Azure Functions)로 저장·정산 로직을 옮기는 방식으로 확장할 수 있다.
서버 시크릿 키는 저장소에 두지 않는다.

PlayFab Title Data에는 Mock JSON 6종(`DiceTable`, `UpgradeTable`, `ComboTable`, `AugmentTable`, `BalanceTable`, `ItemTable`)을 같은 키로 붙여 넣어야 한다. 하나라도 없으면 부팅이 테이블 단계에서 멈춘다.

## 크레딧

- 폰트: Press Start 2P, Neo둥근모, ANIS FontPack (모두 SIL Open Font License 1.1)
- 아이템 아이콘: Pixel Jackpot Items (CC0 1.0)
- 트윈: DOTween (Demigiant)
