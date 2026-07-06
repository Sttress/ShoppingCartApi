using Moq;
using ShoppingCart.Application.Products.Queries.GetProducts;
using ShoppingCart.Domain;
using ShoppingCart.Domain.Products;

namespace ShoppingCart.Application.Tests.Products.Queries.GetProducts;

public class GetProductsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsPagedResultMappedFromRepository()
    {
        var products = new List<Product>
        {
            Product.Create("iPhone 15", 6299.00m, 20),
            Product.Create("iPad Air", 6499.00m, 15)
        };

        var productRepository = new Mock<IProductRepository>();
        productRepository
            .Setup(r => r.GetPagedAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((products, products.Count));

        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.Products).Returns(productRepository.Object);

        var handler = new GetProductsQueryHandler(unitOfWork.Object);

        var result = await handler.Handle(new GetProductsQuery(1, 10), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.TotalCount);
        Assert.Equal(2, result.Value.Items.Count);
        Assert.Equal("iPhone 15", result.Value.Items[0].Name);
    }
}
