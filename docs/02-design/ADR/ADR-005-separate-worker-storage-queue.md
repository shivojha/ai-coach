# ADR-005: Separate Worker Container App + Azure Storage Queue

**Date:** 2026-03-27
**Status:** Accepted

## Context

The ingestion pipeline (transcription, chunking, embedding) is a long-running, CPU-heavy async workload. It needs to be decoupled from the API request lifecycle. Two architectural decisions were evaluated together:

1. Where does the Worker run — in-process with the API or as a separate Container App?
2. How are jobs passed from the API to the Worker — in-process channel or a durable queue?

## Decision

- **Worker:** Separate Azure Container App (dedicated ingestion service)
- **Queue:** Azure Storage Queue (durable, polling-based)

## Architecture

```
API Container App
  POST /sessions
    → upload audio to Blob
    → INSERT session (status=pending)
    → PUT message to Storage Queue
    → return 202

Storage Queue
  → message: { sessionId, userId, audioUrl }
  → visibility timeout: 5 minutes (retry window)
  → max delivery count: 3 (then dead-letter)

Worker Container App
  → polls Storage Queue every 5 seconds
  → picks up message, processes pipeline
  → DELETE message on success
  → message reappears after timeout on failure (auto-retry)
```

## Rationale

### Why Separate Container App

| Concern | In-Process | Separate |
|---|---|---|
| CPU contention | Whisper competes with API threads | ✅ Isolated |
| Independent scaling | ❌ API and Worker scale together | ✅ Scale Worker on upload spike |
| Crash isolation | Worker failure can destabilize API | ✅ API unaffected |
| Resource profile | API: low CPU / Worker: high CPU | ✅ Can set different CPU limits |
| Cost delta | $0 | ~$0 (scale to zero) |

### Why Azure Storage Queue over In-Process Channel

| Concern | In-Process Channel | Storage Queue |
|---|---|---|
| Durability | ❌ Lost on process restart | ✅ Persisted |
| Cross-process | ❌ | ✅ |
| Retry on failure | Manual | ✅ Visibility timeout auto-retry |
| Dead-letter | Manual | ✅ Built-in |
| Cost | $0 | **~$0** ($0.004/10k ops) |
| Ops complexity | None | Minimal (1 Terraform resource) |

## Consequences

- **Positive:** Production-grade durability. Independent scaling. Clean separation of concerns. Strong portfolio signal.
- **Negative:** Polling introduces ~5s latency between upload and transcription start — acceptable for this use case.
- **Added resources:** `azurerm_storage_queue` in Terraform (`aicoach-ingestion-queue`).
- **Dead-letter strategy:** Failed messages (>3 attempts) moved to `aicoach-ingestion-queue-poison`. Alert fires to Azure Monitor. Manual requeue via admin endpoint.
