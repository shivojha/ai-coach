output "openai_endpoint" {
  description = "Azure OpenAI endpoint — set as AZURE_OPENAI_ENDPOINT in .env"
  value       = module.openai.endpoint
}

output "openai_key" {
  description = "Azure OpenAI API key — set as AZURE_OPENAI_API_KEY in .env"
  value       = module.openai.primary_key
  sensitive   = true
}

output "resource_group" {
  description = "Resource group name"
  value       = azurerm_resource_group.main.name
}
