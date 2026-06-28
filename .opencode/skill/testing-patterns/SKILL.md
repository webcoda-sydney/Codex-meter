---
name: testing-patterns
description: Testing patterns for WebCoda projects. Use when writing xUnit tests for .NET APIs, Vitest/React Testing Library tests for React/Next.js, integration tests, or setting up test infrastructure. Covers unit tests, integration tests, and test organisation.
---

# Testing Patterns (WebCoda)

## .NET — xUnit

### Unit Test Structure

```csharp
// Tests/Unit/Services/ItemServiceTests.cs
public class ItemServiceTests
{
    private readonly Mock<IItemRepository> _repositoryMock;
    private readonly ItemService _sut; // System Under Test

    public ItemServiceTests()
    {
        _repositoryMock = new Mock<IItemRepository>();
        _sut = new ItemService(_repositoryMock.Object, Mock.Of<ILogger<ItemService>>());
    }

    [Fact]
    public async Task GetByIdAsync_WhenItemExists_ReturnsDto()
    {
        // Arrange
        var item = new Item { Id = 1, Name = "Test Item", CategoryId = 1 };
        _repositoryMock
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(item);

        // Act
        var result = await _sut.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Name.Should().Be("Test Item");
    }

    [Fact]
    public async Task GetByIdAsync_WhenItemNotFound_ReturnsNull()
    {
        _repositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Item?)null);

        var result = await _sut.GetByIdAsync(99);

        result.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("a")]      // too short
    [InlineData(null)]
    public async Task CreateAsync_WithInvalidName_ThrowsValidationException(string? name)
    {
        var request = new CreateItemRequest { Name = name! };

        await _sut.Invoking(s => s.CreateAsync(request))
            .Should().ThrowAsync<ValidationException>();
    }
}
```

### Integration Tests with WebApplicationFactory

```csharp
// Tests/Integration/ItemsApiTests.cs
public class ItemsApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ItemsApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Replace DB with in-memory SQLite for tests
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                    if (descriptor != null) services.Remove(descriptor);

                    services.AddDbContext<AppDbContext>(options =>
                        options.UseInMemoryDatabase("TestDb"));
                });
            })
            .CreateClient();
    }

    [Fact]
    public async Task GetItems_ReturnsOkWithList()
    {
        var response = await _client.GetAsync("/api/items");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = await response.Content.ReadFromJsonAsync<List<ItemDto>>();
        items.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateItem_WithValidData_Returns201()
    {
        var request = new CreateItemRequest { Name = "New Item", CategoryId = 1 };

        var response = await _client.PostAsJsonAsync("/api/items", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var item = await response.Content.ReadFromJsonAsync<ItemDto>();
        item!.Name.Should().Be("New Item");
    }
}
```

### Test Builders (for complex objects)

```csharp
// Test builders reduce test setup boilerplate
public class ItemBuilder
{
    private int _id = 1;
    private string _name = "Test Item";
    private int _categoryId = 1;
    private bool _isActive = true;

    public ItemBuilder WithId(int id) { _id = id; return this; }
    public ItemBuilder WithName(string name) { _name = name; return this; }
    public ItemBuilder WithCategoryId(int id) { _categoryId = id; return this; }
    public ItemBuilder AsInactive() { _isActive = false; return this; }

    public Item Build() => new()
    {
        Id = _id,
        Name = _name,
        CategoryId = _categoryId,
        IsActive = _isActive,
        CreatedAt = DateTime.UtcNow,
    };
}

// Usage
var item = new ItemBuilder().WithName("Special Item").AsInactive().Build();
```

### NuGet Packages for Testing

| Package | Purpose |
|---------|---------|
| `xunit` | Test framework |
| `Moq` | Mocking |
| `FluentAssertions` | Readable assertions |
| `Microsoft.AspNetCore.Mvc.Testing` | WebApplicationFactory |
| `Microsoft.EntityFrameworkCore.InMemory` | In-memory DB for tests |

---

