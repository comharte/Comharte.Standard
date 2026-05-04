# Comharte.Service

Service composition and runtime framework for the Comharte Standard stack, targeting .NET 10. Provides the full vertical slice — from host startup and HTTP endpoint routing through application orchestration, domain modelling, and infrastructure integration — wired together by a module system and a mode-aware service runner.

---

## ServiceMode

An `Enumeration`-based descriptor that controls which capabilities are active at runtime. Built-in modes: `SERVER` (queries + commands), `SERVER_COMMAND`, `SERVER_QUERY`, `WORKER`, `HYBRID` (all), and `UNKNOWN` (not runnable). The active mode is resolved from the `SERVICE_RUN_AS` environment variable and gates which modules are loaded and whether a `WebApplication` or a background `Host` is created.

## ServiceRunner

The application entry point. `ServiceRunner.Create(args)` bootstraps the host builder (web or background depending on mode), wires Azure Key Vault configuration, sets up Serilog, and enqueues built-in modules. Consumer modules are added via `WithModules`. Calling `Run()` drains the module queues in order — options builders first, then service registrations, then host configuration — before starting the host.

## ServiceRegistrationContext

Passed to every module during registration. Carries the active `ServiceMode`, the diagnostic `ILogger`, and typed options builders registered by other modules, allowing modules to consume each other's configuration without direct coupling.

## Application

The application layer mediator. `IApplication` dispatches typed `IRequest<TResult>` messages and `INotification` messages to their handlers via `Execute`. Handler interfaces (`ICommandHandler<T>`, `IQueryHandler<T,R>`, `INotificationHandler<T>`, `IRequestValidator<T>`, `INotificationValidator<T>`) define the contracts that service implementations must satisfy. `IApplicationFactory` creates scoped `IApplicationDisposable` instances per request. Orchestration coordinates transaction, domain callback, messaging, and idempotency concerns as a pipeline around each handler invocation.

## Domain

Base classes for domain-driven design:

- **Entity** — `IIdentifiableEntity<T>` with concrete variants keyed by `int` (Id), `Guid` (GlobalId), or `string` (UniqueCode). `IAuditableEntity` adds an `Audit` value object.
- **AggregateRoot** — Extends entity with an `EventStore` for collecting domain events. Opt-in `EnableChangeEvent()` automatically enqueues `EntityChangedEvent` on `OnChangeCallback`. Variants: `AggregateRootWithId`, `AuditableAggregateRoot`, `AuditableAggregateRootWithId`.
- **Guards** — `CodeValidation` and `UniqueCodeGuard` enforce invariants on string-keyed entities.
- **DomainException** — Exception type for domain rule violations.

## Hosting

HTTP server infrastructure built on ASP.NET Core minimal APIs:

- **Endpoints** — `Endpoint` base class with a fluent builder (`IEndpointBuilder`) for configuring routing, authorization, and execution. `EndpointExecution` binds the HTTP request, resolves the application request, invokes `IApplication`, and writes the response. Built-in system endpoints: `HealthCheckEndpoint`, `PingEndpoint`, `HelloWorldEndpoint`.
- **Middlewares** — `EndpointExecutionGatewayMiddleware` initialises the `ExecutionContext` from request headers (RequestId, CorrelationId, TransitType) and maps unhandled exceptions to structured JSON error responses. `EndpointIdentityMiddleware` authenticates the caller and populates `IIdentityProvider`.
- **Security** — Authorization policy definitions (`AnonymousPolicy`, `BasicAuthenticationPolicy`, `BasicRolePolicy`, `RolePolicy`) with a builder DSL. `ClaimsTransformation` normalises incoming claims.
- **AsyncTransit** — `AsyncTransitReceiver` bridges incoming Service Bus messages into the application layer.

## Infrastructure

Service-layer extensions over `Comharte.Utils` infrastructure:

- `RepositoryExtensions` — typed `Single`, `SingleView`, and `Exists` shortcuts on `IRepository<T>` keyed by `int`, `Guid`, or `string`, hiding the `RepositoryQuery` construction.
- `AuditConfigurationExtensions` — EF Core entity type configuration helpers for wiring `Audit` value objects.

## Modules

The module system that `ServiceRunner` uses to compose a service. `IServiceRunnerModule` combines three phases: `ConfigureRegistrationOptionsBuilders`, `RegisterServices`, and `ConfigureHost`. `ServiceRunnerModule` is a no-op base class for partial overrides. `IsCompatibleWith(ServiceMode)` gates each module against the active run mode. Built-in modules (`CoreModule`, `ServiceModule`, `UtilsModule`, `ServerModule`, `WorkerModule`) register the standard Comharte infrastructure automatically.

## Extensions

Cross-cutting extension helpers:

- `AsyncTransitMetadataExtensions` — builds `AsyncTransitMetadata` from the current `ExecutionContext` for outbound message correlation.
- `IdentityProviderAuthenticationExtension` — convenience methods for authenticating an `IIdentityProvider` from an HTTP context or a Service Bus message.
