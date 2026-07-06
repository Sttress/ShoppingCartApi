using Moq;
using ShoppingCart.Application.Common;
using ShoppingCart.Application.Coupons.Queries.GetCupomByCode;
using ShoppingCart.Domain;
using ShoppingCart.Domain.Coupons;

namespace ShoppingCart.Application.Tests.Coupons.Queries.GetCupomByCode;

public class GetCupomByCodeQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenCupomExists_ReturnsSuccessWithMappedResponse()
    {
        var expiration = new DateTime(2027, 12, 31, 23, 59, 59, DateTimeKind.Utc);
        var cupom = new Cupom("BEMVINDO10", expiration, 10m, DiscountType.Percentage);

        var cupomRepository = new Mock<ICupomRepository>();
        cupomRepository
            .Setup(r => r.GetByCodeAsync("BEMVINDO10", It.IsAny<CancellationToken>()))
            .ReturnsAsync(cupom);

        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.Cupons).Returns(cupomRepository.Object);

        var handler = new GetCupomByCodeQueryHandler(unitOfWork.Object);

        var result = await handler.Handle(new GetCupomByCodeQuery("BEMVINDO10"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("BEMVINDO10", result.Value.CouponCode);
    }

    [Fact]
    public async Task Handle_WhenCupomDoesNotExist_ReturnsNotFoundFailure()
    {
        var cupomRepository = new Mock<ICupomRepository>();
        cupomRepository
            .Setup(r => r.GetByCodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cupom?)null);

        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.Cupons).Returns(cupomRepository.Object);

        var handler = new GetCupomByCodeQueryHandler(unitOfWork.Object);

        var result = await handler.Handle(new GetCupomByCodeQuery("NAOEXISTE"), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }
}
