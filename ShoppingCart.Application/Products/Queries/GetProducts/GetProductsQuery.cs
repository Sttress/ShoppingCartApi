using MediatR;
using ShoppingCart.Application.Common;

namespace ShoppingCart.Application.Products.Queries.GetProducts;

public sealed record GetProductsQuery(int Page = 1, int PageSize = 10) : IRequest<Result<PagedResult<ProductResponse>>>;
