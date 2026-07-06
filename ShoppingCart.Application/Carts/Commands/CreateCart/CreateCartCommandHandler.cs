using MediatR;
using ShoppingCart.Application.Common;
using ShoppingCart.Domain;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Products;

namespace ShoppingCart.Application.Carts.Commands.CreateCart;

public sealed class CreateCartCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCartCommand, Result<CartResponse>>
{
    public async Task<Result<CartResponse>> Handle(CreateCartCommand request, CancellationToken cancellationToken)
    {
        // Agrega quantidades de itens repetidos com o mesmo produto antes de validar estoque,
        // senão duas linhas de 10 unidades cada passariam na validação individual mesmo com estoque pra só 15.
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
                return Result.Failure<CartResponse>(
                    Error.NotFound("Product.NotFound", $"Produto '{item.ProductId}' não encontrado."));
            }

            if (!product.HasStock(item.Quantity))
            {
                return Result.Failure<CartResponse>(
                    Error.Failure("Product.InsufficientStock", $"Estoque insuficiente para o produto '{product.Name}'."));
            }

            products[item.ProductId] = product;
            cart.AddItem(product.Id, product.Name, product.Price, item.Quantity);
        }

        if (!string.IsNullOrWhiteSpace(request.CouponCode))
        {
            var cupom = await unitOfWork.Cupons.GetByCodeAsync(request.CouponCode, cancellationToken);
            if (cupom is null)
            {
                return Result.Failure<CartResponse>(
                    Error.NotFound("Cupom.NotFound", $"Cupom '{request.CouponCode}' não encontrado."));
            }

            if (cupom.Expiration < DateTime.UtcNow)
            {
                return Result.Failure<CartResponse>(
                    Error.Failure("Cupom.Expired", $"Cupom '{request.CouponCode}' está expirado."));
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

        return Result.Success(MapToResponse(cart));
    }

    private static CartResponse MapToResponse(Cart cart) => new(
        cart.Id,
        cart.Itens.Select(i => new CartItemResponse(i.ProductId, i.ProductDescription, i.UnitPrice, i.Quantity, i.TotalPrice)).ToList(),
        cart.Cupom?.CouponCode,
        cart.SubTotal,
        cart.Discount,
        cart.TotalPrice,
        cart.Status.ToString());
}
