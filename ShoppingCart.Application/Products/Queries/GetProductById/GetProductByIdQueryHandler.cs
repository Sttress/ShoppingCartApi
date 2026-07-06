using ShoppingCart.Application.Common;
using ShoppingCart.Domain;
using ShoppingCart.Domain.Products;

namespace ShoppingCart.Application.Products.Queries.GetProductById;

public sealed class GetProductByIdQueryHandler(IUnitOfWork unitOfWork)
    : IQueryHandler<GetProductByIdQuery, ProductResponse>
{
    public async Task<Result<ProductResponse>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await unitOfWork.Products.GetByIdAsync(request.Id, cancellationToken);

        if (product is null)
        {
            return ProductErrors.NotFound(request.Id);
        }

        return new ProductResponse(product.Id, product.Name, product.Price, product.Quantity);
    }
}
