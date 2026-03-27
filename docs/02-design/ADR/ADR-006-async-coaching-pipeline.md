# ADR-006: Async Coaching Pipeline

**Date:** 2026-03-27
**Status:** Accepted

## Context

The coaching analysis (POST /sessions/{id}/coaching) calls GPT-4o with a large prompt (transcript + RAG context). This typically takes 15–30 seconds. Two options:

1. **Synchronous** — HTTP request blocks until GPT-4o responds. Client waits 30s.
2. **Async** — Returns 202 immediately. Client polls for result. Same pattern as ingestion.

## Decision

**Async coaching pipeline** — mirrors the ingestion pipeline pattern using Azure Storage Queue.

## Architecture

```
POST /sessions/{id}/coaching
  → INSERT coaching_job (status=pending)
  → PUT message to coaching-queue
  → return 202 { jobId }

Worker polls coaching-queue
  → retrieve session + transcript
  → vector search (personal memory + knowledge base)
  → build augmented prompt
  → call GPT-4o
  → parse structured feedback
  → INSERT feedback record
  → UPDATE coaching_job status=ready

GET /sessions/{id}/coaching
  → if status=ready  → return feedback
  → if status=pending → return 202 with status
  → if status=failed  → return 500 with error detail
```

## Rationale

| Concern | Synchronous | Async |
|---|---|---|
| Client experience on slow GPT-4o | 30s blocking wait | Immediate 202, poll |
| Timeout risk (API gateway, browser) | High — APIM default timeout 30s | ✅ None |
| Retry on GPT-4o failure | Complex in-request | ✅ Queue visibility timeout |
| Consistency with ingestion pattern | Inconsistent | ✅ Uniform async pattern |
| Additional infrastructure | None | Storage Queue (already exists for ingestion) |

## Implementation Note

Reuse the **same Worker Container App** — add a second `IHostedService` that polls the coaching queue. No new container needed.

Two queues, one worker:
- `aicoach-ingestion-queue` → `IngestionWorkerService`
- `aicoach-coaching-queue` → `CoachingWorkerService`

## Consequences

- **Positive:** No timeout issues. Consistent async pattern. Leverages existing queue infrastructure.
- **Negative:** Slightly more complex client polling logic in React frontend.
- **Frontend impact:** After requesting coaching, poll `GET /sessions/{id}/coaching` every 3s until `status=ready`.
