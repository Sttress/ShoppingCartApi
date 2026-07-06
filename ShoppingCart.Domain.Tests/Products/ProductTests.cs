using ShoppingCart.Domain.Products;

namespace ShoppingCart.Domain.Tests.Products;

public class ProductTests
{
    [Fact]
    public void Create_SetsPropertiesCorrectly()
    {
        var product = Product.Create("iPhone 15", 6299.00m, 20);

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("iPhone 15", product.Name);
        Assert.Equal(6299.00m, product.Price);
        Assert.Equal(20, product.Quantity);
    }

    [Fact]
    public void Create_GeneratesDifferentIdsForDifferentInstances()
    {
        var product1 = Product.Create("iPhone 15", 6299.00m, 20);
        var product2 = Product.Create("iPhone 15", 6299.00m, 20);

        Assert.NotEqual(product1.Id, product2.Id);
    }

    [Theory]
    [InlineData(10, 5, true)]
    [InlineData(10, 10, true)]
    [InlineData(10, 11, false)]
    [InlineData(0, 1, false)]
    public void HasStock_ReturnsExpectedResult(int quantityInStock, int quantityRequired, bool expected)
    {
        var product = Product.Create("Produto Teste", 100m, quantityInStock);

        var result = product.HasStock(quantityRequired);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void DecreaseStock_WithSufficientStock_DecreasesQuantity()
    {
        var product = Product.Create("Produto Teste", 100m, 10);

        product.DecreaseStock(4);

        Assert.Equal(6, product.Quantity);
    }

    [Fact]
    public void DecreaseStock_WithInsufficientStock_ThrowsAndKeepsQuantityUnchanged()
    {
        var product = Product.Create("Produto Teste", 100m, 3);

        Assert.Throws<InvalidOperationException>(() => product.DecreaseStock(4));
        Assert.Equal(3, product.Quantity);
    }
}
