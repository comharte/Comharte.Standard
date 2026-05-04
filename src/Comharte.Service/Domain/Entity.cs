namespace Comharte.Service.Domain;

public interface IIdentifiableEntity<T>
{
    public T Key { get; }
}

public interface IIdentifiableEntityWithId : IIdentifiableEntity<int>
{
    public int Id { get; }

    int IIdentifiableEntity<int>.Key => Id;
}

public interface IIdentifiableEntityWithGlobalId : IIdentifiableEntity<Guid>
{
    public Guid GlobalId { get; }

    Guid IIdentifiableEntity<Guid>.Key => GlobalId;
}

public interface IIdentifiableEntityWithUniqueCode : IIdentifiableEntity<string>
{
    public string UniqueCode { get; }
    string IIdentifiableEntity<string>.Key => UniqueCode;
}

public interface IAuditableEntity
{
    public Audit Audit { get; }
}