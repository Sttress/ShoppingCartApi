namespace ShoppingCart.Domain.Coupons;

public static class CupomErrors
{
    public static Error NotFound(string couponCode) =>
        Error.NotFound("Cupom.NotFound", $"Cupom '{couponCode}' não encontrado.");

    public static Error Expired(string couponCode) =>
        Error.Conflict("Cupom.Expired", $"Cupom '{couponCode}' está expirado.");
}
