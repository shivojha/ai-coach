variable "subscription_id" {
  description = "Azure subscription ID"
  type        = string
}

variable "project" {
  description = "Project name used in resource naming"
  type        = string
  default     = "aicoach"
}

variable "environment" {
  description = "Environment name (dev, staging, prod)"
  type        = string
  default     = "dev"
}

variable "location" {
  description = "Azure region for the resource group"
  type        = string
  default     = "centralus"
}

variable "openai_location" {
  description = "Azure region for the OpenAI account (may differ from resource group)"
  type        = string
  default     = "eastus2"
}

variable "resource_group_name" {
  description = "Existing resource group name"
  type        = string
  default     = "poc-storage"
}

variable "openai_account_name" {
  description = "Existing Azure OpenAI / AIServices account name"
  type        = string
  default     = "ershi-mn10asmm-eastus2"
}
