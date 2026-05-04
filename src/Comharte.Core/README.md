# Comharte.Core

Core library of the Comharte Standard framework targeting .NET 10. Provides shared infrastructure abstractions used across all Comharte services.

---

## Cache

Thread-safe, keyed in-memory cache built around a factory pattern. `IFactoryCache<TComponent, TComponentKey>` retrieves or creates components by key via `IFactoryCacheComponentBuilder`, validates them on each access, and asynchronously disposes stale entries in the background. Register via `FactoryCacheRegistrationExtensions`.

## Collections

Provides the `Enumeration` base class — a strongly-typed alternative to C# enums backed by a `Guid` (global identifier) and a `string` key. All members are discovered via reflection at first use and cached. Supports `GetAll<T>()`, `Single`, and `SingleOrDefault` lookups by key or Guid.

## Configuration

Utilities for resolving configuration values from multiple sources. `EnvironmentVariables` reads values from OS environment variables or command-line arguments in `--name=value` format, trying multiple alias names in order. `EnvironmentVariablesFromFileConfigurationSource` integrates `.env`-style files into the `IConfiguration` pipeline.

## Converters

Generic conversion abstraction. `IConverter<TSource, TTarget>` defines `Convert` (throws on failure) and `TryConvert` (returns bool). `StringConverter` provides built-in `string`-to-primitive conversions. `ConverterException` and `ConverterExceptionNotFoundException` communicate conversion failures.

## DependencyInjection

Extensions on `IServiceCollection` for safe, validated registrations. Includes guards against duplicate registrations (`ThrowIfRegistered`, `EnsureSingleRegistration`), dependency presence checks (`ThrowIfDependencyNotRegistered`), and options binding helpers (`AddBindedValidatedOptions`, `AddBindedOptions`) that wire up `IConfiguration` binding and inline validators in one call.

## Exceptions

Hierarchy of domain exceptions rooted at `ServiceException` (carries structured `MessageParameters`). Derived types cover common HTTP-mapped scenarios: `NotFoundException`, `AccessDeniedException`, `UnauthorizedException`, `InvalidRequestException`, `InternalServiceException`, and `ConfigurationException`. `ExceptionsExtensions` provides helpers for working with exception chains.

## Http

ASP.NET Core HTTP utilities. `HttpExternalException` maps domain exceptions to HTTP status codes and safe external messages. `HttpExtensions.WriteExternalExceptionResponse` serialises these to JSON responses including a trace identifier. `HttpRequestWrapper` and `HttpRequestMessageExtensions` simplify reading request data, while `HttpRouting` centralises route-constant conventions.

## InitializableComponent

Lightweight lifecycle contracts. `IInitializableComponent` exposes a single `Task Initialize(CancellationToken)` for eager startup initialisation. `ILazyInitializableComponent` extends this for on-demand initialisation scenarios.

## Reflection

Assembly scanning helpers. `AssemblyScanExtensions` provides methods to enumerate non-abstract classes across one or more assemblies, check whether a type implements a specific interface (including open-generic interfaces), and filter types by interface implementation — useful for auto-registration patterns. `ObjectPropertyAndFieldExtensions` adds utilities for reading properties and fields via reflection.

## Security

Identity model for authenticated and system contexts. `Identity` wraps a `ClaimsPrincipal` into an immutable, dictionary-accessible claims store keyed by claim type. Well-known identities (`ANONYMOUS`, `SYSTEM`) are provided as static members. `IdentityType`, `IdentityClaimTypes`, and `ClaimsExtensions` support claim parsing and type-safe lookups.

## Threading

Managed background task infrastructure. `ITaskHandler` (start/stop/dispose lifecycle) is created by `ITaskHandlerFactory` and driven by an `IScheduler`. Two schedulers are provided: `SchedulerInterval` runs on a fixed interval with Fibonacci back-off on consecutive failures, and `SchedulerFireAndForget` runs a single execution without looping. Register via `ThreadingRegistrationExtensions`.

## Time

Testable time abstraction. `ITimeService` exposes `SystemDate()` for retrieving the current UTC date. `TimeService` backs this with `TimeProvider`, and `TimeProviderExtensions` adds convenience members. Register via `TimeRegistration`.
