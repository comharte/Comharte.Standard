# Comharte.Models

Shared contract library for the Comharte Standard framework targeting .NET 10. Defines the core messaging interfaces that all services use to express requests, queries, commands, events, and notifications — with no dependencies beyond the framework itself.

---

## Request contracts

`IRequest` is the root marker interface for all dispatchable messages. `IRequest<TResult>` adds a typed result constraint, requiring `TResult` to implement `IRequestResult`. These two interfaces are the foundation for all derived contract types.

## ICommand

Marks a request as a write operation. `ICommand` extends `IRequest<CommandResult>`, where `CommandResult` is a lightweight result type with a pre-allocated `Success` singleton and a `SuccessTask` for use in async handlers, avoiding allocations on the happy path.

## IQuery

Marks a request as a read operation. `IQuery<TQueryResult>` extends both `IQuery` and `IRequest<TQueryResult>`, requiring the result to implement `IQueryResult`. The separation from `ICommand` enables handlers and pipelines to enforce read/write segregation at the type level.

## INotification

Marks a request as a one-way notification (fire-and-forget with acknowledgement). Like `ICommand`, it resolves to a `NotificationResult` with a pre-allocated `Success` singleton and `SuccessTask`, keeping notification dispatch allocation-free on success.

## IEvent

Marks a type as a domain event. `IEventEnvelope` wraps an `IEvent` for transport, providing a consistent carrier for event dispatching through messaging infrastructure such as AsyncTransit.

## Events

Contains concrete event models implementing `IEvent`. `EntityChangedEvent` is a record capturing a change to any domain entity — identified by `EntityType` (string) and `EntityGlobalId` (Guid) — with a `ChangeType` of `CREATED`, `MODIFIED`, or `DELETED`, and an optional `BinaryData` payload of the entity snapshot.
