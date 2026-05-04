# Comharte.Utils

Higher-level utility library built on top of `Comharte.Core`, targeting .NET 10. Provides ready-to-use integrations for Azure services, messaging, HTTP clients, persistence, and cross-cutting runtime concerns.

---

## AsyncTransit

Asynchronous message dispatching over Azure Service Bus. `IAsyncTransitDispatcher` sends a queue of typed requests and returns a partitioned result distinguishing successes from failures. Routes are defined by mapping request types to `AsyncTransitRoutePath` values (queue or topic paths), configured via `AsyncTransitRouteMappingBuilder`. Azure Service Bus adapters wrap the SDK's sender and processor into Comharte abstractions. Register via `AsyncTransitRegistration`.

## Azure

Integrations with core Azure services, organised into three sub-areas:

- **Identity** — `IAzureIdentityProvider` manages a named collection of `IAzureIdentity` instances (backed by certificate or managed-identity credentials), exposing a `Default` entry. Configured via `AzureIdentityOptions` and registered with `AzureIdentityRegistration`.
- **KeyVault** — `AddAzureKeyVaultConfiguration` wires one or more Key Vault vaults into the `IConfiguration` pipeline using the default Azure identity and a prefix-filtering `AzureKeyVaultSecretManager`.
- **ServiceBus** — client, sender, and processor factories over the Azure Service Bus SDK. `IAzureServiceBusSender` sends messages; `IAzureServiceBusProcessor` receives them, delegating to `IAzureServiceBusProcessorMessageHandler` and `IAzureServiceBusProcessorErrorHandler`.

## Caching

Thin registration wrapper that adds a distributed in-memory cache (`IDistributedCache`) to the DI container via `AddCaching`. Acts as the standard entry point for cache infrastructure, keeping cache setup consistent across services.

## ExecutionContext

Per-request ambient context. `IExecutionContext` exposes a `CancellationToken`, a `CancelExecution` trigger, and `ExecutionContextProperties` — an immutable-once-set property bag carrying `RequestId`, `CorrelationId`, `TransitType`, `RequestType`, `RequestHandler`, and identity references. Each property write-once constraint is enforced at runtime and automatically propagated to the Serilog log context.

## HttpClients

Configuration-driven named `HttpClient` registration. `AddHttpClients` reads client definitions from `IConfiguration`, wiring up base address, timeout, certificate validation bypass, and resilience policies (standard or custom retry + circuit breaker via Polly). Supports global and per-client `DelegatingHandler` pipelines registered through `HttpClientsDelegatingHandlerRegistration`.

## Identities

Request-scoped identity resolution. `IIdentityProvider` authenticates a `ClaimsPrincipal` into an `IIdentity` (or elevates to the system identity via `AuthenticateSystem`) and exposes the current identity via `GetIdentity`. Backed by `IdentityProvider` and registered with `IdentityProviderRegistrationExtensions`.

## InternalTransit

Marker abstraction for in-process message routing. `IInternalTransit` serves as the base contract for internal transit handlers, providing a consistent registration and discovery surface for request dispatching within a single service boundary.

## Logger

Serilog-based structured logging setup. `AddLogger` configures global and per-sink minimum levels (with namespace overrides), enriches logs with exception details and custom properties, and writes to console and/or Azure Application Insights (with `TokenCredential` support). Level switches allow runtime log-level adjustment per sink via `LoggerLevelController`.

## Repository

Entity Framework Core–based persistence layer:

- **`IRepository<TEntity>`** — standard CRUD and query interface (`Add`, `List`, `Single`, `FirstOrDefault`, `Exists`, `SaveChanges`) built on `RepositoryQuery<TEntity>`.
- **Database** — `DomainDatabaseContext` base `DbContext` with connection string builder, query builder helpers (`QuerySelector`, `QuerySort`), and `DbContextOptionsBuilder` extensions.
- **EntityTracker** — `IEntityTracker` tracks domain entity changes across a unit of work.
- **Events / Outbox** — `EventOutbox` implements the transactional outbox pattern, persisting events with status lifecycle (`Enqueued → Pending → Success / Failure`) and failure counting. Includes EF migrations and `IEventOutboxRepository`.
- **StorageGateway** — `IStorageGateway` abstracts binary blob storage operations.
