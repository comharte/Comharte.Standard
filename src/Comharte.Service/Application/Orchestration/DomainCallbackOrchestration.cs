namespace Comharte.Service.Application.Orchestration;

internal interface IDomainCallbackOrchestration
{
    public void OnTransactionCommit();
}

internal class DomainCallbackOrchestration : IDomainCallbackOrchestration
{
    private readonly IEntityTracker _entityTracker;

    private readonly ITimeService _time;

    private readonly IIdentity _identity;

    public DomainCallbackOrchestration(IEntityTracker entityTracker, ITimeService time, IIdentity identity)
    {
        _entityTracker = entityTracker;
        _time = time;
        _identity = identity;
    }

    public void OnTransactionCommit()
    {
        var commitDate = _time.SystemDate();

        foreach (var createdEntity in _entityTracker.GetCreatedEntities())
        {
            if (createdEntity is IAggregateRoot aggregateRoot)
            {
                aggregateRoot.OnChangeCallback(AggregateRootChangeType.CREATED, _identity.GlobalId.ToString(), commitDate);
            }

            if (createdEntity is IAuditableEntity auditableEntity)
            {
                auditableEntity.Audit.OnCreate(_identity.GlobalId.ToString(), commitDate);
            }
        }

        foreach (var modifiedEntity in _entityTracker.GetModifiedEntities())
        {
            if (modifiedEntity is IAggregateRoot aggregateRoot)
            {
                aggregateRoot.OnChangeCallback(AggregateRootChangeType.MODIFIED, _identity.GlobalId.ToString(), commitDate);
            }
            if (modifiedEntity is IAuditableEntity auditableEntity)
            {
                auditableEntity.Audit.OnModify(_identity.GlobalId.ToString(), commitDate);
            }
        }

        foreach (var deletedEntity in _entityTracker.GetDeletedEntities())
        {
            if (deletedEntity is IAggregateRoot aggregateRoot)
            {
                aggregateRoot.OnChangeCallback(AggregateRootChangeType.DELETED, _identity.GlobalId.ToString(), commitDate);
            }
            if (deletedEntity is IAuditableEntity auditableEntity)
            {
                auditableEntity.Audit.OnDelete(_identity.GlobalId.ToString(), commitDate);
            }
        }
    }
}