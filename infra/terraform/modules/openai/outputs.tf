output "endpoint" {
  description = "Azure OpenAI endpoint URL"
  value       = azurerm_cognitive_account.openai.endpoint
}

output "primary_key" {
  description = "Azure OpenAI primary API key"
  value       = azurerm_cognitive_account.openai.primary_access_key
  sensitive   = true
}

output "id" {
  description = "Azure OpenAI resource ID"
  value       = azurerm_cognitive_account.openai.id
}
