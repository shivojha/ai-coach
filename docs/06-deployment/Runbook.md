# Operations Runbook

**Project:** AI Coach
**Version:** 1.0
**Date:** 2026-03-27

---

## 1. Health Checks

| Endpoint | Expected | Meaning |
|---|---|---|
| `GET /health/live` | 200 | Container is alive |
| `GET /health/ready` | 200 | DB + Queue connections healthy |
| APIM Developer Portal | Reachable | Gateway operational |

---

## 2. Common Incidents

### Ingestion Stuck (session stays `transcribing` or `embedding`)

```
1. Check Worker logs in Azure Monitor
   → Portal: Container Apps > AiCoach.Worker > Log stream

2. Check Storage Queue depth
   → Portal: Storage Account > Queues > aicoach-ingestion-queue
   → If message count growing: Worker is down or crashing

3. Restart Worker Container App
   → az containerapp revision restart --name aicoach-worker --resource-group rg-aicoach-prod

4. If message in poison queue (aicoach-ingestion-queue-poison):
   → Inspect message for bad sessionId
   → Manually requeue via admin endpoint: POST /admin/sessions/{id}/requeue
```

### Azure OpenAI Quota Exceeded (429 from GPT-4o or Whisper)

```
1. Check Langfuse for spike in token usage
2. Check per-user usage table for runaway usage
3. Temporarily block affected user: POST /admin/users/{id}/suspend
4. Request quota increase in Azure Portal > Azure OpenAI > Quotas
5. Consider switching to GPT-4o-mini for coaching as fallback
```

### API Returns 500 for All Requests

```
1. Check Azure Monitor logs for exception pattern
2. Most likely: Key Vault unreachable or secret missing
   → Verify Managed Identity: az keyvault secret show --vault-name aicoach-kv --name aicoach-db-connection
3. Check PostgreSQL status: Azure Portal > PostgreSQL Flexible Server > Overview
4. Redeploy previous working image if needed:
   → az containerapp update --name aicoach-api --image aicoachacr.azurecr.io/aicoach-api:previous-tag
```

### Database Disk Full

```
1. Check PostgreSQL storage: Azure Portal > PostgreSQL > Storage
2. Emergency: delete orphaned chunks (sessions with status=failed older than 7 days)
   → psql: DELETE FROM chunks WHERE session_id IN (SELECT id FROM sessions WHERE status='failed' AND created_at < NOW() - INTERVAL '7 days')
3. Long-term: increase storage SKU in Terraform and apply
```

---

## 3. Deployment Procedures

### Deploy New API Version

```bash
# Build and push
docker build -t aicoachacr.azurecr.io/aicoach-api:v1.2.0 ./src/AiCoach.Api
docker push aicoachacr.azurecr.io/aicoach-api:v1.2.0

# Update Container App
az containerapp update \
  --name aicoach-api \
  --resource-group rg-aicoach-prod \
  --image aicoachacr.azurecr.io/aicoach-api:v1.2.0

# Verify
curl https://api.aicoach.dev/health/ready
```

### Run Database Migration Manually

```bash
# Connect to production DB via EF Core
cd src/AiCoach.Api
dotnet ef database update --connection "$(az keyvault secret show ...)"
```

### Rollback Deployment

```bash
az containerapp update \
  --name aicoach-api \
  --resource-group rg-aicoach-prod \
  --image aicoachacr.azurecr.io/aicoach-api:PREVIOUS_TAG
```

---

## 4. Backup & Recovery

| Resource | Backup Method | RPO | RTO |
|---|---|---|---|
| PostgreSQL | Azure automated backup (7-day retention) | 24h | ~1h |
| Blob Storage (audio) | LRS replication (same region) | 0 | Minutes |
| Terraform state | Azure Storage backend (versioned) | 0 | Minutes |

### Restore PostgreSQL from Backup

```
Azure Portal > PostgreSQL Flexible Server > Backup and Restore
→ Select restore point
→ Restore to new server
→ Update aicoach-db-connection secret in Key Vault
→ Restart Container Apps
```

---

## 5. Cost Monitoring

```
Azure Portal > Cost Management > Budgets
→ Alert configured at $40/mo (80% of $50 budget)
→ Alert at $50/mo (hard limit)

Top cost drivers to check monthly:
1. Azure OpenAI token usage (Langfuse dashboard)
2. PostgreSQL compute (can stop server during dev inactivity)
3. Container Apps (should be ~$0 — verify scale-to-zero working)
```

---

## 6. Useful Commands

```bash
# View live API logs
az containerapp logs show --name aicoach-api --resource-group rg-aicoach-prod --follow

# View Worker logs
az containerapp logs show --name aicoach-worker --resource-group rg-aicoach-prod --follow

# Check queue depth
az storage queue show --name aicoach-ingestion-queue --account-name aicoachstorage

# List active Container App revisions
az containerapp revision list --name aicoach-api --resource-group rg-aicoach-prod

# Force scale Worker to zero (cost saving)
az containerapp update --name aicoach-worker --resource-group rg-aicoach-prod --min-replicas 0 --max-replicas 0
```
