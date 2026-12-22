#!/bin/sh
# 싱글톤 규칙 검사 (PostToolUse 훅과 pre-commit이 같이 쓴다).
# 사용법: sh scripts/check-singleton.sh <파일 경로>...   위반이 있으면 한 줄씩 출력하고 exit 1.
#
# 1) 싱글톤은 반드시 SingletonBehaviour<T>를 상속한다. 직접 static Instance/_instance를 만들지 않는다.
# 2) T는 자기 자신이어야 한다 (class FooManager : SingletonBehaviour<FooManager>).
# 3) Awake/OnDestroy는 protected override로 쓰고 base.Awake()/base.OnDestroy()를 부른다.
#    private void Awake()로 쓰면 부모의 Awake가 실행되지 않아 인스턴스가 등록되지 않는다.

FAIL=0
report() { echo "$1"; FAIL=1; }

for raw in "$@"; do
  f=$(printf '%s' "$raw" | tr '\\' '/')
  case "$f" in
    *Assets/02.Scripts/*.cs) ;;
    *) continue ;;
  esac
  src="$raw"; [ -f "$src" ] || src="$f"
  [ -f "$src" ] || continue
  rel=${f#*Assets/02.Scripts/}
  name=$(basename "$f" .cs)
  [ "$name" = "SingletonBehaviour" ] && continue

  body=$(sed -e 's://.*$::' "$src")

  # 1) 직접 만든 싱글톤
  if echo "$body" | grep -qE '\bstatic\b[^;=(]*\b(Instance|_instance|instance)\b'; then
    report "[SINGLETON] $rel: static Instance를 직접 만들지 말고 SingletonBehaviour<$name>을 상속한다."
  fi

  # 2) 상속 시 T가 자기 자신인지
  bases=$(echo "$body" | grep -oE 'class[[:space:]]+[A-Za-z0-9_]+[[:space:]]*:[[:space:]]*SingletonBehaviour<[A-Za-z0-9_]+>')
  [ -z "$bases" ] && continue
  echo "$bases" | while IFS= read -r line; do
    cls=$(echo "$line" | sed -E 's/class[[:space:]]+([A-Za-z0-9_]+).*/\1/')
    arg=$(echo "$line" | sed -E 's/.*SingletonBehaviour<([A-Za-z0-9_]+)>.*/\1/')
    if [ "$cls" != "$arg" ]; then
      echo "[SINGLETON] $rel: class $cls 는 SingletonBehaviour<$cls>로 상속해야 한다 (지금 <$arg>)."
      echo FAIL > "${TMPDIR:-/tmp}/_singleton_fail"
    fi
  done
  if [ -f "${TMPDIR:-/tmp}/_singleton_fail" ]; then rm -f "${TMPDIR:-/tmp}/_singleton_fail"; FAIL=1; fi

  # 3) Awake/OnDestroy 재정의 방식
  for msg in Awake OnDestroy; do
    if echo "$body" | grep -qE "\bvoid[[:space:]]+$msg[[:space:]]*\("; then
      if ! echo "$body" | grep -qE "protected[[:space:]]+override[[:space:]]+void[[:space:]]+$msg[[:space:]]*\("; then
        report "[SINGLETON] $rel: $msg는 'protected override void $msg()'로 쓴다 (private이면 부모 $msg가 실행되지 않음)."
      elif ! echo "$body" | grep -qE "base\.$msg[[:space:]]*\(\)"; then
        report "[SINGLETON] $rel: $msg 재정의 안에서 base.$msg()를 호출한다."
      fi
    fi
  done
done

exit $FAIL
