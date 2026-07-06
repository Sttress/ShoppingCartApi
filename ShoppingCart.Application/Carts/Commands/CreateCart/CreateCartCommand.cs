using MediatR;
using ShoppingCart.Application.Common;

namespace ShoppingCart.Application.Carts.Commands.CreateCart;

public sealed record CreateCartItemRequest(Guid ProductId, int Quantity);

public sealed record CreateCartCommand(
    IReadOnlyList<CreateCartItemRequest> Items,
    string? CouponCode) : IRequest<Result<CartResponse>>;
