#!/bin/sh
# Outgame 기능 폴더 규칙 검사 (PostToolUse 훅과 pre-commit이 같이 쓴다).
# 사용법: sh scripts/check-outgame-layers.sh <파일 경로>...
# 위반이 있으면 한 줄씩 출력하고 exit 1.
#
# 구조: Assets/02.Scripts/Outgame/<기능>/<계층>/<파일>.cs
#   02.UseCase   기능 처리(흐름 조립). 파일명 *UseCase.cs
#   03.Manager   계산 담당. 파일명 *Manager.cs
#   04.Domain    값 타입, 테이블, 저장소 인터페이스(I*Repository). Repository에서 값을 읽어 오는 약속
#   05.Repository 저장소 구현. 파일명 *Repository.cs
# 의존 방향: UseCase → Manager → Domain ← Repository

FAIL=0
report() { echo "$1"; FAIL=1; }

# 주석을 지운 본문에서 식별자를 뽑는다
idents() { sed -e 's://.*$::' "$1" | grep -oE '\b[A-Za-z_][A-Za-z0-9_]*\b' | sort -u; }

for raw in "$@"; do
  f=$(printf '%s' "$raw" | tr '\\' '/')
  case "$f" in
    *Assets/02.Scripts/Outgame/*.cs) ;;
    *) continue ;;
  esac
  rel=${f#*Assets/02.Scripts/Outgame/}
  name=$(basename "$rel" .cs)

  # 1) 경로: <기능>/<계층>/<파일>.cs 한 단계만 허용
  if ! printf '%s' "$rel" | grep -qE '^[A-Za-z0-9_]+/(02\.UseCase|03\.Manager|04\.Domain|05\.Repository)/[A-Za-z0-9_]+\.cs$'; then
    report "[OUTGAME] $rel: Outgame 코드는 Outgame/<기능>/{02.UseCase|03.Manager|04.Domain|05.Repository}/<파일>.cs 에만 둔다."
    continue
  fi
  layer=$(printf '%s' "$rel" | cut -d/ -f2)

  # 2) 파일명 접미사
  case "$layer" in
    02.UseCase)    case "$name" in *UseCase) ;; *) report "[OUTGAME] $rel: 02.UseCase 파일명은 *UseCase.cs" ;; esac ;;
    03.Manager)    case "$name" in *Manager) ;; *) report "[OUTGAME] $rel: 03.Manager 파일명은 *Manager.cs" ;; esac ;;
    05.Repository) case "$name" in *Repository) ;; *) report "[OUTGAME] $rel: 05.Repository 파일명은 *Repository.cs" ;; esac ;;
  esac

  # 3) 의존 방향 (파일이 실제로 있을 때만)
  [ -f "$raw" ] || [ -f "$f" ] || continue
  src="$raw"; [ -f "$src" ] || src="$f"
  ids=$(idents "$src" | grep -vx "$name")
  usecases=$(echo "$ids" | grep -E '^[A-Z][A-Za-z0-9_]*UseCase$')
  managers=$(echo "$ids" | grep -E '^[A-Z][A-Za-z0-9_]*Manager$')
  concrete_repos=$(echo "$ids" | grep -E '^[A-Z][A-Za-z0-9_]*Repository$' | grep -vE '^I[A-Z]')

  case "$layer" in
    03.Manager)
      [ -n "$usecases" ] && report "[OUTGAME] $rel: Manager가 UseCase를 참조함 ($(echo $usecases)). 의존은 UseCase → Manager 방향만."
      ;;
    04.Domain)
      [ -n "$usecases" ] && report "[OUTGAME] $rel: Domain이 UseCase를 참조함 ($(echo $usecases))."
      [ -n "$managers" ] && report "[OUTGAME] $rel: Domain이 Manager를 참조함 ($(echo $managers))."
      [ -n "$concrete_repos" ] && report "[OUTGAME] $rel: Domain이 저장소 구현을 참조함 ($(echo $concrete_repos)). Domain은 I*Repository 인터페이스만 둔다."
      ;;
    05.Repository)
      [ -n "$usecases" ] && report "[OUTGAME] $rel: Repository가 UseCase를 참조함 ($(echo $usecases))."
      [ -n "$managers" ] && report "[OUTGAME] $rel: Repository가 Manager를 참조함 ($(echo $managers)). Repository는 Domain만 안다."
      ;;
    02.UseCase)
      [ -n "$concrete_repos" ] && report "[OUTGAME] $rel: UseCase가 저장소 구현을 직접 참조함 ($(echo $concrete_repos)). 저장은 Manager를 거친다."
      ;;
  esac
done

exit $FAIL
