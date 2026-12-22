#!/bin/sh
# PreToolUse(Edit|Write): Outgame 코드를 규칙 밖 위치/이름으로 만들려 하면 차단한다 (exit 2 → Claude에게 사유 전달).
path=$(grep -o '"file_path"[[:space:]]*:[[:space:]]*"[^"]*"' | head -n 1 | sed 's/.*:[[:space:]]*"//; s/"$//' | sed 's/\\\\/\//g')
case "$path" in
  *Assets/02.Scripts/Outgame/*.cs) ;;
  *) exit 0 ;;
esac
# 경로/이름만 검사하도록 존재하지 않는 경로 형태로 넘긴다 (내용 검사는 PostToolUse가 한다)
msg=$(sh "$CLAUDE_PROJECT_DIR/scripts/check-outgame-layers.sh" "$path")
if [ -n "$msg" ]; then
  echo "$msg" >&2
  echo "규칙: .claude/rules/outgame.md 0절 (기능별 폴더 + 02.UseCase/03.Manager/04.Domain/05.Repository)" >&2
  exit 2
fi
exit 0
