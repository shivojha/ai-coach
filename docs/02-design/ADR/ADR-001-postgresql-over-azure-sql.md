# ADR-001: Azure PostgreSQL Flexible over Azure SQL / Cosmos DB

**Date:** 2026-03-27
**Status:** Accepted

## Context

The AI Coach platform requires:
1. Relational storage for users, sessions, and feedback
2. Vector storage for embeddings (RAG pipeline)

Azure offers multiple database options: Azure SQL, Cosmos DB, and Azure Database for PostgreSQL Flexible Server.

## Decision

Use **Azure Database for PostgreSQL Flexible Server (B1ms)** with the **pgvector** extension.

## Rationale

| Concern | Azure SQL | Cosmos DB | PostgreSQL + pgvector |
|---|---|---|---|
| Vector search | ❌ Not supported | ⚠️ Preview only | ✅ Native via pgvector |
| Relational joins | ✅ | ❌ | ✅ |
| Entry cost | ~$37/mo | ~$25/mo serverless | ~$16/mo (B1ms) |
| Additional vector service needed | ✅ Azure AI Search (+$75/mo) | ✅ Separate vector DB | ❌ None |
| .NET / EF Core support | ✅ | ✅ | ✅ |
| Total cost at MVP scale | ~$112/mo | ~$50+/mo | **~$16/mo** |

## Consequences

- **Positive:** Single service for relational + vector workloads. Cost-effective at MVP scale. pgvector is production-proven.
- **Negative:** pgvector lacks advanced hybrid search (BM25 + vector) available in Azure AI Search.
- **Revisit when:** User base exceeds 100 users, or semantic ranking quality becomes a bottleneck — at that point, migrate vector workload to Azure AI Search.
