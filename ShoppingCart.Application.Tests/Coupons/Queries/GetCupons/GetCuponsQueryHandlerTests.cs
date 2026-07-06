using Moq;
using ShoppingCart.Application.Coupons.Queries.GetCupons;
using ShoppingCart.Domain;
using ShoppingCart.Domain.Coupons;

namespace ShoppingCart.Application.Tests.Coupons.Queries.GetCupons;

public class GetCuponsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsPagedResultMappedFromRepository()
    {
        var expiration = new DateTime(2027, 12, 31, 23, 59, 59, DateTimeKind.Utc);
        var cupons = new List<Cupom>
        {
            new("BEMVINDO10", expiration, 10m, DiscountType.Percentage),
            new("DESCONTO5", expiration, 5m, DiscountType.FixedAmount)
        };

        var cupomRepository = new Mock<ICupomRepository>();
        cupomRepository
            .Setup(r => r.GetPagedAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((cupons, cupons.Count));

        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.Cupons).Returns(cupomRepository.Object);

        var handler = new GetCuponsQueryHandler(unitOfWork.Object);

        var result = await handler.Handle(new GetCuponsQuery(1, 10), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.TotalCount);
        Assert.Equal("BEMVINDO10", result.Value.Items[0].CouponCode);
    }
}
