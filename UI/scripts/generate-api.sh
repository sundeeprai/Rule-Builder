#!/bin/bash

# Load environment variables from .env file
if [ -f .env ]; then
  export $(cat .env | grep -v '^#' | xargs)
fi

# Set default API URL if not provided
API_URL=${VITE_API_URL:-http://localhost:5053}

echo "Generating API client from: ${API_URL}/swagger/v1/swagger.json"


# Generate the API client using swagger-typescript-api
npx swagger-typescript-api generate \
  -p "${API_URL}/swagger/v1/swagger.json" \
  -o ./src/api \
  -n api.ts \
  --axios \
  --unwrap-response-data

echo "API client generated successfully in src/api/"
