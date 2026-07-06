using Moq;
using ShoppingCart.Application.Common;
using ShoppingCart.Application.Products.Queries.GetProductById;
using ShoppingCart.Domain;
using ShoppingCart.Domain.Products;

namespace ShoppingCart.Application.Tests.Products.Queries.GetProductById;

public class GetProductByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenProductExists_ReturnsSuccessWithMappedResponse()
    {
        var product = Product.Create("iPhone 15", 6299.00m, 20);

        var productRepository = new Mock<IProductRepository>();
        productRepository
            .Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.Products).Returns(productRepository.Object);

        var handler = new GetProductByIdQueryHandler(unitOfWork.Object);

        var result = await handler.Handle(new GetProductByIdQuery(product.Id), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(product.Id, result.Value.Id);
        Assert.Equal(product.Name, result.Value.Name);
    }

    [Fact]
    public async Task Handle_WhenProductDoesNotExist_ReturnsNotFoundFailure()
    {
        var productRepository = new Mock<IProductRepository>();
        productRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.Products).Returns(productRepository.Object);

        var handler = new GetProductByIdQueryHandler(unitOfWork.Object);

        var result = await handler.Handle(new GetProductByIdQuery(Guid.NewGuid()), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }
}
