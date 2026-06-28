# CodexMeter — Claude Code Instructions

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

- **MVVM**: `CommunityToolkit.Mvvm` — `[ObservableProperty]`, `[RelayCommand]`. ViewModels are the unit of logic; views are data-bound.
- **HTTP**: `ApiClient` talks to the Codex/OpenAI usage API; `AuthService` handles token storage/retrieval.
- **Tray**: `Hardcodet.NotifyIcon.Wpf` for system-tray presence.

## Available Agents (`.claude/agents/`)

Use the Task tool / delegate when a task matches a speciality:

| Agent | Use for |
|-------|---------|
| `csharp-developer` | .NET/C#/WPF implementation (primary for this repo) |
| `debugger` | Diagnosing crashes, binding errors, HTTP failures |
| `code-reviewer` | Best-practice review of changes |
| `code-quality-auditor` | Deeper quality / architecture audit |
| `test-engineer` | xUnit testing strategies (when a test project is added) |
| `performance-profiler` | Startup/UI-thread / HTTP perf analysis |
| `security-auditor` | Token/credential handling, secrets review |
| `typescript-pro` / `frontend-developer` / `ui-ux-designer` | Any future web/dashboard UI |

## Available Skills (`.claude/skills/<name>/SKILL.md`)

- `git-commit-helper` — conventional commit messages from staged diffs
- `webcoda-code-standards` — naming, folder structure, PR checklist
- `testing-patterns` — xUnit / .NET test patterns
- `skill-creator` — scaffold new skills
- `pdf-processing` / `xlsx` / `docx` — document generation/parsing

## Commands

- `/list-agents` — list the agents above
- `/search-agents <query>` — find agents by keyword/tool

## WebCoda Standards

- **Language**: Australian English (colour, realise, centre, organise, optimise)
- **Date**: DD/MM/YYYY · **Currency**: AUD · **Time zone**: AEST/AEDT
- **Stack defaults**: .NET / ASP.NET Core, SQL Server/SQL Azure, Microsoft Azure, React/Next.js + TypeScript
- Never commit secrets or API tokens. Treat credentials in `AuthService`/config as sensitive.
