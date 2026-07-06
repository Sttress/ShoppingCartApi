using Moq;
using ShoppingCart.Application.Carts.Queries.GetCarts;
using ShoppingCart.Domain;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Coupons;

namespace ShoppingCart.Application.Tests.Carts.Queries.GetCarts;

public class GetCartsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsPagedResultMappedFromRepository()
    {
        var cart1 = Cart.Create();
        cart1.AddItem(Guid.NewGuid(), "iPhone 15", 6299.00m, 1);
        cart1.ApplyCoupon(new CupomAdd("PROMO10", DateTime.UtcNow.AddDays(1), 10m, DiscountType.Percentage));
        cart1.Finish();

        var cart2 = Cart.Create();
        cart2.AddItem(Guid.NewGuid(), "AirPods Pro", 1999.00m, 2);
        cart2.Finish();

        var carts = new List<Cart> { cart1, cart2 };

        var cartRepository = new Mock<ICartRepository>();
        cartRepository
            .Setup(r => r.GetPagedAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((carts, carts.Count));

        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.Carts).Returns(cartRepository.Object);

        var handler = new GetCartsQueryHandler(unitOfWork.Object);

        var result = await handler.Handle(new GetCartsQuery(1, 10), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.TotalCount);
        Assert.Equal(2, result.Value.Items.Count);
        Assert.Equal("PROMO10", result.Value.Items[0].CouponCode);
        Assert.Equal(629.90m, result.Value.Items[0].Discount);
        Assert.Null(result.Value.Items[1].CouponCode);
    }
}
