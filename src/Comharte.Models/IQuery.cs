namespace Comharte.Models;

public interface IQuery;

public interface IQuery<TQueryResult> : IQuery, IRequest<TQueryResult>
    where TQueryResult : IQueryResult;

public interface IQueryResult : IRequestResult;