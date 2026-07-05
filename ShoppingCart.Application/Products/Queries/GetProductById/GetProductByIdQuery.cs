using MediatR;
using ShoppingCart.Application.Common;

namespace ShoppingCart.Application.Products.Queries.GetProductById;

public sealed record GetProductByIdQuery(Guid Id) : IRequest<Result<ProductResponse>>;
