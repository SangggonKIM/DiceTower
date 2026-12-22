#!/bin/sh
# PostToolUse(Edit|Write): 저장된 .cs 파일을 코드 규칙(Outgame 계층, 싱글톤)으로 검사하고 위반이면 Claude에게 되돌린다.
path=$(grep -o '"file_path"[[:space:]]*:[[:space:]]*"[^"]*"' | head -n 1 | sed 's/.*:[[:space:]]*"//; s/"$//' | sed 's/\\\\/\//g')
case "$path" in
  *Assets/02.Scripts/*.cs) ;;
  *) exit 0 ;;
esac
msg=$(sh "$CLAUDE_PROJECT_DIR/scripts/check-outgame-layers.sh" "$path"; sh "$CLAUDE_PROJECT_DIR/scripts/check-singleton.sh" "$path")
if [ -n "$msg" ]; then
  reason=$(printf '%s 규칙: .claude/rules/outgame.md 0절, CLAUDE.md 싱글톤 규칙. 위반을 고칠 것.' "$msg" | tr '\n' ' ' | sed 's/\\/\\\\/g; s/"/\\"/g')
  printf '{"decision":"block","reason":"%s"}\n' "$reason"
fi
exit 0
