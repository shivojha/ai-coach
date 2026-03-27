# Data Flow Diagram

**Project:** AI Coach
**Version:** 1.0
**Date:** 2026-03-27

---

## PII Inventory

| Data Element | Classification | Stored Where | Retention |
|---|---|---|---|
| Email address | PII | PostgreSQL (users) | Until account deletion |
| Password hash | Sensitive | PostgreSQL (users) | Until account deletion |
| Audio recording | Sensitive PII | Azure Blob Storage | Retained (Phase 2 citations) |
| Transcript text | Sensitive PII | PostgreSQL (sessions) | Soft delete → hard delete after 7 days |
| Coaching feedback | Personal data | PostgreSQL (feedback) | Follows session lifecycle |
| Vector embeddings | Derived (non-PII) | PostgreSQL (chunks) | Follows session lifecycle |
| Name / target role | PII | PostgreSQL (users) | Until account deletion |
| LLM prompt traces | Contains transcript excerpts | Langfuse (3rd party) | Per Langfuse retention policy |

---

## Data Flow — Ingestion

```mermaid
flowchart TD
    USER([User]) -->|Audio file + metadata\nHTTPS/TLS| APIM[APIM]
    APIM -->|Forwarded request| API[API Container App]

    API -->|Raw audio binary\nAzure SDK| BLOB[(Blob Storage\nPrivate container)]
    API -->|Session record\npending status| PG[(PostgreSQL)]
    API -->|sessionId message| SQ[(Storage Queue)]

    WORKER[Worker Container App] -->|Poll messages| SQ
    WORKER -->|Download audio\nSAS token 15min TTL| BLOB
    WORKER -->|Audio bytes| WHISPER[Azure OpenAI\nWhisper]
    WHISPER -->|Transcript text| WORKER
    WORKER -->|Transcript + status| PG
    WORKER -->|Chunk text| ADA[Azure OpenAI\nada-002]
    ADA -->|Embeddings vector| WORKER
    WORKER -->|Chunks + vectors| PG

    style BLOB fill:#f9f,stroke:#333
    style PG fill:#f9f,stroke:#333
    style WHISPER fill:#bbf,stroke:#333
    style ADA fill:#bbf,stroke:#333
```

---

## Data Flow — Coaching

```mermaid
flowchart TD
    USER([User]) -->|POST coaching request\nHTTPS/TLS| APIM[APIM]
    APIM --> API[API Container App]

    API -->|Queue coaching job| SQ[(Storage Queue)]
    API -->|202 Accepted| USER

    WORKER[Worker Container App] -->|Poll| SQ
    WORKER -->|Fetch session + transcript| PG[(PostgreSQL)]
    WORKER -->|Embed query chunks| ADA[Azure OpenAI\nada-002]
    ADA -->|Query vectors| WORKER
    WORKER -->|Vector similarity search\nuser history + knowledge base| PG
    PG -->|Top-K relevant chunks| WORKER
    WORKER -->|Augmented prompt\ntranscript + RAG context| GPT[Azure OpenAI\nGPT-4o]
    GPT -->|Structured feedback JSON| WORKER
    WORKER -->|Store feedback| PG
    WORKER -->|Trace prompt + tokens| LF[Langfuse\n3rd party]

    USER -->|Poll GET /coaching| APIM
    APIM --> API
    API -->|Feedback result| USER

    style PG fill:#f9f,stroke:#333
    style LF fill:#ffa,stroke:#333
    style GPT fill:#bbf,stroke:#333
```

> ⚠️ **Note:** Langfuse receives prompt content which includes transcript excerpts (PII). Review Langfuse data retention policy. For stricter compliance, consider self-hosted Langfuse on Azure Container Apps.

---

## Data Residency

All data stored within **Azure East US** region:
- PostgreSQL, Blob Storage, Storage Queue, Key Vault, Container Apps — East US
- Azure OpenAI — East US deployment
- Langfuse — External (EU/US depending on plan). **Residual risk — see Threat Model.**

---

## Data Deletion Flow

```mermaid
flowchart LR
    REQ[User requests\nsession delete] --> SD[SET deleted_at = now\nSET delete_scheduled_at = +7 days]
    SD --> WARN[Day 5: Email warning\nAzure Communication Services]
    WARN --> HD[Day 7: Hard delete\nSession + Chunks + Feedback + Blob audio]
    HD --> AUDIT[Audit log: deleted_by\ntimestamp retained 90 days]
```
