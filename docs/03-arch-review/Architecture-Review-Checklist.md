# Architecture Review Checklist
**Project:** AI Coach
**Version:** 1.0
**Date:** 2026-03-27
**Reviewer:** TBD

---

## 1. Reliability

| # | Check | Status | Notes |
|---|---|---|---|
| R1 | Single points of failure identified | ⏳ | PostgreSQL has no HA at B1ms — acceptable for MVP |
| R2 | Retry logic on ingestion pipeline | ⏳ | 3 retries with exponential backoff required |
| R3 | Failed jobs observable and alertable | ⏳ | Via Azure Monitor |
| R4 | Graceful degradation if Azure OpenAI unavailable | ⏳ | Return 503 with retry-after header |
| R5 | Database connection pooling configured | ⏳ | EF Core + Npgsql pooling |

## 2. Security

| # | Check | Status | Notes |
|---|---|---|---|
| S1 | No secrets in source code or config files | ⏳ | All in Azure Key Vault |
| S2 | JWT signing key rotatable without downtime | ⏳ | Stored in Key Vault |
| S3 | Blob audio files not publicly accessible | ⏳ | SAS token access only |
| S4 | SQL injection prevented | ⏳ | EF Core parameterized queries |
| S5 | User data isolation enforced at query level | ⏳ | user_id filter on every query |
| S6 | CORS configured restrictively | ⏳ | Only allow Static Web Apps origin |
| S7 | Dependency scanning in CI pipeline | ⏳ | |
| S8 | Container images scanned for vulnerabilities | ⏳ | ACR vulnerability scanning |

## 3. Cost

| # | Check | Status | Notes |
|---|---|---|---|
| C1 | All compute scales to zero when idle | ✅ | Container Apps Consumption plan |
| C2 | Monthly cost estimate documented | ✅ | ~$35-50/mo |
| C3 | Per-user usage limits implemented | ⏳ | Prevents runaway Azure OpenAI costs |
| C4 | Blob storage lifecycle policy set | ⏳ | Move old audio to Archive tier after 90 days |
| C5 | Azure cost alerts configured in Terraform | ⏳ | Alert at $40/mo |

## 4. Operability

| # | Check | Status | Notes |
|---|---|---|---|
| O1 | All infrastructure defined in Terraform | ⏳ | No manual portal changes |
| O2 | Local dev works via Docker Compose only | ⏳ | No Azure required for local dev |
| O3 | Structured logging (JSON) throughout | ⏳ | |
| O4 | Health check endpoints on API and Worker | ⏳ | /health/live + /health/ready |
| O5 | LLM calls traced in Langfuse | ⏳ | Tokens, latency, prompts |
| O6 | Database migrations automated (EF Core) | ⏳ | Run on startup |
| O7 | CI/CD pipeline defined | ⏳ | GitHub Actions |

## 5. AI-Specific

| # | Check | Status | Notes |
|---|---|---|---|
| A1 | LLM outputs are structured (JSON mode / tool use) | ⏳ | Prevents unparseable responses |
| A2 | Prompt versions tracked | ⏳ | Stored in code, versioned with git |
| A3 | Token limits validated before API call | ⏳ | Prevents context overflow errors |
| A4 | Embedding model version pinned | ⏳ | Model drift changes vector space |
| A5 | RAG retrieval quality measurable | ⏳ | Langfuse evals |
| A6 | AI service interfaces are swappable | ✅ | ICoachingService, IEmbeddingService |

## 7. API Governance (APIM)

| # | Check | Status | Notes |
|---|---|---|---|
| G1 | APIM Consumption tier provisioned in Terraform | ⏳ | |
| G2 | Container App ingress set to internal (not public) | ⏳ | APIM is the only public entry point |
| G3 | JWT validation policy configured in APIM | ⏳ | Defense-in-depth: also validated in app |
| G4 | Rate limiting policy configured (100 req/min/user) | ⏳ | Keyed by Authorization header |
| G5 | CORS policy configured — Static Web Apps origin only | ⏳ | Remove CORS from app config |
| G6 | API versioning defined as APIM version set (v1) | ⏳ | Path-based versioning |
| G7 | Developer Portal published and accessible | ⏳ | Auto-generated from OpenAPI spec |
| G8 | OpenAPI spec imported into APIM from Swagger | ⏳ | Enables developer portal docs |
| G9 | APIM logs forwarded to Azure Monitor | ⏳ | Unified observability |
| G10 | Subscription keys disabled — JWT-only auth | ⏳ | APIM subscription keys not used |

## 6. Scalability

| # | Check | Status | Notes |
|---|---|---|---|
| SC1 | Ingestion pipeline is async (no blocking uploads) | ✅ | In-process channel → IHostedService |
| SC2 | Scale path to 100 users documented | ✅ | ADR-003 |
| SC3 | Database indexes on hot query paths | ⏳ | user_id, session_id, created_at |
| SC4 | pgvector index type chosen (IVFFlat vs HNSW) | ⏳ | HNSW preferred for recall quality |

---

## Open Questions for Review

1. ~~Should the Worker be a separate Container App or run in-process with the API?~~ **Resolved:** Separate Container App — independent scaling, crash isolation. ADR-005.
2. ~~Is an in-process channel sufficient for the job queue, or should we use Azure Storage Queue for durability?~~ **Resolved:** Azure Storage Queue — durable, survives restarts, ~$0 cost. ADR-005.
3. ~~Do we need soft-delete on sessions for audit trail?~~ **Resolved:** Soft delete with 7-day retention. Warn user at day 5, hard delete at day 7. Email notification on deletion.
4. ~~Should audio files be deleted from Blob after transcription to save cost?~~ **Resolved:** Retain audio files. Phase 2 will use audio for timestamped citations in feedback (link feedback to specific audio moments).
