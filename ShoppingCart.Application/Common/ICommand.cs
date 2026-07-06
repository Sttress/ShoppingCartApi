using MediatR;

namespace ShoppingCart.Application.Common;

public interface ICommand : IRequest<Result>;

public interface ICommand<TResponse> : IRequest<Result<TResponse>>;
