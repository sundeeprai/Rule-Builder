#!/bin/sh
set -e

echo "====================================="
echo "Running database migrations..."
echo "====================================="

# Run EF Core migrations
dotnet ef database update --project /src/RuleBuilder.Data/RuleBuilder.Data.csproj --startup-project /src/RuleBuilder.API/RuleBuilder.API.csproj

echo "====================================="
echo "Migrations completed successfully!"
echo "Starting API..."
echo "====================================="

# Start the API
exec dotnet RuleBuilder.API.dll
