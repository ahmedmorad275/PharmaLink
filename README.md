# PharmaLink

Backend API for a multi-branch pharmacy, designed around one price list for every branch, stock tracked per branch and per batch with expiry dates, customer orders that hold stock for a short window, and cashier sales that deduct from the earliest expiring batch.

Built with ASP.NET Core, EF Core and SQL Server, split into four projects.

**Status: early development.** Register and login work against a local SQL Server and were verified by hand. The medicine catalogue, stock, orders, sales and reports are planned, not built. The setup steps below are new and will be adjusted as the project grows.

## Tech stack

| Area | Choice |
| --- | --- |
| Runtime | .NET |
| Web | ASP.NET Core Web API, attribute-routed controllers |
| Data | EF Core with the SQL Server provider, code-first migrations |
| Auth | JWT bearer tokens, HMAC SHA256 |
| Passwords | BCrypt password hashing |
| API docs | Built-in OpenAPI document, Development only |

## Solution layout

```
PharmaLink.slnx
src/
  PharmaLink.API/             Host, controllers, global exception handler, .http samples
  PharmaLink.Application/     DTOs, service interfaces, AuthService, DI extension
  PharmaLink.Domain/          Entities, enums, domain exceptions
  PharmaLink.Infrastructure/  DbContext, entity configurations, migration, repositories, seeder
```

References: API -> Application and Infrastructure; Infrastructure -> Application; Application -> Domain. Domain has no dependencies.

## Getting started

### Prerequisites

- .NET 10 SDK (the projects target `net10.0`)
- SQL Server: LocalDB, a local instance, or a container
- EF Core CLI for migrations: `dotnet tool install --global dotnet-ef`

### 1. Clone and build

```bash
git clone https://github.com/ahmedmorad275/PharmaLink.git
cd PharmaLink
dotnet build
```

### 2. Set local settings

The connection string, the JWT secret and the seeded admin password are not in the repo. Set them with user secrets. The API project already has a `UserSecretsId`, so every command below runs from the repository root:

```bash
dotnet user-secrets set "ConnectionStrings:Default" "<your SQL Server connection string>" --project src/PharmaLink.API
dotnet user-secrets set "Jwt:Secret" "<at least 32 random characters>" --project src/PharmaLink.API
dotnet user-secrets set "AdminSeed:Password" "<password for the seeded admin>" --project src/PharmaLink.API
```

A local SQL Server on Windows with integrated authentication uses a string like `Server=localhost;Database=PharmaLinkDb;Trusted_Connection=True;TrustServerCertificate=True`. Integrated authentication is Windows only; on Linux, macOS or in a container use SQL authentication instead, for example `Server=localhost,1433;Database=PharmaLinkDb;User Id=<user>;Password=<password>;TrustServerCertificate=True`.

Environment variables work the same way (`ConnectionStrings__Default`, `Jwt__Secret`, `AdminSeed__Password`). The JWT secret signs HMAC SHA256 tokens, so it needs at least 32 characters.

### 3. Create the database

From the repository root:

```bash
dotnet ef database update --project src/PharmaLink.Infrastructure --startup-project src/PharmaLink.API
```

The app does not create or migrate the database on startup, so run this before the first `dotnet run`.

### 4. Run

```bash
dotnet run --project src/PharmaLink.API
```

Profiles in `src/PharmaLink.API/Properties/launchSettings.json`:

| Profile | Addresses |
| --- | --- |
| `http` | `http://localhost:5199` |
| `https` | `https://localhost:7159` and `http://localhost:5199` |

The sample requests in `src/PharmaLink.API/HttpRequests/ApiRequest.http` use port 5199; open the file with any .http client (Visual Studio, Rider, or the REST Client extension for VS Code).

On startup the app looks for a user named `AdminSeed:UserName` (set to `admin` in `appsettings.json`) and creates it from `AdminSeed:FullName` and `AdminSeed:Password` only when it is missing, so restarting does not create a duplicate admin. Two edge cases: if that user name already belongs to a non-admin account, startup fails with a conflict; and the lookup uses the configured name while the insert falls back to `admin` when the key is absent, so keep `AdminSeed:UserName` set.

