using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Application.Carts;

internal static class CartMappingExtensions
{
    public static CartResponse ToResponse(this Cart cart) => new(
        cart.Id,
        cart.Itens.Select(i => new CartItemResponse(i.ProductId, i.ProductDescription, i.UnitPrice, i.Quantity, i.TotalPrice)).ToList(),
        cart.Cupom?.CouponCode,
        cart.SubTotal,
        cart.Discount,
        cart.TotalPrice,
        cart.Status.ToString());
}
