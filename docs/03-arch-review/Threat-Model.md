# Threat Model (STRIDE)

**Project:** AI Coach
**Version:** 1.0
**Date:** 2026-03-27
**Methodology:** STRIDE

---

## Assets to Protect

| Asset | Sensitivity | Why |
|---|---|---|
| Audio recordings | High | Personal voice data, interview content |
| Transcripts | High | Reveals career situation, target companies |
| Coaching feedback | Medium | Personal performance data |
| JWT tokens | High | Full account access if compromised |
| Azure OpenAI API key | Critical | Runaway cost if leaked |
| User credentials | High | Account takeover |
| pgvector embeddings | Low | Derived data, not directly readable |

---

## STRIDE Analysis

### S — Spoofing

| Threat | Component | Mitigation |
|---|---|---|
| Attacker impersonates a user | API | JWT validation on all endpoints. Short expiry (1h) + refresh tokens. |
| Attacker replays a stolen JWT | APIM + API | JWT `exp` claim enforced. Signing key in Key Vault, rotatable. |
| Attacker calls Worker directly | Worker | Worker has no public ingress — internal Container App only. |

### T — Tampering

| Threat | Component | Mitigation |
|---|---|---|
| Attacker modifies audio in Blob | Blob Storage | Private container — SAS tokens scoped to single blob, short TTL (15 min). |
| Attacker tampers with queue messages | Storage Queue | Message includes `userId` — Worker validates against DB session ownership. |
| SQL injection via API inputs | PostgreSQL | EF Core parameterized queries throughout. No raw SQL. |
| Attacker modifies another user's session | API | `user_id` filter on every query — enforced at repository layer, not controller. |

### R — Repudiation

| Threat | Component | Mitigation |
|---|---|---|
| User denies uploading content | Blob + DB | Audit log: `created_by`, `created_at`, `audio_url` stored immutably on session record. |
| No trace of LLM calls | Azure OpenAI | Langfuse traces every prompt/response with timestamp and token count. |

### I — Information Disclosure

| Threat | Component | Mitigation |
|---|---|---|
| User A accesses User B's sessions | API | `user_id` row-level filter on all session/chunk/feedback queries. Integration tests verify 403. |
| Audio files publicly accessible | Blob Storage | Container access = Private. All access via SAS tokens with 15-min TTL. |
| Secrets in logs | API / Worker | Structured logging policy: never log Authorization headers, connection strings, or transcript content at Info level. |
| Stack traces exposed to client | API | Global exception middleware returns RFC 7807 problem details — no stack traces in production responses. |
| Azure OpenAI key in environment | Container Apps | Secrets fetched from Key Vault via Managed Identity at startup — never in env vars or config files. |

### D — Denial of Service

| Threat | Component | Mitigation |
|---|---|---|
| Flood API with requests | APIM | Rate limiting: 100 req/min per user via `rate-limit-by-key` policy. |
| Upload huge audio files | API | Max file size: 500MB enforced at APIM and API middleware. |
| Exhaust Azure OpenAI quota | Worker | Per-user monthly audio minute cap enforced before queuing. Hard cap blocks new uploads. |
| Flood coaching queue | Worker | Coaching requests throttled: one pending coaching job per session at a time (409 if duplicate). |

### E — Elevation of Privilege

| Threat | Component | Mitigation |
|---|---|---|
| User accesses admin endpoints | API | Admin role claim in JWT required for `/admin/*` routes. Separate user role claim. |
| Container App accesses other Azure resources | Azure | Managed Identity with minimum required RBAC roles only (no Owner/Contributor). |
| Worker escalates via poison message | Worker | Messages validated against DB before processing — malformed messages moved to poison queue, not executed. |

---

## RBAC — Managed Identity Permissions

| Identity | Resource | Role |
|---|---|---|
| API Container App | Key Vault | Key Vault Secrets User |
| API Container App | Blob Storage | Storage Blob Data Contributor |
| API Container App | Storage Queue | Storage Queue Data Message Sender |
| API Container App | PostgreSQL | DB user (limited to app schema) |
| Worker Container App | Key Vault | Key Vault Secrets User |
| Worker Container App | Blob Storage | Storage Blob Data Reader |
| Worker Container App | Storage Queue | Storage Queue Data Message Processor |
| Worker Container App | Azure OpenAI | Cognitive Services OpenAI User |
| Worker Container App | PostgreSQL | DB user (limited to app schema) |

---

## Residual Risks

| Risk | Likelihood | Impact | Accepted? |
|---|---|---|---|
| Azure OpenAI key leaked via misconfiguration | Low | Critical | No — Key Vault + Managed Identity mitigates. Monitor with Key Vault access logs. |
| Insider threat (admin access) | Very Low | High | Yes — personal project, single owner |
| PostgreSQL B1ms has no HA | Medium | Medium | Yes — accepted for MVP, revisit at scale |
| Langfuse receives prompt data (3rd party) | Medium | Medium | Yes — prompts contain transcript excerpts. Review Langfuse data policy. Consider self-hosted. |
