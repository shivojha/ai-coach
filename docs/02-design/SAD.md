# System Architecture Document (SAD)

**Project:** AI Coach
**Version:** 1.0
**Date:** 2026-03-27
**Status:** Draft

---

## 1. System Context

```mermaid
C4Context
    title System Context — AI Coach

    Person(user, "User", "Job seeker practicing interviews")
    Person(admin, "Admin", "Knowledge base management")

    System(aicoach, "AI Coach", "Interview coaching platform — transcribes recordings, analyzes performance, delivers personalized feedback")

    System_Ext(azureopenai, "Azure OpenAI", "GPT-4o, Whisper, text-embedding-ada-002")
    System_Ext(langfuse, "Langfuse", "LLM observability and tracing")

    Rel(user, aicoach, "Upload recordings, view feedback", "HTTPS")
    Rel(admin, aicoach, "Manage knowledge base", "HTTPS")
    Rel(aicoach, azureopenai, "Transcription, embeddings, coaching", "HTTPS")
    Rel(aicoach, langfuse, "LLM traces and evals", "HTTPS")
```

---

## 2. Container Diagram

```mermaid
C4Container
    title Container Diagram — AI Coach

    Person(user, "User")

    Container(web, "Web App", "React / TypeScript", "SPA served from Azure Static Web Apps")
    Container(apim, "API Gateway", "Azure API Management (Consumption)", "Rate limiting, JWT validation, CORS, versioning, analytics")
    Container(api, "API", "ASP.NET Core Web API", "REST API — auth, sessions, feedback, users. Internal only.")
    Container(worker, "Worker", "ASP.NET Core / Separate Container App", "Async ingestion pipeline — transcribe, chunk, embed. Polls Storage Queue.")
    ContainerDb(queue, "Ingestion Queue", "Azure Storage Queue", "Durable job queue. Survives restarts. Auto-retry via visibility timeout.")

    ContainerDb(db, "Database", "Azure PostgreSQL Flexible + pgvector", "Sessions, users, chunks, embeddings, feedback")
    ContainerDb(blob, "Blob Storage", "Azure Blob Storage (Cool)", "Raw audio files (retained for Phase 2 audio citations)")

    System_Ext(azureopenai, "Azure OpenAI", "GPT-4o · Whisper · ada-002")
    System_Ext(langfuse, "Langfuse", "Observability")
    System_Ext(keyvault, "Azure Key Vault", "Secrets")

    Rel(user, web, "Uses", "HTTPS")
    Rel(web, apim, "REST calls", "HTTPS / JSON")
    Rel(apim, api, "Proxied request", "HTTPS (internal)")
    Rel(api, db, "Read/Write", "EF Core / TCP")
    Rel(api, blob, "Upload audio", "Azure SDK")
    Rel(api, queue, "PUT message (sessionId)", "Azure SDK")
    Rel(worker, queue, "Poll + DELETE on success", "Azure SDK")
    Rel(worker, blob, "Read audio", "Azure SDK")
    Rel(worker, azureopenai, "Transcribe, embed", "HTTPS")
    Rel(worker, db, "Write transcript, chunks, embeddings", "EF Core")
    Rel(api, azureopenai, "Coaching (GPT-4o)", "HTTPS")
    Rel(api, langfuse, "Trace LLM calls", "HTTPS")
    Rel(api, keyvault, "Fetch secrets at startup", "Azure SDK")
```

---

## 3. Ingestion Pipeline (Sequence)

```mermaid
sequenceDiagram
    actor User
    participant API as API (ASP.NET Core)
    participant Blob as Azure Blob Storage
    participant Queue as Azure Storage Queue
    participant Worker as Worker (Separate Container App)
    participant Whisper as Azure OpenAI Whisper
    participant Embedding as Azure OpenAI ada-002
    participant DB as PostgreSQL + pgvector

    User->>API: POST /sessions (audio file + metadata)
    API->>DB: INSERT session (status=pending)
    API->>Blob: Upload audio file
    API->>Queue: PUT message {sessionId, audioUrl}
    API-->>User: 202 Accepted {sessionId}

    Note over Queue,Worker: Worker polls every 5s. Message reappears after 5min timeout on failure (max 3 retries).

    Queue->>Worker: Poll → receive message
    Worker->>DB: UPDATE status=transcribing
    Worker->>Blob: Download audio
    Worker->>Whisper: Transcribe(audio)
    Whisper-->>Worker: transcript text
    Worker->>DB: UPDATE transcript, status=embedding

    loop For each chunk
        Worker->>Embedding: Embed(chunkText)
        Embedding-->>Worker: vector[1536]
        Worker->>DB: INSERT chunk + vector
    end

    Worker->>DB: UPDATE status=ready
    Worker->>Queue: DELETE message (commit success)
    Worker-->>User: (status pollable via GET /sessions/{id}/status)
```

---

## 4. Coaching Pipeline (Sequence)

```mermaid
sequenceDiagram
    actor User
    participant API as API
    participant DB as PostgreSQL + pgvector
    participant GPT as Azure OpenAI GPT-4o
    participant Langfuse as Langfuse

    User->>API: POST /sessions/{id}/coaching
    API->>DB: SELECT session + transcript
    API->>DB: Vector search — top-K user past chunks (personal memory)
    API->>DB: Vector search — top-K knowledge base chunks
    API->>API: Build augmented prompt
    API->>Langfuse: Start trace
    API->>GPT: Chat completion (system + context + transcript)
    GPT-->>API: Structured feedback (JSON)
    API->>Langfuse: End trace (tokens, latency)
    API->>DB: INSERT feedback
    API-->>User: 200 OK {feedback}
```

---

## 5. Data Model (ERD)