## TypeScript — Vitest + React Testing Library

### Unit Test (hook or utility)

```ts
// hooks/__tests__/useCounter.test.ts
import { renderHook, act } from '@testing-library/react';
import { describe, it, expect } from 'vitest';
import { useCounter } from '../useCounter';

describe('useCounter', () => {
    it('initialises with default value', () => {
        const { result } = renderHook(() => useCounter());
        expect(result.current.count).toBe(0);
    });

    it('increments count', () => {
        const { result } = renderHook(() => useCounter(5));

        act(() => result.current.increment());

        expect(result.current.count).toBe(6);
    });
});
```

### Component Test

```tsx
// components/__tests__/ItemCard.test.tsx
import { render, screen, fireEvent } from '@testing-library/react';
import { describe, it, expect, vi } from 'vitest';
import { ItemCard } from '../ItemCard';

const mockItem = { id: 1, name: 'Test Item', status: 'active' as const };

describe('ItemCard', () => {
    it('renders item name', () => {
        render(<ItemCard item={mockItem} />);
        expect(screen.getByText('Test Item')).toBeInTheDocument();
    });

    it('calls onDelete when delete button clicked', () => {
        const onDelete = vi.fn();
        render(<ItemCard item={mockItem} onDelete={onDelete} />);

        fireEvent.click(screen.getByRole('button', { name: /delete/i }));

        expect(onDelete).toHaveBeenCalledWith(1);
    });

    it('shows inactive badge when status is inactive', () => {
        const inactiveItem = { ...mockItem, status: 'inactive' as const };
        render(<ItemCard item={inactiveItem} />);

        expect(screen.getByText(/inactive/i)).toBeInTheDocument();
    });
});
```

### API Mock with MSW

```ts
// tests/mocks/handlers.ts
import { http, HttpResponse } from 'msw';

export const handlers = [
    http.get('/api/items', () =>
        HttpResponse.json([
            { id: 1, name: 'Item One' },
            { id: 2, name: 'Item Two' },
        ])
    ),

    http.post('/api/items', async ({ request }) => {
        const body = await request.json() as CreateItemDto;
        return HttpResponse.json({ id: 3, ...body }, { status: 201 });
    }),

    http.get('/api/items/:id', ({ params }) => {
        const { id } = params;
        if (id === '999') return HttpResponse.json(null, { status: 404 });
        return HttpResponse.json({ id: Number(id), name: 'Item' });
    }),
];

// tests/setup.ts
import { setupServer } from 'msw/node';
import { handlers } from './mocks/handlers';

export const server = setupServer(...handlers);

beforeAll(() => server.listen());
afterEach(() => server.resetHandlers());
afterAll(() => server.close());
```

### vitest.config.ts

```ts
import { defineConfig } from 'vitest/config';
import react from '@vitejs/plugin-react';
import path from 'path';

export default defineConfig({
    plugins: [react()],
    test: {
        environment: 'jsdom',
        globals: true,
        setupFiles: ['./tests/setup.ts'],
        coverage: {
            provider: 'v8',
            reporter: ['text', 'lcov'],
            exclude: ['node_modules', 'tests', '**/*.d.ts', '**/*.config.*'],
        },
    },
    resolve: {
        alias: { '@': path.resolve(__dirname, './src') },
    },
});
```

## Test Organisation

```
Tests/
├── Unit/
│   ├── Services/           # Service layer unit tests
│   └── Helpers/            # Pure function tests
├── Integration/
│   ├── Api/                # Full HTTP stack tests
│   └── Data/               # Repository + real DB tests
└── Shared/
    ├── Builders/           # Test data builders
    └── Fixtures/           # Shared test fixtures
```

## Test Naming Convention

```
// .NET
MethodName_WhenCondition_ExpectedResult
GetByIdAsync_WhenItemExists_ReturnsDto
CreateAsync_WithInvalidName_ThrowsValidationException

// TypeScript
describe('ComponentName / functionName')
  it('does something when condition')
  it('renders error state when fetch fails')
```
