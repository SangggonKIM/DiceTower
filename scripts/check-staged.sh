#!/bin/sh
# pre-commit 검사: 스테이징된 파일만 대상으로 한다.
# 실패(FAIL)는 커밋을 막고, 경고(WARN)는 알려주기만 한다.

FAIL=0
STAGED=$(git diff --cached --name-only --diff-filter=ACM)
[ -z "$STAGED" ] && exit 0

red()    { printf '\033[31m%s\033[0m\n' "$1"; }
yellow() { printf '\033[33m%s\033[0m\n' "$1"; }

# 1) 시크릿 유출 방지 (md 문서와 이 스크립트는 제외)
# PlayFab SDK 코드(.cs)는 필드 이름으로 DeveloperSecretKey를 쓰므로 제외한다.
# 설정 에셋(PlayFabSharedSettings.asset)은 검사하되, 값이 빈 "DeveloperSecretKey:" 줄은 통과시킨다.
SECRETS=$(git diff --cached -U0 -- . ':!*.md' ':!scripts/check-staged.sh' ':!Assets/PlayFabSDK/**/*.cs' \
  | grep -E '^\+' | grep -iE 'DeveloperSecretKey|PlayFabSecret|SECRET_KEY|BEGIN (RSA )?PRIVATE KEY' \
  | grep -vE '^\+[[:space:]]*DeveloperSecretKey:[[:space:]]*$')
if [ -n "$SECRETS" ]; then
  red "[FAIL] 시크릿으로 보이는 문자열이 포함되어 있습니다:"
  echo "$SECRETS"
  FAIL=1
fi

# 2) Assets 아래 파일은 .meta 짝이 있어야 한다 (.meta 없는 에셋, 에셋 없는 .meta 방지)
# echo ""는 빈 줄 하나를 내보내므로, 대상 파일이 없을 때 빈 경로로 검사하지 않도록 각 루프에서 건너뛴다.
echo "$STAGED" | grep '^Assets/' | while IFS= read -r f; do
  [ -z "$f" ] && continue
  case "$f" in
    *.meta)
      base="${f%.meta}"
      if [ ! -e "$base" ]; then
        red "[FAIL] 에셋 없이 .meta만 있음: $f"
        echo FAIL > /tmp/_husky_fail
      fi
      ;;
    *)
      if [ -z "$(git ls-files --cached -- "$f.meta")" ]; then
        red "[FAIL] .meta가 스테이징되지 않음: $f"
        echo FAIL > /tmp/_husky_fail
      fi
      ;;
  esac
done
if [ -f /tmp/_husky_fail ]; then rm -f /tmp/_husky_fail; FAIL=1; fi

# 게임 코드(Assets/02.Scripts)만 검사한다. PlayFab SDK/서드파티 코드는 대상이 아니다.
CS_FILES=$(echo "$STAGED" | grep '^Assets/02.Scripts/' | grep '\.cs$')

# 3) Core는 UnityEngine을 참조하지 않는다
CORE_VIOLATIONS=$(echo "$CS_FILES" | grep '^Assets/02.Scripts/Core/' | while IFS= read -r f; do
  [ -z "$f" ] && continue
  grep -nE 'using UnityEngine|using DG\.Tweening|using PlayFab' "$f" | sed "s|^|$f:|"
done)
if [ -n "$CORE_VIOLATIONS" ]; then
  red "[FAIL] Core 레이어가 UnityEngine/DOTween/PlayFab을 참조합니다:"
  echo "$CORE_VIOLATIONS"
  FAIL=1
fi

# 4) PlayFab은 Network 폴더에서만 사용한다
PF_VIOLATIONS=$(echo "$CS_FILES" | grep -v '^Assets/02.Scripts/Network/' | while IFS= read -r f; do
  [ -z "$f" ] && continue
  grep -nE 'using PlayFab|PlayFabClientAPI' "$f" | sed "s|^|$f:|"
done)
if [ -n "$PF_VIOLATIONS" ]; then
  red "[FAIL] Network 밖에서 PlayFab을 직접 사용합니다 (IApiClient를 통할 것):"
  echo "$PF_VIOLATIONS"
  FAIL=1
fi

# 4-1) Outgame 기능 폴더 구조와 계층 의존 (.claude/rules/outgame.md 0절)
OUTGAME_FILES=$(echo "$CS_FILES" | grep '^Assets/02.Scripts/Outgame/')
if [ -n "$OUTGAME_FILES" ]; then
  # shellcheck disable=SC2086
  OUTGAME_VIOLATIONS=$(sh scripts/check-outgame-layers.sh $OUTGAME_FILES)
  if [ -n "$OUTGAME_VIOLATIONS" ]; then
    red "[FAIL] Outgame 폴더/계층 규칙 위반:"
    echo "$OUTGAME_VIOLATIONS"
    FAIL=1
  fi
fi

# 4-2) 싱글톤은 SingletonBehaviour<T> 상속 (CLAUDE.md 싱글톤 규칙)
if [ -n "$CS_FILES" ]; then
  # shellcheck disable=SC2086
  SINGLETON_VIOLATIONS=$(sh scripts/check-singleton.sh $CS_FILES)
  if [ -n "$SINGLETON_VIOLATIONS" ]; then
    red "[FAIL] 싱글톤 규칙 위반:"
    echo "$SINGLETON_VIOLATIONS"
    FAIL=1
  fi
fi

# 5) Instantiate/Destroy 경고 (풀링 규칙). 의도한 경우 줄 끝에 // allow-instantiate
POOL_WARN=$(echo "$CS_FILES" | grep -v '/Pool/' | while IFS= read -r f; do
  [ -z "$f" ] && continue
  grep -nE '\b(Instantiate|Destroy)\(' "$f" | grep -v 'allow-instantiate' | sed "s|^|$f:|"
done)
if [ -n "$POOL_WARN" ]; then
  yellow "[WARN] Instantiate/Destroy 사용 (이펙트/코인/숫자는 풀링 사용). 의도한 경우 // allow-instantiate:"
  echo "$POOL_WARN"
fi

if [ "$FAIL" -ne 0 ]; then
  red "커밋이 차단되었습니다. 위 항목을 수정한 뒤 다시 커밋하세요."
  exit 1
fi
exit 0
