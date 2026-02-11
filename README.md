# GC Validation Playground

PoC: Validate and import two CSV files (accounts, locations) into a SQL Server database via a three-layer app.

## Structure

- **Frontend** (Angular): `src/frontend` – one page with two file inputs and JSON response.
- **Backend** (ASP.NET Core 10, C#): `src/backend` – one import endpoint (paths or file upload), FluentValidation, parallel validation, EF Core.
- **Database**: Dockerized MSSQL; schema via EF Core migrations in `src/backend/Data/Migrations`.
- **Test data**: `test-data/` – valid and invalid datasets; generated with `tools/DataGenerator`.
- **Integration tests**: `tests/GcValidationPlayground.Tests` – NUnit + HttpClient, one test per dataset.

## Prerequisites

- .NET 10 SDK
- Node.js 18+ (for Angular)
- Docker (for MSSQL)

## Quick start

### 1. Database

```bash
docker compose up -d
```

Default connection: `Server=localhost,1433;Database=GcValidation;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;`

### 2. Backend

```bash
cd src/backend
dotnet run
```

API: http://localhost:5220 (HTTP). Migrations run on startup.

### 3. Frontend

```bash
cd src/frontend
npm install
ng serve
```

Open http://localhost:4200. Proxy forwards `/api` to the backend.

### 4. Import

- **By path** (e.g. for tests): `POST /api/import` with JSON body:  
  `{ "accountsPath": "/absolute/path/to/accounts.csv", "locationsPath": "/absolute/path/to/locations.csv" }`
- **By upload**: `POST /api/import/upload` with form data: `accountsFile`, `locationsFile`.

Response: `{ "accountsAdded": number, "locationsAdded": number, "errors": [ { "recordNumber", "field", "message" } ] }`.

## Test data

Generate valid and invalid datasets:

```bash
# All valid sizes (1–1 up to 1M–10M; large ones are slow)
dotnet run --project tools/DataGenerator -- valid-all

# Single valid dataset
dotnet run --project tools/DataGenerator -- valid 100 1000 test-data/100-1000

# Invalid: one field, one violation
dotnet run --project tools/DataGenerator -- invalid-accounts AccNumber empty test-data/invalid/accounts_AccNumber_empty
dotnet run --project tools/DataGenerator -- invalid-locations LocNumber zero test-data/invalid/locations_LocNumber_zero

# Invalid: massive with random errors
dotnet run --project tools/DataGenerator -- invalid-massive 100 1000 5 test-data/invalid-massive/100-1000-5pct
```

See `tools/DataGenerator/Program.cs` for all commands and `scripts/generate-test-data.sh` for a sample batch.

## Integration tests

Tests call the running API with paths under `test-data/`. Use a fresh DB (or run migrations on an empty DB) to avoid duplicate-key errors when re-running.

1. Start MSSQL: `docker compose up -d`
2. Start API: `cd src/backend && dotnet run`
3. Run tests (from repo root):

```bash
dotnet test tests/GcValidationPlayground.Tests
```

Optional: set `GCVALIDATION_API_URL` (e.g. `http://localhost:5220`) if the API is not on the default.

Test groups:

- **PositiveIntegrationTests**: valid datasets (1-1, 100-1000, 1000-10000, 10000-100000).
- **SingleFieldValidationIntegrationTests**: invalid per-field datasets under `test-data/invalid/`.
- **MassiveValidationIntegrationTests**: invalid massive datasets under `test-data/invalid-massive/`.

## Data templates and validation

- **accounts.csv**: AccNumber, POLICYTERMNUMBER, EXPOSURETYPECOVERED, LOB, PolInceptDate, PolExpireDate, LayerAttachment, LayerLimit, PolDed, CedantName, PolNumber, Perils (see spec for types and rules).
- **locations.csv**: AccNumber (FK to accounts), LocNumber, StreetAddress, City, Area, PostalCode, CountryCode, Latitude, Longitude, NumberOfEmployees, AnnualPayroll, MaxNumOfEmployees.

Validation: FluentValidation in batches with parallel execution; FK check (locations.AccNumber must exist in accounts); no exceptions for invalid rows—errors are collected and returned.
