#!/usr/bin/env bash
# Start the API locally with all required environment variables.
# Prerequisites: docker compose up -d postgres azurite

set -euo pipefail

if [ ! -f .env ]; then
  echo "ERROR: .env not found. Copy .env.example and fill in your values."
  exit 1
fi

source .env

export Jwt__Key="${JWT_KEY}"
export Jwt__Issuer="aicoach"
export Jwt__Audience="aicoach-users"
export ConnectionStrings__Database="Host=localhost;Database=aicoach;Username=aicoach;Password=aicoach_dev"
export Azure__OpenAi__Endpoint="${AZURE_OPENAI_ENDPOINT}"
export Azure__OpenAi__ApiKey="${AZURE_OPENAI_API_KEY}"
export Azure__OpenAi__WhisperDeployment="whisper"
export Azure__OpenAi__EmbeddingDeployment="text-embedding-3-small"
export Azure__OpenAi__ChatDeployment="gpt-5.4-mini"
export Azure__Storage__ConnectionString="UseDevelopmentStorage=true"
export Azure__Storage__AudioContainer="audio"

TARGET=${1:-api}

if [ "$TARGET" = "worker" ]; then
  echo "Starting Worker..."
  dotnet run --project src/AiCoach.Worker
else
  echo "Starting API on http://localhost:5074 ..."
  dotnet run --project src/AiCoach.Api --launch-profile http
fi
