namespace Comharte.Models;

public interface IRequest;

public interface IRequest<Result> : IRequest
    where Result : IRequestResult;

public interface IRequestResult;