# Comharte.Tests.Integration

Integration test suite for the Comharte Standard stack. Tests run against a full in-process instance of a real service application (the **MatrixService** fixture), exercising HTTP endpoints, the application pipeline, EF Core persistence, domain event outbox, and async transit messaging — all within a single test process and a shared SQL Server database.

---

## Prerequisites

- .NET 10 SDK
- SQL Server (local or remote) reachable from the connection string configured in Azure Key Vault
- Active Azure subscription with:
  - **Azure AD** app registration (ClientId / TenantId)
  - **Azure Key Vault** containing connection strings and other secrets
  - A valid certificate installed in the local Windows certificate store (used for `ClientCertificate` auth)
- `settings.local.json` file placed at `Fixtures/MatrixService/settings.local.json` — see [Local Settings](#local-settings) below

---

## Running the tests

```bash
dotnet test tests/Comharte.Tests.Integration
```

The test runner starts the MatrixService fixture in-process, runs EF Core migrations, and executes all tests against the live application instance. Tests share a single fixture instance (and therefore a single database) for the duration of the run.

---

## Fixtures

The `Fixtures/` directory contains the in-process service application used by all tests.

### MatrixServerFactory

`WebApplicationFactory<Program>` that bootstraps the full MatrixService in `HYBRID` mode (REST API + background worker). On startup it:

- Runs EF Core migrations (`Database.MigrateAsync`)
- Clears all `ZionWarehouse` domain data so each test run starts clean
- Configures `settings.local.json` as an environment variable configuration source
- Injects a Bearer token on every test `HttpClient` via `IAzureIdentity.GetSelfTokenAsync`

### IntegrationTestBase

Base class for all test classes. Applies `[Collection(IntegrationTestsCollection.NAME)]` so xUnit shares the single `MatrixServerFactory` instance. Each test class instance receives:

- `ScopedServices` — a fresh DI scope for resolving services directly
- `CreateClient()` — a pre-authenticated `HttpClient`
- `Cancellation` — the `ApplicationStopping` cancellation token

### IntegrationTestsCollection

xUnit `[CollectionDefinition]` that declares `MatrixServerFactory` as a `ICollectionFixture<T>`, ensuring it is created once and shared across all test classes.

### MatrixService

A self-contained service implementation used exclusively as a test fixture. It is a faithful representation of how a real Comharte service is structured and exercises all framework layers.

#### Application

Command, query, and notification handlers for the `ZionWarehouse` aggregate:

- **Commands/** — `ZionWarehouseCreateCommandHandler` creates a warehouse, enforces `UniqueCode` uniqueness, and saves via `IRepository<ZionWarehouse>`
- **Queries/** — `ZionWarehouseFindQueryHandler` retrieves a warehouse with its zones by `GlobalId`
- **Notifications/** — `ZionWarehouseCreatedNotificationHandler` handles the async transit notification and calls `InitializeZones()`, transitioning the warehouse to `Active` status

#### Domain

The `ZionWarehouse` aggregate root and its supporting types:

- **ZionWarehouse** — `AuditableAggregateRootWithId` with `UniqueCode`, `DisplayName`, `Status`, and `Zones`. On creation, enqueues `ZionWarehouseCreatedEvent` via the domain event outbox.
- **ZionWarehouseZone** — child entity representing a zone within the warehouse, keyed by `ZionWarehouseZoneType`
- **ZionWarehouseStatus** — `Enumeration` with `InitializingZones` and `Active` states
- **ZionWarehouseZoneType** — `Enumeration` with `Storage`, `Transfer`, and `Archive` zone types
- **ZionWarehouseStatusFlow** — enforces valid state transitions (`InitializingZones` → `Active` only)

#### Hosting

Endpoint and routing registrations. `ZionWarehouseEndpoints` maps:

- `POST /ZionWarehouseCreateCommand`
- `GET /ZionWarehouseFindQuery`

Routes use `HttpRouting.Create<TRequest>()` and are protected by `BasicRolePolicy` authorization.

#### Infrastructure

EF Core persistence and async transit routing:

- **Repository/** — `EntityTypeConfigurations` maps `ZionWarehouse` and `ZionWarehouseZone` to SQL tables, converting `Enumeration` types via their `Guid` keys. Includes EF Core migrations under `Migrations/History/`.
- **Messaging/** — `MatrixAsyncTransitRouteMappingBuilder` routes `ZionWarehouseCreatedEvent` to an Azure Service Bus topic for internal async processing.

#### Models

Plain record types shared between the fixture layers and test classes:

- **Commands/** — `ZionWarehouseCreateCommand { GlobalId, UniqueCode, DisplayName }`
- **Queries/** — `ZionWarehouseFindQuery { ZionWarehouseGlobalId }` and `ZionWarehouseFindQueryResult`
- **Events/** — `ZionWarehouseCreatedEvent { ZionWarehouseGlobalId }`
- **Notifications/** — `ZionWarehouseCreatedNotification` (wraps the event as an async transit notification)

---

## Tests

### Tests/Matrix/

End-to-end domain story tests that exercise the full HTTP → application → domain → infrastructure → async transit round trip. The primary test (`ZionWarehouseStoryTests`) creates a warehouse via `POST`, waits for the `ZionWarehouseCreatedNotification` to be processed, then queries via `GET` to confirm the warehouse is `Active` and has zones initialised.

### Tests/Service/Hosting/Endpoints/System/

Tests for the built-in Comharte.Service system endpoints:

- `GET /system/ping` — returns a Unix timestamp in milliseconds
- `GET /system/health` — health check

### Tests/Utils/

Integration tests for `Comharte.Utils` library modules. Reserved for future population — see open tasks.

---

## Local settings

`Fixtures/MatrixService/settings.local.json` is **excluded from the repository** and must be created manually by each developer. The file is loaded as an environment variable configuration source (keys use `__` as the section delimiter).

Required structure:

```json
{
  "AzureIdentityConfiguration__Default__AuthType": "ClientCertificate",
  "AzureIdentityConfiguration__Default__TenantId": "<azure-ad-tenant-id>",
  "AzureIdentityConfiguration__Default__ClientId": "<azure-ad-client-id>",
  "AzureIdentityConfiguration__Default__ClientCertificatePath": "Store|CurrentUser|<certificate-subject>",
  "AzureKeyVaultConfiguration__Default__VaultUri": "https://<vault-name>.vault.azure.net/",
  "AzureKeyVaultConfiguration__Default__Prefixes__0": "<key-vault-secret-prefix>",
  "AzureKeyVaultConfiguration__Default__Prefixes__1": "<additional-prefix>"
}
```

| Key | Description |
|---|---|
| `AuthType` | Authentication method — `ClientCertificate` for certificate-based auth |
| `TenantId` | Azure AD tenant ID |
| `ClientId` | Azure AD application (client) ID |
| `ClientCertificatePath` | Certificate source in `Provider\|Param1\|Param2` format. `Store\|CurrentUser\|<subject>` loads from the Windows current-user certificate store by subject name |
| `VaultUri` | Full URI of the Azure Key Vault instance |
| `Prefixes__N` | Key Vault secret name prefixes to load (zero-indexed). Secrets matching these prefixes are injected as configuration |

The database connection string and any other runtime secrets are resolved from Key Vault at startup — they are not placed in `settings.local.json` directly.
