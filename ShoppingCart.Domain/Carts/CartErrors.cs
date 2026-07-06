namespace ShoppingCart.Domain.Carts;

public static class CartErrors
{
    public static ArgumentOutOfRangeException InvalidQuantity(int quantity) =>
        new(nameof(quantity), quantity, "A quantidade precisa ser maior que zero.");

    public static InvalidOperationException CannotModifyFinishedCart() =>
        new("Não é possível alterar um carrinho que já foi finalizado.");

    public static InvalidOperationException CouponExpired(string couponCode) =>
        new($"Cupom '{couponCode}' está expirado.");

    public static InvalidOperationException AlreadyFinished() =>
        new("Carrinho já foi finalizado.");

    public static InvalidOperationException EmptyCart() =>
        new("Não é possível finalizar um carrinho sem itens.");
}
