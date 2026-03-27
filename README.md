# AI Coach

A production-grade AI interview coaching platform. Upload a recording or transcript from a mock or real interview and receive personalized, contextual feedback grounded in your own history — not generic templates.

Built as an AI architect portfolio project on Azure.

---

## Architecture Overview

```
React SPA → Azure APIM → ASP.NET Core API → Azure PostgreSQL + pgvector
                                          → Azure Blob Storage (audio)
                                          → Azure Storage Queue
                                               ↓
                                         Worker Container App
                                               ↓
                              Azure OpenAI (Whisper · ada-002 · GPT-4o)
```

Full architecture documentation: [docs/02-design/SAD.md](docs/02-design/SAD.md)

---

## Key Design Decisions

| Decision | Choice | Why |
|---|---|---|
| Database + Vector | PostgreSQL + pgvector | Eliminates separate vector DB — saves $75/mo vs Azure AI Search |
| AI Provider | Azure OpenAI | All-Azure billing, enterprise pattern, single SDK |
| Job Queue | Azure Storage Queue | Durable ingestion + coaching pipeline — survives container restarts |
| API Gateway | Azure APIM (Consumption) | Rate limiting, versioning, developer portal — $0 at this scale |
| Compute | Azure Container Apps | Scale to zero — ~$0 idle cost |

Full ADRs: [docs/02-design/ADR/](docs/02-design/ADR/)

---

## Local Development

**Prerequisites:** Docker Desktop, .NET 9 SDK, Node 20+

```bash
# Clone and start all services locally
git clone https://github.com/your-username/ai-coach
cd ai-coach
cp .env.example .env           # fill in Azure OpenAI keys
docker compose up              # Postgres + pgvector + API + Worker
```

API available at `http://localhost:5000`
Swagger UI at `http://localhost:5000/swagger`

---

## Project Structure

```text
src/
  AiCoach.Api/          ASP.NET Core Web API
  AiCoach.Worker/       Async ingestion + coaching pipeline
  AiCoach.Core/         Domain models + interfaces (no Azure deps)
  AiCoach.Infrastructure/ EF Core, Azure SDK implementations
  AiCoach.Web/          React TypeScript frontend
infra/
  terraform/            All Azure infrastructure as code
docs/
  01-requirements/      BRD, FRS, NFR
  02-design/            SAD, ERD, API design, ADRs, data flow
  03-arch-review/       Architecture review checklist, threat model
  04-coding/            Coding standards
  05-testing/           Test strategy
  06-deployment/        Deployment plan, runbook
```

---

## Cost

~$35–50/month for ~10 users on Azure (East US, minimal SKUs).
Largest fixed cost: PostgreSQL Flexible B1ms (~$16/mo).
All compute scales to zero when idle.

---

## SDLC Documentation

| Stage | Artifacts |
|---|---|
| Requirements | [BRD](docs/01-requirements/BRD.md) · [FRS](docs/01-requirements/FRS.md) · [NFR](docs/01-requirements/NFR.md) |
| Design | [SAD](docs/02-design/SAD.md) · [API Design](docs/02-design/API-Design.md) · [Data Flow](docs/02-design/Data-Flow-Diagram.md) · [ADRs](docs/02-design/ADR/) |
| Arch Review | [Checklist](docs/03-arch-review/Architecture-Review-Checklist.md) · [Threat Model](docs/03-arch-review/Threat-Model.md) |
| Coding | [Standards](docs/04-coding/Coding-Standards.md) |
| Testing | [Test Strategy](docs/05-testing/Test-Strategy.md) |
| Deployment | [Plan](docs/06-deployment/Deployment-Plan.md) · [Runbook](docs/06-deployment/Runbook.md) |
