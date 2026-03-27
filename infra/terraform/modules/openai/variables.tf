variable "name" {
  description = "Name of the Azure OpenAI resource"
  type        = string
}

variable "location" {
  description = "Azure region. Note: not all regions support all OpenAI models."
  type        = string
}

variable "resource_group_name" {
  description = "Resource group to deploy into"
  type        = string
}

variable "tags" {
  description = "Tags to apply to all resources"
  type        = map(string)
  default     = {}
}
