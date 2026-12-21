#!/bin/sh
# PostToolUse(Edit|Write): 기획에 영향을 주는 파일을 고치면 노션 동기화를 상기시킨다.
# jq가 없는 환경이라 file_path 필드만 grep으로 뽑는다. (본문에 파일명이 들어가도 오탐하지 않도록)
path=$(grep -o '"file_path"[[:space:]]*:[[:space:]]*"[^"]*"' | head -n 1)
case "$path" in
  *CLAUDE.md*|*rules*|*MockTables*|*Tables*.json*)
    cat <<'EOF'
{"hookSpecificOutput":{"hookEventName":"PostToolUse","additionalContext":"[노션 동기화] 방금 기획/규칙/테이블 파일을 수정했다. 기획 내용(수치, 기능, 규칙, 기술 결정)이 바뀌었다면 .claude/rules/notion-spec.md 절차대로 노션 기획서의 해당 절을 고치고 '변경 이력'에 한 줄 추가한 뒤 사용자에게 보고한다. 단순 오타/서식 수정이면 생략한다."}}
EOF
    ;;
esac
exit 0
