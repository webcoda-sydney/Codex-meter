---
name: webcoda-code-standards
description: WebCoda coding standards, naming conventions, folder structures, PR checklist, and commit message format. Use when setting up a new project, reviewing code quality, or onboarding new developers to WebCoda conventions.
---

# WebCoda Code Standards

## Naming Conventions

### C# / .NET
```
PascalCase:   Classes, interfaces (IMyService), methods, properties, events
camelCase:    Local variables, parameters, private fields (_prefixed: _myField)
SCREAMING:    Constants (MAX_RETRY_COUNT) or use PascalCase (MaxRetryCount)
```

```csharp
// ✅ Correct
public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;

    public async Task<OrderDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const int maxRetries = 3;
        var order = await _repository.GetByIdAsync(id, ct);
        return MapToDto(order);
    }
}

// ❌ Avoid
public class orderService { }          // lowercase class
public async Task GetById(int Id) { }  // param should be camelCase
```

### TypeScript / React
```
PascalCase:   Components, interfaces, types, enums, classes
camelCase:    Variables, functions, hooks (useMyHook), object keys
kebab-case:   File names (user-profile.tsx), CSS classes, URL slugs
SCREAMING:    True constants / env vars (API_BASE_URL)
```

```tsx
// ✅ Correct
// File: components/features/user-profile/UserProfileCard.tsx
interface UserProfileCardProps {
    userId: number;
    showActions?: boolean;
}

export function UserProfileCard({ userId, showActions }: UserProfileCardProps) {
    const { data: user } = useUser(userId);
    return <div className="user-profile-card">{user?.name}</div>;
}
```

## Folder Structure

### .NET Solution
```
MyProject/
├── MyProject.Api/
│   ├── Controllers/
│   ├── Middleware/
│   ├── Extensions/         # IServiceCollection extension methods
│   └── Program.cs
├── MyProject.Core/
│   ├── Models/             # Domain models / entities
│   ├── DTOs/               # Data transfer objects
│   ├── Interfaces/
│   └── Services/
├── MyProject.Infrastructure/
│   ├── Data/
│   │   ├── Configurations/ # IEntityTypeConfiguration<T>
│   │   ├── Migrations/
│   │   └── AppDbContext.cs
│   ├── Repositories/
│   └── Services/           # External service integrations
└── MyProject.Tests/
    ├── Unit/
    └── Integration/
```

### Next.js / React
```
src/
├── app/                    # Next.js App Router pages
├── components/
│   ├── ui/                 # Generic: Button, Input, Card, Modal
│   └── features/           # Feature-specific components
│       └── orders/
│           ├── OrderList.tsx
│           ├── OrderCard.tsx
│           └── CreateOrderForm.tsx
├── hooks/                  # Custom React hooks
├── lib/
│   ├── api.ts              # Typed API client
│   ├── utils.ts
│   └── schemas.ts          # Zod schemas
├── providers/              # React context providers
└── types/
    └── index.ts            # Shared TypeScript types
```

## Commit Message Format

Follow Conventional Commits:

```
<type>(<scope>): <short summary>

[optional body]

[optional footer]
```

**Types:**
| Type | Use for |
|------|---------|
| `feat` | New feature |
| `fix` | Bug fix |
| `refactor` | Code change without feature/fix |
| `test` | Adding or updating tests |
| `docs` | Documentation only |
| `chore` | Build process, tooling, dependencies |
| `perf` | Performance improvement |
| `style` | Formatting (no logic change) |

**Examples:**
```
feat(orders): add bulk status update endpoint
fix(auth): resolve token refresh race condition
refactor(items): extract item validation to service layer
test(orders): add integration tests for checkout flow
chore(deps): upgrade EF Core to 8.0.3
```

## PR Checklist

### Before Raising PR
- [ ] Branch name follows `feature/`, `fix/`, `chore/` prefix
- [ ] All tests pass locally
- [ ] No debug code, commented-out code, or `console.log` left in
- [ ] No hardcoded secrets, connection strings, or API keys
- [ ] New code has unit tests for business logic
- [ ] Breaking changes noted in PR description

### Code Quality
- [ ] Methods/functions are focused and < 50 lines
- [ ] No magic numbers (use named constants)
- [ ] Error handling in place (no swallowed exceptions)
- [ ] Async code uses `CancellationToken` or cleanup on unmount
- [ ] Database queries use `AsNoTracking()` for reads

### PR Description Template
```markdown
## Summary
Brief description of what this PR does.

## Changes
- List of changes made

## Testing
How was this tested? (unit tests, manual testing steps)

## Screenshots (if UI changes)

## Notes
Anything reviewers should be aware of.
```

## Code Review Standards

### Feedback Levels
- **Must fix**: Bugs, security issues, broken tests, major performance problems
- **Should fix**: Standards violations, maintainability concerns
- **Consider**: Suggestions, style preferences (author's call)

### Response Time
- PRs should be reviewed within 1 business day
- Author should address feedback or respond within 1 business day

## Linting & Formatting

### .NET (`.editorconfig`)
```ini
[*.cs]
indent_style = space
indent_size = 4
dotnet_style_qualification_for_field = false
csharp_prefer_braces = true:warning
```

### TypeScript (`.eslintrc` defaults)
```json
{
  "extends": ["next/core-web-vitals", "plugin:@typescript-eslint/recommended"],
  "rules": {
    "@typescript-eslint/no-explicit-any": "error",
    "@typescript-eslint/no-unused-vars": "error",
    "prefer-const": "error"
  }
}
```

## Language & Localisation

- **Australian English** in all code comments, variable names, user-facing strings
  - colour (not color), realise (not realize), organise (not organize)
  - behaviour, favour, honour, centre, analyse
- **Date format**: DD/MM/YYYY in UI, ISO 8601 (`2025-01-31`) in APIs/databases
- **Currency**: AUD (`$`) unless project specifies otherwise
- **Timezone**: Store UTC in database; convert to AEST/AEDT in UI
