# CodexMeter — Agent Instructions

> Shared instructions for **opencode**, **Google Antigravity**, and any other AGENTS.md-aware tooling. Claude Code uses `CLAUDE.md` (this file mirrors it).

CodexMeter is a Windows WPF desktop app (.NET 10) that monitors OpenAI Codex usage and rate limits from the system tray.

## Build & Run

```powershell
dotnet build CodexMeter\CodexMeter.csproj
dotnet run --project CodexMeter\CodexMeter.csproj
```

No test project yet. Target framework: `net10.0-windows`; WPF + nullable enabled.

## Architecture (MVVM)

```
CodexMeter/
├── Models/        POCOs / API response shapes (UsageModels, RateLimitResetModels)
├── Services/      ApiClient (HTTP), AuthService (credentials/auth)
├── ViewModels/    MainViewModel (CommunityToolkit.Mvvm source generators)
├── Views/         XAML views
├── MainWindow.*   Shell + tray icon (Hardcodet.NotifyIcon.Wpf)
└── App.xaml(.cs)  Startup, DI
```

- **MVVM**: `CommunityToolkit.Mvvm` — `[ObservableProperty]`, `[RelayCommand]`. Logic lives in ViewModels; views are data-bound.
- **HTTP**: `ApiClient` → Codex/OpenAI usage API; `AuthService` → token storage/retrieval.
- **Tray**: `Hardcodet.NotifyIcon.Wpf`.

## How each tool discovers agents & skills

This repo is wired for three toolchains. The same curated agent/skill set is available in each:

| Tool | Agents | Skills | Commands | Instructions |
|------|--------|--------|----------|---------------|
| **Claude Code** | `.claude/agents/*.md` | `.claude/skills/<name>/SKILL.md` | `.claude/commands/*.md` | `CLAUDE.md` |
| **opencode** | `.opencode/agent/*.md` | `.opencode/skill/<name>/SKILL.md` | `.opencode/command/*.md` | `AGENTS.md` (via `opencode.json`) |
| **Antigravity** | (rules-based — see below) | skills framework | — | `AGENTS.md` (root, auto-detected) + `.antigravity/rules.md` |

Antigravity has no per-agent file convention; it reads this root `AGENTS.md` automatically and applies `.antigravity/rules.md`.

## Agent roles available

Delegate or emulate these specialities when a task matches:

| Role | Use for |
|------|---------|
| csharp-developer | .NET/C#/WPF implementation (primary for this repo) |
| debugger | Crashes, WPF binding errors, HTTP failures |
| code-reviewer | Best-practice review |
| code-quality-auditor | Deeper quality / architecture audit |
| test-engineer | xUnit testing strategies (when a test project is added) |
| performance-profiler | Startup / UI-thread / HTTP perf |
| security-auditor | Token/credential handling, secrets review |
| typescript-pro / frontend-developer / ui-ux-designer | Any future web/dashboard UI |

## Skills available

`git-commit-helper`, `webcoda-code-standards`, `testing-patterns`, `skill-creator`, `pdf-processing`, `xlsx`, `docx`.
Each lives as `<tool-skills-dir>/<name>/SKILL.md`.

## WebCoda Standards

- **Language**: Australian English (colour, realise, centre, organise, optimise)
- **Date**: DD/MM/YYYY · **Currency**: AUD · **Time zone**: AEST/AEDT
- **Stack defaults**: .NET / ASP.NET Core, SQL Server/SQL Azure, Microsoft Azure, React/Next.js + TypeScript
- Never commit secrets or API tokens. Treat credentials in `AuthService`/config as sensitive.

## Sourcing

Agents, skills, and commands were curated from the WebCoda AI Toolkit (`E:\Dev\PP\webcoda-ai-toolkit`). To add more, copy additional files from `webcoda/agents/`, `webcoda/skills/`, or `webcoda/commands/` into the matching tool directories above.
