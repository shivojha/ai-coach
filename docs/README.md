# AI Coach — SDLC Artifacts

## Project Overview

A multi-user AI-powered interview coaching platform that analyzes recordings, transcribes speech, and delivers personalized feedback using Azure OpenAI.

## SDLC Stages

| Stage | Folder | Artifacts | Status |
| --- | --- | --- | --- |
| 1. Requirements | [01-requirements/](01-requirements/) | BRD, FRS, NFR | ✅ Complete |
| 2. Design & Architecture | [02-design/](02-design/) | SAD, API Design, Data Flow, 6x ADRs | ✅ Complete |
| 3. Architecture Review | [03-arch-review/](03-arch-review/) | Review Checklist, Threat Model | ✅ Complete |
| 4. Coding Standards | [04-coding/](04-coding/) | Coding Standards | ✅ Complete |
| 5. Testing Strategy | [05-testing/](05-testing/) | Test Strategy | ✅ Complete |
| 6. Deployment | [06-deployment/](06-deployment/) | Deployment Plan, Runbook | ✅ Complete |

---

## Design Artifacts

| Artifact | Description |
| --- | --- |
| [SAD.md](02-design/SAD.md) | C4 diagrams, sequence diagrams, ERD, solution structure |
| [API-Design.md](02-design/API-Design.md) | REST endpoints, request/response shapes |
| [Data-Flow-Diagram.md](02-design/Data-Flow-Diagram.md) | PII flows, ingestion + coaching data paths, deletion flow |
| [ADR-001](02-design/ADR/ADR-001-postgresql-over-azure-sql.md) | PostgreSQL + pgvector over Azure SQL / Cosmos DB |
| [ADR-002](02-design/ADR/ADR-002-azure-openai-over-claude.md) | Azure OpenAI over Anthropic Claude |
| [ADR-003](02-design/ADR/ADR-003-container-apps-over-aks.md) | Container Apps over AKS |
| [ADR-004](02-design/ADR/ADR-004-apim-api-governance.md) | Azure APIM for API governance |
| [ADR-005](02-design/ADR/ADR-005-separate-worker-storage-queue.md) | Separate Worker + Azure Storage Queue |
| [ADR-006](02-design/ADR/ADR-006-async-coaching-pipeline.md) | Async coaching pipeline |

---

## Tech Stack

| Layer | Choice |
| --- | --- |
| API | ASP.NET Core Web API (C#/.NET 9) |
| Frontend | React (TypeScript) — Azure Static Web Apps |
| Worker | ASP.NET Core — Separate Container App |
| ORM | Entity Framework Core |
| Database | Azure PostgreSQL Flexible Server (B1ms) + pgvector |
| Queue | Azure Storage Queue (ingestion + coaching) |
| API Gateway | Azure API Management (Consumption) |
| AI | Azure OpenAI — GPT-4o, Whisper, text-embedding-ada-002 |
| IaC | Terraform + AzureRM |
| Containers | Docker + Azure Container Registry (Basic) |
| Storage | Azure Blob Storage (Cool tier) |
| Secrets | Azure Key Vault (Managed Identity) |
| Observability | Langfuse + Azure Monitor |
