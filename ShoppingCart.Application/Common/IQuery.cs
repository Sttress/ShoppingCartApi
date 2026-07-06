using MediatR;

namespace ShoppingCart.Application.Common;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
