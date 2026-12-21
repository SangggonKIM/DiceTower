#!/bin/sh
# SessionStart: 노션 기획서를 기획 원본으로 쓰도록 매 세션 컨텍스트에 주입한다.
cat <<'EOF'
{"hookSpecificOutput":{"hookEventName":"SessionStart","additionalContext":"[기획 원본] 기능 구현/밸런스/규칙 작업 전에 노션 기획서(https://app.notion.com/p/43dfd17a6b318083bc49d84c4acbf91c)를 Notion MCP notion-fetch로 읽고 따른다. 작업 중 기획이 바뀌면 .claude/rules/notion-spec.md 절차대로 노션을 갱신한다."}}
EOF
