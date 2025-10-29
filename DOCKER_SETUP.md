# Docker Setup for RuleBuilder

This guide explains how to run the RuleBuilder application using Docker and Docker Compose.

## Prerequisites

- Docker Desktop installed (includes Docker and Docker Compose)
- Ports 5045 (UI), 5010 (API), and 5433 (PostgreSQL) available on your machine

## Architecture

The Docker setup consists of three services:

1. **PostgreSQL Database** (`postgres`) - Running on port 5433
2. **.NET Core Web API** (`api`) - Running on port 5010
3. **React UI** (`ui`) - Running on port 5045

All services communicate via a Docker network called `rulebuilder-network`.

## Quick Start

### 1. Build and Start All Services

From the root directory of the project, run:

```bash
docker-compose up --build
```

This will:
- Build the .NET Core API Docker image
- Build the React UI Docker image
- Pull the PostgreSQL image
- Start all three containers

### 2. Access the Application

Once all containers are running:

- **React UI**: http://localhost:5045
- **API**: http://localhost:5010
- **API Swagger**: http://localhost:5010/swagger
- **PostgreSQL**: localhost:5433 (username: postgres, password: Welcome123)

**Important**: The database migrations need to be run once after the first startup. Run this from your local machine:

```bash
cd API
dotnet ef database update --project RuleBuilder.Data --startup-project RuleBuilder.API --connection "Host=localhost;Port=5433;Database=RuleBuilderDb;Username=postgres;Password=Welcome123"
```

### 3. Stop All Services

```bash
docker-compose down
```

To stop and remove volumes (this will delete the database data):

```bash
docker-compose down -v
```

## Common Commands

### Start services in detached mode (background)
```bash
docker-compose up -d
```

### View logs
```bash
# All services
docker-compose logs -f

# Specific service
docker-compose logs -f api
docker-compose logs -f ui
docker-compose logs -f postgres
```

### Rebuild a specific service
```bash
docker-compose build api
docker-compose build ui
```

### Restart a specific service
```bash
docker-compose restart api
docker-compose restart ui
docker-compose restart postgres
```

### Execute commands in a running container
```bash
# Access PostgreSQL CLI
docker-compose exec postgres psql -U postgres -d RuleBuilderDb

# Access API container shell
docker-compose exec api /bin/bash

# Access UI container shell
docker-compose exec ui /bin/sh
```

## Database Migrations

If you need to run Entity Framework migrations:

### From your local machine (API must be running)
```bash
cd API
dotnet ef database update --project RuleBuilder.Data --startup-project RuleBuilder.API
```

### Inside the API container
```bash
docker-compose exec api dotnet ef database update --project RuleBuilder.Data --startup-project RuleBuilder.API
```

## Configuration

### Database Connection

The PostgreSQL connection is configured in `docker-compose.yml`:

- **Database**: RuleBuilderDb
- **Username**: postgres
- **Password**: Welcome123
- **Host**: postgres (container name)
- **Port**: 5432

The .NET Core API automatically connects to the PostgreSQL container using the connection string defined in the environment variables.

### Environment Variables

You can modify environment variables in `docker-compose.yml`:

**API Service:**
- `ASPNETCORE_ENVIRONMENT`: Set to Production by default
- `ConnectionStrings__DefaultConnection`: Database connection string
- `ASPNETCORE_URLS`: URL binding for the API

**UI Service:**
- `VITE_API_URL`: URL of the API (for the React app)

## Volumes

The setup uses a named volume `postgres_data` to persist database data. This ensures your data survives container restarts.

## Troubleshooting

### API can't connect to database
- Ensure PostgreSQL is healthy: `docker-compose ps`
- Check logs: `docker-compose logs postgres`
- The API waits for PostgreSQL health check before starting

### Port already in use
If you get a port binding error, change the host port in `docker-compose.yml`:
```yaml
ports:
  - "5011:8080"  # Changed from 5010:8080
```

### Rebuild from scratch
```bash
docker-compose down -v
docker-compose build --no-cache
docker-compose up
```

### View container status
```bash
docker-compose ps
```

## Development vs Production

This setup is configured for production deployment. For development:

1. Keep using your local development setup
2. Use Docker only for testing production builds
3. For local development with just the database:

```bash
docker-compose up postgres
```

Then run the API and UI locally, pointing to `localhost:5433` for the database.

## Security Notes

**Important**: The default password (`Welcome123`) is used in this setup. For production deployments:

1. Change the PostgreSQL password in `docker-compose.yml`
2. Update the connection string accordingly
3. Use Docker secrets or environment variables from a secure source
4. Never commit sensitive credentials to version control
