# agentic-dotnet-backend

Starter repository for backend services in the Agentic Development platform.

This repository is consumed by `agentic-project-template` and installed into generated projects (typically through `git subtree`) at:

- `app/backend`

It provides application code only: a clean architecture oriented .NET backend foundation with a minimal API, configuration baseline, logging baseline, and testing baseline.

## Purpose

- Bootstrap backend services for generated projects.
- Keep platform governance and template orchestration outside this repository.
- Enforce consistent backend structure across projects.

## Architecture Overview

This starter uses a Clean Architecture oriented layout inside `app/`:

- `Domain`: entities, value objects, domain rules, domain contracts.
- `Application`: use cases, services, DTOs, and abstraction contracts.
- `Infrastructure`: adapters and implementations for external dependencies.
- `Api`: HTTP endpoints, dependency injection, and API composition.

## Repository Structure

```text
.github/
  workflows/

app/
  src/
    Api/
    Application/
    Domain/
    Infrastructure/

  tests/
    Api.Tests/
    Application.Tests/

  solution/

.gitignore
README.md
```

## Included Starter Baseline

- .NET 8 solution and projects.
- ASP.NET Core Web API with Swagger enabled.
- Health endpoint: `GET /health` returning `{ "status": "ok" }`.
- Dedicated dependency injection setup under `app/src/Api/DependencyInjection`.
- App configuration via `appsettings.json` with placeholders for:
  - logging
  - database connection
  - authentication
  - external services
- xUnit-based test projects in `app/tests`.

## Local Run

Prerequisite: .NET 8 SDK installed.

1. Restore packages:

```bash
dotnet restore app/solution/AgenticDotnetBackend.sln
```

2. Run API:

```bash
dotnet run --project app/src/Api/Api.csproj
```

3. Open Swagger UI:

- `http://localhost:5095/swagger`

4. Health check:

- `GET http://localhost:5095/health`

## Starter Installation Notes

The starter is relocation-safe and does not assume repository-root runtime paths. It is designed to run correctly when installed under `app/backend` in generated projects.