```mermaid
erDiagram
    USERS {
        uuid id PK
        string email UK
        string password_hash
        string name
        string target_role
        string target_company
        timestamptz created_at
    }

    SESSIONS {
        uuid id PK
        uuid user_id FK
        string status
        string coaching_status
        string audio_url
        text transcript
        string role
        string company
        string interview_type
        timestamptz created_at
        timestamptz deleted_at
        timestamptz delete_scheduled_at
    }

    CHUNKS {
        uuid id PK
        uuid session_id FK
        uuid user_id FK
        int chunk_index
        text content
        vector embedding
        timestamptz created_at
    }

    FEEDBACK {
        uuid id PK
        uuid session_id FK
        int communication_score
        int confidence_score
        int content_score
        jsonb filler_words
        text star_assessment
        jsonb suggestions
        text comparison_to_previous
        timestamptz created_at
    }

    KNOWLEDGE_CHUNKS {
        uuid id PK
        string source_doc
        int chunk_index
        text content
        vector embedding
        timestamptz created_at
    }

    USAGE {
        uuid id PK
        uuid user_id FK
        string month
        int tokens_used
        int audio_minutes
    }

    AUDIT_LOG {
        uuid id PK
        uuid user_id FK
        string action
        string resource_type
        uuid resource_id
        timestamptz created_at
    }

    USERS ||--o{ SESSIONS : "has"
    SESSIONS ||--o{ CHUNKS : "contains"
    SESSIONS ||--o| FEEDBACK : "has"
    USERS ||--o{ CHUNKS : "owns"
    USERS ||--o{ USAGE : "tracked by"
    USERS ||--o{ AUDIT_LOG : "audited by"
```

---

## 6. Deployment Architecture

```mermaid
graph TB
    subgraph Internet
        USER[User Browser]
    end

    subgraph Azure["Azure (East US)"]
        subgraph RG["Resource Group: rg-aicoach-prod"]

            SWA[Azure Static Web Apps\nReact SPA\nFree tier]
            APIM[Azure API Management\nConsumption tier\nGateway + Developer Portal]

            subgraph CAE["Container Apps Environment"]
                API[Container App\nAiCoach.Api\nInternal ingress only]
                WORKER[Container App Job\nAiCoach.Worker\nIngestion Pipeline]
            end

            ACR[Azure Container Registry\nBasic tier]
            BLOB[Azure Blob Storage\nCool LRS\naudio files]
            PG[Azure PostgreSQL Flexible\nB1ms + pgvector\nsessions, embeddings]
            KV[Azure Key Vault\nStandard\nsecrets]
            MON[Azure Monitor\nLog Analytics]

        end

        AOAI[Azure OpenAI\nGPT-4o · Whisper · ada-002]
    end

    subgraph External
        LF[Langfuse\nObservability]
    end

    USER-->SWA
    SWA-->APIM
    APIM-->API
    API-->PG
    API-->BLOB
    API-->AOAI
    API-->KV
    API-->MON
    WORKER-->PG
    WORKER-->BLOB
    WORKER-->AOAI
    ACR-->API
    ACR-->WORKER
    API-->LF
```

---

## 7. Solution Structure

```text
ai-coach/
├── src/
│   ├── AiCoach.Api/              # ASP.NET Core Web API
│   │   ├── Controllers/
│   │   │   ├── AuthController.cs
│   │   │   ├── SessionsController.cs
│   │   │   ├── FeedbackController.cs
│   │   │   └── UsersController.cs
│   │   ├── Middleware/
│   │   │   ├── AuthMiddleware.cs
│   │   │   └── RateLimitingMiddleware.cs
│   │   └── Program.cs
│   │
│   ├── AiCoach.Worker/           # Background ingestion pipeline
│   │   ├── IngestionWorker.cs
│   │   ├── Steps/
│   │   │   ├── TranscriptionStep.cs
│   │   │   ├── ChunkingStep.cs
│   │   │   └── EmbeddingStep.cs
│   │   └── Program.cs
│   │
│   ├── AiCoach.Core/             # Domain — no Azure/EF dependencies
│   │   ├── Entities/
│   │   │   ├── Session.cs
│   │   │   ├── Chunk.cs
│   │   │   ├── Feedback.cs
│   │   │   └── User.cs
│   │   ├── Interfaces/
│   │   │   ├── ITranscriptionService.cs
│   │   │   ├── IEmbeddingService.cs
│   │   │   ├── ICoachingService.cs
│   │   │   └── IStorageService.cs
│   │   └── Models/               # DTOs, request/response models
│   │
│   ├── AiCoach.Infrastructure/   # Azure integrations, EF Core
│   │   ├── Data/
│   │   │   ├── AppDbContext.cs
│   │   │   └── Migrations/
│   │   ├── Services/
│   │   │   ├── AzureOpenAiTranscriptionService.cs
│   │   │   ├── AzureOpenAiEmbeddingService.cs
│   │   │   ├── AzureOpenAiCoachingService.cs
│   │   │   └── AzureBlobStorageService.cs
│   │   └── Repositories/
│   │
│   └── AiCoach.Web/              # React TypeScript frontend
│       ├── src/
│       │   ├── components/
│       │   ├── pages/
│       │   ├── hooks/
│       │   └── services/         # API client
│       └── package.json
│
├── infra/
│   └── terraform/
│       ├── main.tf
│       ├── variables.tf
│       ├── outputs.tf
│       └── modules/
│           ├── container_apps/
│           ├── postgres/
│           ├── storage/
│           ├── openai/
│           └── keyvault/
│
├── docs/                         # SDLC artifacts (this folder)
├── docker-compose.yml            # Local development
├── docker-compose.override.yml   # Local overrides
└── AiCoach.sln
```
