using ShoppingCart.Application.Common;
using ShoppingCart.Domain;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Coupons;
using ShoppingCart.Domain.Products;

namespace ShoppingCart.Application.Carts.Commands.CreateCart;

public sealed class CreateCartCommandHandler(IUnitOfWork unitOfWork)
    : ICommandHandler<CreateCartCommand, CartResponse>
{
    public async Task<Result<CartResponse>> Handle(CreateCartCommand request, CancellationToken cancellationToken)
    {
        var products = new Dictionary<Guid, Product>();
        var cart = Cart.Create();

        foreach (var item in request.Items)
        {
            if (!products.TryGetValue(item.ProductId, out var product))
            {
                product = await unitOfWork.Products.GetByIdAsync(item.ProductId, cancellationToken);
                if (product is null)
                {
                    return ProductErrors.NotFound(item.ProductId);
                }

                products[item.ProductId] = product;
            }

            cart.AddItem(product.Id, product.Name, product.Price, item.Quantity);
        }

        if (!string.IsNullOrWhiteSpace(request.CouponCode))
        {
            var cupom = await unitOfWork.Cupons.GetByCodeAsync(request.CouponCode, cancellationToken);
            if (cupom is null)
            {
                return CupomErrors.NotFound(request.CouponCode);
            }

            if (cupom.IsExpired)
            {
                return CupomErrors.Expired(request.CouponCode);
            }

            cart.ApplyCoupon(CupomAdd.FromCupom(cupom));
        }

        foreach (var cartItem in cart.Itens)
        {
            var product = products[cartItem.ProductId];
            if (!product.TryDecreaseStock(cartItem.Quantity))
            {
                return ProductErrors.InsufficientStock(product.Name);
            }
        }

        cart.Finish();

        unitOfWork.Carts.Add(cart);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return cart.ToResponse();
    }
}
