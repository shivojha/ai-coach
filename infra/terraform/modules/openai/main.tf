# Existing AIServices account — imported into Terraform state
resource "azurerm_cognitive_account" "openai" {
  name                  = var.name
  location              = var.location
  resource_group_name   = var.resource_group_name
  kind                  = "AIServices"
  sku_name              = "S0"
  custom_subdomain_name = var.name

  tags = var.tags
}

# Existing deployment — imported into Terraform state
resource "azurerm_cognitive_deployment" "gpt_mini" {
  name                 = "gpt-5.4-mini"
  cognitive_account_id = azurerm_cognitive_account.openai.id

  model {
    format  = "OpenAI"
    name    = "gpt-5.4-mini"
    version = "2026-03-17"
  }

  sku {
    name     = "GlobalStandard"
    capacity = 150
  }
}

# New — text-embedding-3-small for RAG embeddings
resource "azurerm_cognitive_deployment" "embedding" {
  name                 = "text-embedding-3-small"
  cognitive_account_id = azurerm_cognitive_account.openai.id

  model {
    format  = "OpenAI"
    name    = "text-embedding-3-small"
    version = "1"
  }

  sku {
    name     = "GlobalStandard"
    capacity = 50
  }
}

# New — Whisper for audio transcription
resource "azurerm_cognitive_deployment" "whisper" {
  name                 = "whisper"
  cognitive_account_id = azurerm_cognitive_account.openai.id

  model {
    format  = "OpenAI"
    name    = "whisper"
    version = "001"
  }

  sku {
    name     = "Standard"
    capacity = 1
  }
}
