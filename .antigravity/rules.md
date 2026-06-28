# Antigravity Rules — CodexMeter

Google Antigravity auto-detects the root [`AGENTS.md`](../AGENTS.md). Read it first — it holds the authoritative project context, architecture, build commands, agent roles, skills, and WebCoda standards.

## Quick reference

- **Project**: CodexMeter — Windows WPF desktop app (.NET 10), monitors OpenAI Codex usage/rate limits from the system tray.
- **Build**: `dotnet build CodexMeter\CodexMeter.csproj`
- **Run**: `dotnet run --project CodexMeter\CodexMeter.csproj`
- **Pattern**: MVVM via `CommunityToolkit.Mvvm` (`[ObservableProperty]`, `[RelayCommand]`). Tray via `Hardcodet.NotifyIcon.Wpf`.

## Agent roles to emulate

Antigravity uses rules, not per-agent files. When a task matches one of these specialities, apply the corresponding focus:

- **csharp-developer** — .NET / C# / WPF implementation (default lens for this repo)
- **debugger** — diagnosing crashes, WPF binding errors, HTTP failures
- **code-reviewer / code-quality-auditor** — review changes for best practice & architecture
- **test-engineer** — xUnit testing strategies
- **performance-profiler** — startup, UI-thread, and HTTP performance
- **security-auditor** — token/credential handling and secret hygiene

## Skills

Skill knowledge (markdown + scripts) for `git-commit-helper`, `webcoda-code-standards`, `testing-patterns`, `skill-creator`, `pdf-processing`, `xlsx`, `docx` is available under `../.claude/skills/` and `../.opencode/skill/`. Reference them when a relevant task arises.

## Standards

Australian English; DD/MM/YYYY; AUD; AEST/AEDT. Stack defaults: .NET, SQL Server/SQL Azure, Azure, React/Next.js + TypeScript. Never commit secrets/API tokens.
