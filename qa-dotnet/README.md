# Spotora .NET QA (`qa-dotnet`)

## Purpose

This folder hosts **shared QA automation** for Spotora: a **class library** (`Qa.TestFramework`) plus **NUnit** test projects for **HTTP API**, **Selenium UI**, and **PostgreSQL** checks.

The root solution **`Spotora.sln`** opens the **backend** (`LocalFlow.Api`) and these QA projects together so you can navigate API contracts, framework code, and tests in one IDE session without touching the **frontend** (it stays under `frontend/` outside the .NET solution).

## Solution layout (`Spotora.sln`)

| Folder (solution explorer) | Projects |
|----------------------------|-----------|
| **Backend** | `LocalFlow.Api` (ASP.NET Core API), `LocalFlow.Api.Tests` (existing xUnit unit tests) |
| **QA → Framework** | `Qa.TestFramework` |
| **QA → API Tests** | `Qa.Api.Tests` |
| **QA → UI Tests** | `Qa.Ui.Selenium.Tests` |
| **QA → DB Tests** | `Qa.Db.Tests` |

> **Legacy naming:** the API project remains **`LocalFlow.Api`** (assembly/namespace). Product branding is Spotora; renaming the backend project is a separate, higher-risk change.

## Dependency injection

Each test project builds an `IConfiguration` from `appsettings.json`, `appsettings.Development.json`, and **environment variables** (standard .NET configuration), then registers:

1. `services.AddQaFrameworkServices(configuration)` — options (`App`, `Api`, `Ui`, `Database`, `Auth`) and database connection binding from `ConnectionStrings:DefaultConnection` when `Database:ConnectionString` is empty.
2. `services.AddApiClients()` — typed HTTP clients + shared `BearerTokenStore` / `BearerTokenHandler` (JWT applied when present).
3. `services.AddUiServices()` — `WebDriverFactory` (Chrome; headless from config).
4. `services.AddDatabaseServices()` — `DbConnectionFactory` (Npgsql).

Tests resolve clients from a `ServiceProvider` created in fixture setup.

## Configuration

| Key | Meaning |
|-----|--------|
| `App:BaseUrl` | Frontend root; also used when `Ui:BaseUrl` is empty (see `AddQaFrameworkServices`) |
| `Api:BaseUrl` | Spotora API root (e.g. `http://localhost:5000`) |
| `Ui:BaseUrl` | Base URL for Selenium navigation (defaults from `App:BaseUrl` if omitted) |
| `Ui:Headless` | `true` / `false` |
| `Ui:TimeoutSeconds` | Default explicit wait timeout |
| `ConnectionStrings:DefaultConnection` | PostgreSQL (Npgsql) for DB tests |
| `Auth:TestUserEmail` / `Auth:TestUserPassword` | Seeded user for API/UI flows |

Override any value with environment variables (`__` nested keys) or machine-specific `appsettings.Development.json`.

## How to run tests

From the repository root (API and DB must match your config when running integration-style tests):

```powershell
# API (NUnit) — requires running API
dotnet test qa-dotnet\src\Qa.Api.Tests\Qa.Api.Tests.csproj

# UI (Selenium + Chrome) — requires running frontend + API; Chrome installed
dotnet test qa-dotnet\src\Qa.Ui.Selenium.Tests\Qa.Ui.Selenium.Tests.csproj

# DB — requires PostgreSQL with migrated + seeded DB (same as API dev)
dotnet test qa-dotnet\src\Qa.Db.Tests\Qa.Db.Tests.csproj
```

Filter by NUnit category, for example:

```powershell
dotnet test qa-dotnet\src\Qa.Api.Tests\Qa.Api.Tests.csproj --filter "TestCategory=Smoke"
```

## Opening in the IDE

Open **`Spotora.sln`** at the repo root. You will see **Backend** and **QA** trees; expand **QA** for framework and test projects alongside **`LocalFlow.Api`**.

## Related automation

End-to-end **Playwright** tests live under `qa-playwright-ts/` (TypeScript). They complement but do not replace this .NET stack.
