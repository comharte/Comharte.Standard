namespace Comharte.Service.Infrastructure;

public static class RepositoryExtensions
{
    public static Task<bool> Exists<T>(this IRepository<T> repository, int id)
        where T : class, IIdentifiableEntityWithId
        => repository.Exists(new RepositoryQuery<T>()
        {
            Where = e => e.Id == id
        });

    public static Task<bool> Exists<T>(this IRepository<T> repository, Guid globalId)
        where T : class, IIdentifiableEntityWithGlobalId
        => repository.Exists(new RepositoryQuery<T>()
        {
            Where = e => e.GlobalId == globalId
        });

    public static Task<bool> Exists<T>(this IRepository<T> repository, string uniqueCode)
        where T : class, IIdentifiableEntityWithUniqueCode
        => repository.Exists(new RepositoryQuery<T>()
        {
            Where = e => e.UniqueCode == uniqueCode
        });

    public static Task<T> Single<T>(this IRepository<T> repository, int id)
        where T : class, IIdentifiableEntityWithId
        => repository.Single(new RepositoryQuery<T>()
        {
            Where = e => e.Id == id
        });

    public static Task<T> Single<T>(this IRepository<T> repository, Guid globalId)
        where T : class, IIdentifiableEntityWithGlobalId
        => repository.Single(new RepositoryQuery<T>()
        {
            Where = e => e.GlobalId == globalId
        });

    public static Task<T> Single<T>(this IRepository<T> repository, string uniqueCode)
        where T : class, IIdentifiableEntityWithUniqueCode
        => repository.Single(new RepositoryQuery<T>()
        {
            Where = e => e.UniqueCode == uniqueCode
        });

    public static Task<T> SingleView<T>(this IRepository<T> repository, int id)
        where T : class, IIdentifiableEntityWithId
        => repository.Single(new RepositoryQuery<T>(trackEntities: false)
        {
            Where = e => e.Id == id,
        });

    public static Task<T> SingleView<T>(this IRepository<T> repository, Guid globalId)
        where T : class, IIdentifiableEntityWithGlobalId
        => repository.Single(new RepositoryQuery<T>(trackEntities: false)
        {
            Where = e => e.GlobalId == globalId
        });

    public static Task<T> SingleView<T>(this IRepository<T> repository, string uniqueCode)
        where T : class, IIdentifiableEntityWithUniqueCode
        => repository.Single(new RepositoryQuery<T>(trackEntities: false)
        {
            Where = e => e.UniqueCode == uniqueCode
        });
}