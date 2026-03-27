# Deployment Plan

**Project:** AI Coach
**Version:** 1.0
**Date:** 2026-03-27

---

## 1. Environments

| Environment | Purpose | Infrastructure |
| --- | --- | --- |
| Local | Development | Docker Compose (Postgres + pgvector, no Azure) |
| Staging | Pre-prod testing | Azure (same Terraform, smaller SKUs) |
| Production | Live | Azure (full spec) |

---

## 2. CI/CD Pipeline

```mermaid
flowchart TD
    DEV[Developer pushes branch] --> PR[Pull Request to develop]
    PR --> CI[GitHub Actions CI]

    subgraph CI["CI Pipeline"]
        UNIT[Unit Tests]
        INT[Integration Tests\nTestcontainers]
        BUILD[Docker Build]
        SCAN[ACR Vulnerability Scan]
        UNIT --> INT --> BUILD --> SCAN
    end

    CI --> MERGE[Merge to develop]
    MERGE --> STAGING[Deploy to Staging\nGitHub Actions CD]
    STAGING --> E2E[E2E Tests - Playwright]
    E2E --> PROMOTE[PR: develop → main]
    PROMOTE --> PROD[Deploy to Production]
```

---

## 3. Terraform Modules

```text
infra/terraform/
├── main.tf                    # Root module — calls all child modules
├── variables.tf               # Input variables
├── outputs.tf                 # Resource IDs, endpoints
├── terraform.tfvars           # Non-secret values
├── .auto.tfvars (gitignored)  # Secret values (locally only)
│
└── modules/
    ├── resource_group/        # Resource group + tags
    ├── container_registry/    # ACR Basic
    ├── container_apps/        # CAE + API + Worker apps
    ├── postgres/              # Flexible Server + pgvector extension
    ├── storage/               # Blob account + container + lifecycle policy
    ├── storage_queue/         # Ingestion queue + poison queue
    ├── openai/                # Azure OpenAI + deployments (gpt-4o, ada-002, whisper)
    ├── keyvault/              # Key Vault + access policies
    ├── apim/                  # API Management + policies + version sets
    ├── static_web_app/        # React frontend hosting
    └── monitoring/            # Log Analytics + alerts + cost budget
```

---

## 4. Azure Resources Provisioned

```mermaid
graph LR
    subgraph Terraform["terraform apply"]
        RG[Resource Group]
        ACR[Container Registry\nBasic]
        APIM[API Management\nConsumption]
        CAE[Container Apps\nEnvironment]
        API_APP[Container App\nAPI - internal]
        WRK_APP[Container App\nWorker]
        SQ[Storage Queue\nIngestion + Poison]
        PG[PostgreSQL Flexible\nB1ms]
        BLOB[Storage Account\nCool LRS]
        AOAI[Azure OpenAI\n3 deployments]
        KV[Key Vault\nStandard]
        SWA[Static Web App\nFree]
        LA[Log Analytics\nWorkspace]
        BUDGET[Cost Budget\n$50/mo alert]
    end
```

---

## 5. Deployment Order

1. `terraform apply` — provisions all Azure infrastructure
2. Push containers to ACR (`docker build` + `docker push`)
3. EF Core migrations run on API startup (auto-migrate in non-prod, manual in prod)
4. Deploy React app to Static Web Apps (GitHub Actions)
5. Verify health endpoints: `/health/live` + `/health/ready`

---

## 6. Rollback Strategy

| Scenario | Rollback Action |
| --- | --- |
| Bad API deployment | Redeploy previous container image tag from ACR |
| Bad DB migration | EF Core migration rollback script (pre-generated) |
| Bad Terraform change | `terraform apply` previous state |
| Azure OpenAI model issue | Switch deployment name in Key Vault — no redeploy needed |

---

## 7. Secrets Management

All secrets injected at runtime from Azure Key Vault via **Managed Identity** (no credentials needed):

| Secret | Key Vault Name |
| --- | --- |
| JWT signing key | `aicoach-jwt-key` |
| PostgreSQL connection string | `aicoach-db-connection` |
| Azure OpenAI endpoint + key | `aicoach-aoai-endpoint`, `aicoach-aoai-key` |
| Blob Storage connection | `aicoach-blob-connection` |
| Langfuse secret key | `aicoach-langfuse-key` |
