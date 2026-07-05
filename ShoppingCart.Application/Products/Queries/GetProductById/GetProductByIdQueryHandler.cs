using MediatR;
using ShoppingCart.Application.Common;
using ShoppingCart.Domain;

namespace ShoppingCart.Application.Products.Queries.GetProductById;

public sealed class GetProductByIdQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetProductByIdQuery, Result<ProductResponse>>
{
    public async Task<Result<ProductResponse>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await unitOfWork.Products.GetByIdAsync(request.Id, cancellationToken);

        if (product is null)
        {
            return Result.Failure<ProductResponse>(
                Error.NotFound("Product.NotFound", $"Produto '{request.Id}' não encontrado."));
        }

        return Result.Success(new ProductResponse(product.Id, product.Name, product.Price, product.Quantity));
    }
}
