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
        var aggregatedItems = request.Items
            .GroupBy(i => i.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(i => i.Quantity) })
            .ToList();

        var products = new Dictionary<Guid, Product>();
        var cart = Cart.Create();

        foreach (var item in aggregatedItems)
        {
            var product = await unitOfWork.Products.GetByIdAsync(item.ProductId, cancellationToken);
            if (product is null)
            {
                return ProductErrors.NotFound(item.ProductId);
            }

            if (!product.HasStock(item.Quantity))
            {
                return ProductErrors.InsufficientStock(product.Name);
            }

            products[item.ProductId] = product;
            cart.AddItem(product.Id, product.Name, product.Price, item.Quantity);
        }

        if (!string.IsNullOrWhiteSpace(request.CouponCode))
        {
            var cupom = await unitOfWork.Cupons.GetByCodeAsync(request.CouponCode, cancellationToken);
            if (cupom is null)
            {
                return CupomErrors.NotFound(request.CouponCode);
            }

            if (cupom.Expiration < DateTime.UtcNow)
            {
                return CupomErrors.Expired(request.CouponCode);
            }

            cart.ApplyCoupon(new CupomAdd(cupom.CouponCode!, cupom.Expiration, cupom.DiscountValue, cupom.DiscountType));
        }

        foreach (var item in aggregatedItems)
        {
            products[item.ProductId].DecreaseStock(item.Quantity);
        }

        cart.Finish();

        unitOfWork.Carts.Add(cart);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return cart.ToResponse();
    }
}
