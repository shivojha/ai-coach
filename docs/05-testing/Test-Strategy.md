# Test Strategy
**Project:** AI Coach
**Version:** 1.0
**Date:** 2026-03-27

---

## 1. Test Pyramid

```mermaid
graph TB
    E2E["E2E Tests\n(Playwright)\nFew, slow, high confidence\nHappy path only"]
    INT["Integration Tests\n(xUnit + WebApplicationFactory + Testcontainers)\nAPI endpoints, DB queries, pipeline steps"]
    UNIT["Unit Tests\n(xUnit + Moq)\nDomain logic, chunking, prompt building, scoring"]

    UNIT --> INT --> E2E
```

| Layer | Tool | Scope | Speed |
|---|---|---|---|
| Unit | xUnit + Moq | Core domain logic | Fast (<1s each) |
| Integration | xUnit + Testcontainers (Postgres) | API, DB, pipeline | Medium (~5-30s) |
| E2E | Playwright | Critical user journeys | Slow (minutes) |

---

## 2. Unit Tests

Target: `AiCoach.Core` — all business logic with zero infrastructure dependencies.

| Area | What to test |
|---|---|
| Chunker | Correct chunk boundaries, overlap logic, edge cases (empty transcript, single sentence) |
| Prompt Builder | Correct prompt structure given different contexts |
| Feedback Parser | Structured JSON parsed correctly, handles missing fields gracefully |
| Usage Calculator | Correct soft/hard cap logic |
| Session Status Machine | Valid/invalid status transitions |

---

## 3. Integration Tests

Use **Testcontainers** for a real Postgres instance with pgvector — no mocking the DB.
Mock external services: Azure OpenAI, Azure Blob Storage (use interfaces).

| Area | What to test |
|---|---|
| POST /sessions | Returns 202, creates session record, enqueues job |
| GET /sessions/{id}/status | Returns correct status at each pipeline stage |
| Ingestion pipeline | Full run: transcript saved, chunks created, embeddings stored, status=ready |
| POST /sessions/{id}/coaching | Returns structured feedback, stores result |
| Auth | Register, login returns JWT, protected endpoints reject invalid tokens |
| Data isolation | User A cannot access User B's sessions (403) |
| Usage limits | Hard cap blocks new sessions when exceeded |

---

## 4. AI Quality Evals (Langfuse)

Not traditional tests — these evaluate LLM output quality over time.

| Eval | Method |
|---|---|
| Feedback relevance | Human rating (1-5) stored in Langfuse |
| RAG retrieval precision | Are retrieved chunks actually relevant to the query? |
| Score consistency | Same transcript → similar scores on repeat runs |
| Filler word detection accuracy | Compare to manual count on sample transcripts |

---

## 5. CI Test Pipeline

```mermaid
flowchart LR
    PR[Pull Request] --> UNIT[Unit Tests]
    UNIT --> INT[Integration Tests\nTestcontainers]
    INT --> BUILD[Docker Build]
    BUILD --> SCAN[Container Scan\nACR]
    SCAN --> MERGE[Merge to develop]
    MERGE --> E2E[E2E Tests\nStaging env]
    E2E --> PROD[Deploy to prod]
```
