using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Coupons;

namespace ShoppingCart.Domain.Tests.Carts;

public class CartTests
{
    [Fact]
    public void Create_GeneratesIdAndStartsOpenWithoutItems()
    {
        var cart = Cart.Create();

        Assert.NotEqual(Guid.Empty, cart.Id);
        Assert.Equal(CartStatus.Open, cart.Status);
        Assert.Empty(cart.Itens);
    }

    [Fact]
    public void AddItem_NewProduct_AddsItemWithCorrectTotal()
    {
        var cart = Cart.Create();
        var productId = Guid.NewGuid();

        cart.AddItem(productId, "iPhone 15", 6299.00m, 2);

        var item = Assert.Single(cart.Itens);
        Assert.Equal(productId, item.ProductId);
        Assert.Equal(cart.Id, item.CartId);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(12598.00m, item.TotalPrice);
    }

    [Fact]
    public void AddItem_SameProductTwice_MergesIntoSingleItem()
    {
        var cart = Cart.Create();
        var productId = Guid.NewGuid();

        cart.AddItem(productId, "iPhone 15", 6299.00m, 1);
        cart.AddItem(productId, "iPhone 15", 6299.00m, 2);

        var item = Assert.Single(cart.Itens);
        Assert.Equal(3, item.Quantity);
    }

    [Fact]
    public void SubTotal_SumsAllItems()
    {
        var cart = Cart.Create();
        cart.AddItem(Guid.NewGuid(), "iPhone 15", 6299.00m, 1);
        cart.AddItem(Guid.NewGuid(), "AirPods Pro", 1999.00m, 2);

        Assert.Equal(10297.00m, cart.SubTotal);
    }

    [Fact]
    public void Discount_WithoutCoupon_IsZero()
    {
        var cart = Cart.Create();
        cart.AddItem(Guid.NewGuid(), "iPhone 15", 6299.00m, 1);

        Assert.Equal(0m, cart.Discount);
        Assert.Equal(cart.SubTotal, cart.TotalPrice);
    }

    [Fact]
    public void ApplyCoupon_WithPercentage_CalculatesDiscountOverSubTotal()
    {
        var cart = Cart.Create();
        cart.AddItem(Guid.NewGuid(), "Produto", 200m, 1);
        cart.ApplyCoupon(new CupomAdd("PROMO10", DateTime.UtcNow.AddDays(1), 10m, DiscountType.Percentage));

        Assert.Equal(20m, cart.Discount);
        Assert.Equal(180m, cart.TotalPrice);
    }

    [Fact]
    public void Finish_WithItems_ChangesStatusToClosed()
    {
        var cart = Cart.Create();
        cart.AddItem(Guid.NewGuid(), "Produto", 100m, 1);

        cart.Finish();

        Assert.Equal(CartStatus.Closed, cart.Status);
    }

    [Fact]
    public void Finish_WithoutItems_Throws()
    {
        var cart = Cart.Create();

        Assert.Throws<InvalidOperationException>(() => cart.Finish());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddItem_WithNonPositiveQuantity_Throws(int quantity)
    {
        var cart = Cart.Create();

        Assert.Throws<ArgumentOutOfRangeException>(() => cart.AddItem(Guid.NewGuid(), "Produto", 100m, quantity));
    }

    [Fact]
    public void AddItem_AfterFinish_Throws()
    {
        var cart = Cart.Create();
        cart.AddItem(Guid.NewGuid(), "Produto", 100m, 1);
        cart.Finish();

        Assert.Throws<InvalidOperationException>(() => cart.AddItem(Guid.NewGuid(), "Outro Produto", 50m, 1));
    }

    [Fact]
    public void ApplyCoupon_AfterFinish_Throws()
    {
        var cart = Cart.Create();
        cart.AddItem(Guid.NewGuid(), "Produto", 100m, 1);
        cart.Finish();

        Assert.Throws<InvalidOperationException>(() =>
            cart.ApplyCoupon(new CupomAdd("PROMO10", DateTime.UtcNow.AddDays(1), 10m, DiscountType.Percentage)));
    }

    [Fact]
    public void ApplyCoupon_WithExpiredCoupon_Throws()
    {
        var cart = Cart.Create();
        cart.AddItem(Guid.NewGuid(), "Produto", 100m, 1);

        Assert.Throws<InvalidOperationException>(() =>
            cart.ApplyCoupon(new CupomAdd("VENCIDO", DateTime.UtcNow.AddDays(-1), 10m, DiscountType.Percentage)));
    }

    [Fact]
    public void Finish_WhenAlreadyClosed_Throws()
    {
        var cart = Cart.Create();
        cart.AddItem(Guid.NewGuid(), "Produto", 100m, 1);
        cart.Finish();

        Assert.Throws<InvalidOperationException>(() => cart.Finish());
    }
}
