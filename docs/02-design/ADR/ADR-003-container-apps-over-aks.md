# ADR-003: Azure Container Apps over AKS

**Date:** 2026-03-27
**Status:** Accepted

## Context

The API and Worker services need a container hosting platform. Options considered: Azure Container Apps (Consumption), Azure Kubernetes Service (AKS), Azure App Service.

## Decision

Use **Azure Container Apps (Consumption plan)** with scale-to-zero.

## Rationale

| Concern | AKS | App Service | Container Apps |
|---|---|---|---|
| Scale to zero | ❌ (node pools cost ~$50/mo min) | ❌ | ✅ |
| Managed infrastructure | ❌ (you manage nodes) | ✅ | ✅ |
| Container-native | ✅ | ⚠️ | ✅ |
| Cost at 10-user light usage | ~$50-100/mo | ~$15-30/mo | **~$0-5/mo** |
| Operational complexity | High | Low | Low |
| Portfolio value | High (but overkill) | Low | Medium-High |

## Consequences

- **Positive:** Near-zero idle cost. Fully managed. Scales automatically.
- **Negative:** Less control than AKS; not suitable if workload requires custom networking or GPU nodes.
- **Scale path:** If the platform grows to 100+ users with sustained traffic, migrate to AKS — Container Apps environment translates well.
