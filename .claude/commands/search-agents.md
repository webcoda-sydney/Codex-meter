# Search Agents

Search for agents by keyword, capability, or tool requirements.

## Search Query

$ARGUMENTS

## Instructions

1. **Parse the search query**:
   - Keywords to search in name and description
   - Tool requirements (e.g., "needs WebSearch", "uses Bash")
   - Category filters (e.g., "security", "database", "frontend")

2. **Search agent files**:
   - Read all `.claude/agents/*.md` files
   - Extract frontmatter (name, description, tools)
   - Match against search criteria

3. **Search methods**:

   **By keyword** - Search name and description:
   ```
   /search-agents typescript
   /search-agents "code review"
   /search-agents optimization
   ```

   **By tool** - Find agents with specific tools:
   ```
   /search-agents tool:WebSearch
   /search-agents tool:Bash
   /search-agents tool:WebFetch
   ```

   **By capability** - Common capability searches:
   ```
   /search-agents can:test        â†’ qa-specialist, test-engineer, webapp-testing
   /search-agents can:deploy      â†’ devops-engineer, vercel-deployment-specialist
   /search-agents can:audit       â†’ security-auditor, code-quality-auditor
   /search-agents can:research    â†’ web-researcher, technical-researcher
   /search-agents can:database    â†’ database-architect, sql-pro, nosql-specialist
   ```

4. **Display results** with relevance:

## Output Format

```
ðŸ” AGENT SEARCH RESULTS
=======================

Query: "[search term]"
Found: X agents

ðŸ“Œ EXACT MATCHES
----------------
typescript-pro
  â””â”€ Write idiomatic TypeScript with advanced type system features...
     Tools: Read, Write, Edit, Bash

ðŸ“Ž PARTIAL MATCHES
------------------
frontend-developer
  â””â”€ Enterprise-grade frontend specialist with expertise in React, Vue.js...
     Tools: Read, Write, Edit, MultiEdit, Bash, Grep, Glob, LS, TodoWrite
     Match: description contains "TypeScript"

fullstack-developer
  â””â”€ Build complete web applications with seamless integration...
     Tools: Read, Write, Edit, MultiEdit, Bash, Grep, Glob, LS, TodoWrite
     Match: description contains "TypeScript"

ðŸ’¡ Suggestions:
- Try `/search-agents tool:Edit` to find agents that can edit files
- Try `/search-agents can:frontend` to find frontend-related agents
```

## Search Tips

| Search Type | Example | Finds |
|-------------|---------|-------|
| Keyword | `/search-agents security` | Agents with "security" in name/description |
| Tool | `/search-agents tool:WebSearch` | Agents that can search the web |
| Capability | `/search-agents can:test` | Agents related to testing |
| Multiple | `/search-agents react typescript` | Agents matching both terms |
