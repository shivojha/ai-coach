# Coding Standards
**Project:** AI Coach
**Version:** 1.0
**Date:** 2026-03-27

---

## 1. Project Conventions

- **.NET 9**, C# 13, nullable reference types enabled
- **Vertical slice** organization within API (feature folders, not layer folders)
- **Clean Architecture** layer boundaries: Core has zero Azure/EF dependencies
- All public interfaces defined in `AiCoach.Core` — implementations in `AiCoach.Infrastructure`

## 2. Naming

| Element | Convention | Example |
|---|---|---|
| Classes | PascalCase | `IngestionWorker` |
| Interfaces | `I` prefix | `IEmbeddingService` |
| Methods | PascalCase | `TranscribeAsync` |
| Private fields | `_camelCase` | `_dbContext` |
| Constants | PascalCase | `MaxChunkTokens` |
| DTOs / Requests | Suffix | `CreateSessionRequest` |
| Responses | Suffix | `SessionStatusResponse` |

## 3. Async

- All I/O methods are async — suffix `Async`
- Always pass `CancellationToken` through the call chain
- No `async void` — use `Task` or `IHostedService` patterns

## 4. Error Handling

- Use `Result<T>` pattern or custom domain exceptions — no raw exception throwing from services
- Global exception middleware in API maps exceptions to RFC 7807 problem details
- Never swallow exceptions silently — always log before handling

## 5. AI Service Pattern

All AI services follow this interface contract:

```csharp
// Core interface — no Azure dependencies
public interface IEmbeddingService
{
    Task<float[]> EmbedAsync(string text, CancellationToken ct = default);
}

// Infrastructure implementation
public class AzureOpenAiEmbeddingService : IEmbeddingService { ... }
```

## 6. Logging

- Structured logging via `Microsoft.Extensions.Logging` + Serilog
- JSON output format in production
- Log levels: `Information` for pipeline steps, `Warning` for retries, `Error` for failures
- Never log PII (transcript content, user email in non-debug environments)

## 7. Git Branching

```
main          ← production-ready
develop       ← integration branch
feature/*     ← new features
fix/*         ← bug fixes
infra/*       ← Terraform changes
```

- PRs required to merge into `develop` and `main`
- Commit message format: `type(scope): description`
  - e.g. `feat(ingestion): add chunk overlap logic`
  - e.g. `fix(api): return 403 on cross-user session access`

## 8. Testing Requirements

- Unit tests for all Core domain logic
- Integration tests for API endpoints (using `WebApplicationFactory`)
- No mocking of the database — use a real Postgres test container
- Test project naming: `AiCoach.{ProjectName}.Tests`
