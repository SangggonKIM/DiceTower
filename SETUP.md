# 개발 전 세팅 순서

이 폴더의 파일을 **Unity 프로젝트 루트(Assets 폴더와 같은 위치, git 저장소 루트)** 에 복사한다.
이미 있는 `.husky/` 파일은 이 폴더의 것으로 덮어쓴다. (`.husky/_/` 는 husky가 생성하는 폴더라 건드리지 않는다)

```
YourUnityProject/
  Assets/
    02.Scripts/                  ← 게임 코드 (린트/훅 검사 대상)
  Tools/Lint/Lint.csproj        ← 수업 제공본이 있으면 그것을 쓰고, 없으면 이 묶음의 것을 쓴다
  .editorconfig                 ← 수업 제공 코딩 컨벤션 (Assets/02.Scripts/**.cs 에만 적용)
  CLAUDE.md
  .husky/
    pre-commit
    commit-msg
    task-runner.json
  .claude/rules/outgame.md
  scripts/check-staged.sh
```

## 1. Git + Husky.Net
```bash
git init                           # 이미 있으면 생략
dotnet new tool-manifest           # 이미 있으면 생략
dotnet tool install Husky          # 이미 있으면 생략
dotnet husky install               # .husky/_ 생성, git hook 연결
```
- 팀/다른 PC에서 받았다면 `dotnet tool restore` 후 `dotnet husky install`.
- `pre-commit`: `dotnet husky run --group pre-commit` → `task-runner.json`의 두 작업을 순서대로 실행
  1. `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`
  2. `sh scripts/check-staged.sh`
- `commit-msg`: `type(scope): 설명` 형식 검사. 허용 type은 `asset build chore ci docs feat fix perf refactor revert style test`. git이 자동으로 만드는 `Merge ...` 메시지는 통과시키도록 한 줄을 추가했다.
- Mac/Linux라면 `chmod +x scripts/check-staged.sh`
- Unity용 `.gitignore`는 GitHub의 Unity 템플릿을 쓴다. (Library, Temp, Logs, UserSettings, Builds 제외)

### 린트 확인
```bash
dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn
```
- 통과하면 OK. 위반이 나오면 `dotnet format Tools/Lint/Lint.csproj --severity warn`으로 자동 수정한다.
- 이름 규칙(IDE1006) 위반은 자동 수정이 안 될 수 있으니 직접 고친다.
- 에디터가 만든 새 스크립트의 `void Start()`는 접근 제한자가 없어서 걸린다. `private void Start()`로 고친다.

### 동작 테스트
- 커밋 메시지 `test commit` → 차단되어야 함 / `chore: 훅 테스트` → 통과
- 아무 `.cs`에 `DeveloperSecretKey` 문자열을 넣고 커밋 → 차단되어야 함

## 2. Unity 쪽 설정
- Edit > Project Settings > Editor: **Version Control = Visible Meta Files**, **Asset Serialization = Force Text**
- Core 폴더에 Assembly Definition 생성: `Game.Core`, 인스펙터에서 **No Engine References** 체크
  (훅은 텍스트 검사일 뿐이고, 이 설정이 컴파일 단계에서 실제로 막아 준다)
- 나머지 asmdef(`Game.Data`, `Game.Network`, `Game.Outgame`, `Game.Ingame`, `Game.Effects`)는 의존 방향대로 참조 추가
- DOTween 설치, PlayFab SDK 설치 후 Title ID 입력

## 3. PlayFab 설정
- 타이틀 생성, Title ID 확보
- Settings > API Features: **클라이언트의 Player Data 쓰기 허용** 확인
- Title Data에 `DiceTable`, `UpgradeTable` JSON 등록
- 로그인 호출을 **WebGL 빌드로 한 번 확인** (1일 차)

## 4. Claude Code 시작
- 프로젝트 루트에서 Claude Code를 실행하면 `CLAUDE.md`가 자동 로드된다.
- 첫 프롬프트 예시:
  > CLAUDE.md와 .claude/rules/outgame.md를 읽고, 폴더 구조와 asmdef, IApiClient/MockApiClient/PlayFabAsync 뼈대부터 만들어 줘. 먼저 계획을 3~5줄로 설명해.

## 5. 기술 목표 확정
노션 [DEVLOG](https://app.notion.com/p/568fd17a6b318358b13b8199d92098ee) 상단의 "기술 목표"를 개발 전에 한 번 확정한다.
