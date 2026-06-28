---
description: Search project agents by keyword, capability, or tool requirements.
agent: build
---

# Search Agents

Search for agents by keyword or capability.

## Search Query
$ARGUMENTS

## Instructions

1. Parse the search query (keywords, tool requirements, category filters).
2. Read all `.opencode/agent/*.md` files; extract frontmatter (name, description).
3. Match against the search criteria and display results with relevance.

## Search Tips
- Keyword: `/opencode:search-agents security`
- By tool: `/opencode:search-agents tool:Bash`