## Configuration reference

| Key | Source | Notes |
| --- | --- | --- |
| `ConnectionStrings:Default` | secret | SQL Server connection string, required |
| `Jwt:Secret` | secret | Signing key, 32+ characters, required |
| `Jwt:Issuer` | appsettings | Default `MyApp` |
| `Jwt:Audience` | appsettings | Default `MyAppUsers` |
| `Jwt:AccessTokenExpiryInMinutes` | appsettings | Default `15` |
| `AdminSeed:UserName` | appsettings | Default `admin` |
| `AdminSeed:FullName` | appsettings | Default `System Administrator` |
| `AdminSeed:Password` | secret | Required on the first run |

## API

Base route is `api/[controller]`. Only the auth controller exists today.

| Method | Route | Auth | Result |
| --- | --- | --- | --- |
| POST | `/api/auth/register` | none | 201 with an auth response; the new user gets the `Customer` role |
| POST | `/api/auth/login` | none | 200 with an auth response |

Register body:

```json
{ "fullName": "Sara Hassan", "userName": "sara", "password": "<password>" }
```

Login body:

```json
{ "userName": "sara", "password": "<password>" }
```

Auth response:

```json
{
  "id": "00000000-0000-0000-0000-000000000000",
  "userName": "sara",
  "role": "Customer",
  "token": "<jwt>",
  "expiresAt": "2026-12-13T15:30:00Z"
}
```

The token carries these claims: `sub` (user id), `name` (user name), `role`, `FullName` and `BranchId`. Lifetime comes from `Jwt:AccessTokenExpiryInMinutes`.

Errors are returned as RFC 7807 problem details by a global exception handler: 400 validation, 401 wrong credentials, 403 inactive account, 409 duplicate user name, 500 unexpected. Role based authorization is configured but not applied to any endpoint yet.

## Data model

Seven tables in one `InitialCreate` migration under `src/PharmaLink.Infrastructure/Migrations`.

| Table | Purpose |
| --- | --- |
| `Branches` | pharmacy branches |
| `Drugs` | medicine catalogue with price, reorder level and prescription flag |
| `Users` | admin, customer and pharmacist accounts |
| `Batches` | stock per drug, per branch, per batch number, with expiry date |
| `Orders` | customer orders with a reservation window and optional prescription upload |
| `Sales` | cashier sales with an idempotency key |
| `SaleItems` | sale lines, each pointing at a batch |

Rules the schema and configurations enforce:

- `Users.UserName` is unique and limited to 50 characters. `Branches.Name` and `Drugs.TradeName` are unique too.
- `Batches` has a unique index on (BatchNumber, DrugId, BranchId), so the database rejects a second row for the same batch number of the same drug in the same branch. The same batch number can still exist for another drug or in another branch. `RowVersion` is a concurrency token for stock updates.
- `Drugs` uses soft delete (`IsDeleted`) with a global query filter, and `Branches` filters on `IsActive`.
- Deleting a drug or a branch cascades to its batches. Orders and sales keep their branch and user references (`Restrict`), and sale items cascade from the sale but restrict on the batch.
- `UserRole` (Admin, Customer, Pharmacist) and `OrderStatus` (Pending, Confirmed, Cancelled) are stored as text.

## Roadmap

Work is done in order, and a task counts as finished only when the previous one works end to end. Only step 1 exists in the code today.

1. Authentication and database foundation (done)
2. Medicine catalogue and stock: admin CRUD, batches, per-branch availability
3. Customer orders: reservation, pharmacist confirmation, prescription check
4. Cashier sales: idempotent sale, deduction from the earliest expiring batch
5. Reports: near expiry, below reorder level

## Notes

- No automated tests and no CI pipeline yet.
- The OpenAPI document is served in Development at `/openapi/v1.json`. There is no Swagger UI.
