# Non-Functional Requirements (NFR)
**Project:** AI Coach
**Version:** 1.0
**Date:** 2026-03-27

---

## 1. Performance

| ID | Requirement | Target |
|---|---|---|
| NFR-PRF-01 | API response time (non-AI endpoints) | < 500ms p95 |
| NFR-PRF-02 | Time from audio upload to status = ready | < 3 minutes for 30-min audio |
| NFR-PRF-03 | Coaching feedback generation time | < 30 seconds |
| NFR-PRF-04 | Session list load time | < 1 second |

## 2. Scalability

| ID | Requirement |
|---|---|
| NFR-SCA-01 | System supports up to 10 concurrent users without degradation |
| NFR-SCA-02 | Architecture must support scaling to 100 users by changing SKU sizes only (no redesign) |
| NFR-SCA-03 | Ingestion pipeline is async and queue-based — handles burst uploads gracefully |

## 3. Availability

| ID | Requirement |
|---|---|
| NFR-AVL-01 | Target uptime: 99% (best effort, personal project) |
| NFR-AVL-02 | Planned maintenance windows communicated 24h in advance |
| NFR-AVL-03 | Failed ingestion jobs are retried up to 3 times with exponential backoff |

## 4. Security

| ID | Requirement |
|---|---|
| NFR-SEC-01 | All API endpoints require valid JWT (except /auth/register and /auth/login) |
| NFR-SEC-02 | Passwords stored as bcrypt hashes (min cost factor 12) |
| NFR-SEC-03 | All secrets stored in Azure Key Vault — no secrets in code or config files |
| NFR-SEC-04 | All data encrypted at rest (Azure managed keys) |
| NFR-SEC-05 | All traffic over HTTPS/TLS 1.2+ |
| NFR-SEC-06 | Audio files in Blob Storage are private — accessed via SAS tokens only |
| NFR-SEC-07 | Row-level data isolation: users cannot query other users' data |
| NFR-SEC-08 | API rate limiting: 100 requests/minute per user |

## 5. Cost

| ID | Requirement |
|---|---|
| NFR-CST-01 | Total Azure + API spend must not exceed $50/mo for 10 users |
| NFR-CST-02 | Per-user monthly cost should not exceed $5 at 10-user scale |
| NFR-CST-03 | All compute must scale to zero when idle |

## 6. Observability

| ID | Requirement |
|---|---|
| NFR-OBS-01 | All LLM calls traced in Langfuse (token count, latency, input/output) |
| NFR-OBS-02 | Application logs shipped to Azure Monitor |
| NFR-OBS-03 | Ingestion pipeline job status observable via API |
| NFR-OBS-04 | Structured logging (JSON) throughout |

## 7. Maintainability

| ID | Requirement |
|---|---|
| NFR-MNT-01 | AI service (embeddings, coaching) must be behind an interface — swappable without code changes |
| NFR-MNT-02 | Infrastructure fully defined in Terraform (no manual Azure portal changes) |
| NFR-MNT-03 | All architectural decisions documented as ADRs |
| NFR-MNT-04 | Docker Compose available for full local development without Azure dependencies |
