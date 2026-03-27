# ADR-002: Azure OpenAI over Anthropic Claude API

**Date:** 2026-03-27
**Status:** Accepted

## Context

The coaching pipeline requires an LLM for feedback generation, an embedding model for RAG, and a transcription model for audio. Both Azure OpenAI and Anthropic Claude API are viable options.

## Decision

Use **Azure OpenAI** for all three AI workloads (GPT-4o, text-embedding-ada-002, Whisper).

## Rationale

- **Single billing relationship:** All AI costs consolidated in Azure subscription — one invoice, one cost management view.
- **Portfolio coherence:** Demonstrates Azure-native AI architecture, more relevant for Azure AI architect roles.
- **SDK consolidation:** One SDK (`Azure.AI.OpenAI`) covers all three workloads in C#.
- **Enterprise pattern:** Azure OpenAI is the standard choice in enterprise Azure environments — shows real-world decision-making.
- **Compliance:** Data processed within Azure boundary — relevant for regulated industries.

## Tradeoffs Accepted

- GPT-4o context window (128k) vs Claude's 200k — not a concern at MVP scale.
- Requires Azure OpenAI deployment approval (quota request) — one-time setup cost.
- Slightly higher per-token cost than Claude Sonnet for coaching workloads.

## Consequences

- All AI services behind `ITranscriptionService`, `IEmbeddingService`, `ICoachingService` interfaces.
- Swapping back to Claude or another provider requires only a new infrastructure implementation — Core domain is unaffected.
