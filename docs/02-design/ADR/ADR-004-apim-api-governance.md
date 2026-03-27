# ADR-004: Azure API Management for API Governance

**Date:** 2026-03-27
**Status:** Accepted

## Context

The AI Coach API needs rate limiting, CORS, JWT validation, versioning, and analytics. These can be implemented in two ways:
1. Custom ASP.NET Core middleware (app-level)
2. Azure API Management (Consumption tier) as a gateway

## Decision

Use **Azure API Management (Consumption tier)** as the public API gateway in front of the ASP.NET Core backend.

## Rationale

| Concern | App Middleware | APIM Consumption |
|---|---|---|
| Rate limiting | Custom code | ✅ Built-in policy |
| JWT validation | Custom middleware | ✅ `validate-jwt` policy |
| CORS | App config | ✅ APIM policy |
| API versioning | Route prefix only | ✅ Version sets |
| Analytics / usage dashboard | Azure Monitor queries | ✅ Built-in dashboard |
| Developer portal | Swagger UI in app | ✅ Managed portal |
| Cost at <1M calls/mo | $0 | **$0** (Consumption free tier) |
| Portfolio signal | Standard | **Enterprise API governance** |

## Architecture Impact

```
React SPA → APIM (Consumption) → AiCoach.Api (Container App, internal)
```

- APIM becomes the only public-facing endpoint
- Container App ingress set to **internal** — not directly reachable from internet
- Rate limiting, CORS, and JWT validation enforced at APIM — removed from app code
- API retains JWT validation as defense-in-depth

## Policies Applied at APIM

```xml
<inbound>
  <validate-jwt header-name="Authorization" />
  <rate-limit-by-key calls="100" renewal-period="60" counter-key="@(context.Request.Headers["Authorization"])" />
  <cors allow-credentials="true">
    <allowed-origins><origin>https://aicoach.azurestaticapps.net</origin></allowed-origins>
  </cors>
  <set-header name="X-Request-Id" exists-action="skip">
    <value>@(context.RequestId.ToString())</value>
  </set-header>
</inbound>
```

## Consequences

- **Positive:** Centralised governance, enterprise-grade showcase, zero additional cost at MVP scale.
- **Negative:** Adds one network hop (~5-10ms latency). APIM Consumption has no VNet integration — backend Container App ingress must remain accessible from APIM (internal VNET not possible at this tier).
- **Revisit when:** Traffic exceeds 1M calls/mo (switch to Basic v2 ~$100/mo) or private networking required (Standard v2 ~$150/mo).
