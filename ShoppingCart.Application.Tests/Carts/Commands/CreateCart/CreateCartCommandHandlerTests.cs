using Moq;
using ShoppingCart.Application.Carts.Commands.CreateCart;
using ShoppingCart.Application.Common;
using ShoppingCart.Domain;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Coupons;
using ShoppingCart.Domain.Products;

namespace ShoppingCart.Application.Tests.Carts.Commands.CreateCart;

public class CreateCartCommandHandlerTests
{
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<ICupomRepository> _cupomRepository = new();
    private readonly Mock<ICartRepository> _cartRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public CreateCartCommandHandlerTests()
    {
        _unitOfWork.Setup(u => u.Products).Returns(_productRepository.Object);
        _unitOfWork.Setup(u => u.Cupons).Returns(_cupomRepository.Object);
        _unitOfWork.Setup(u => u.Carts).Returns(_cartRepository.Object);
    }

    private CreateCartCommandHandler CreateHandler() => new(_unitOfWork.Object);

    [Fact]
    public async Task Handle_WithValidItems_CreatesCartAndDecreasesStock()
    {
        var product = Product.Create("iPhone 15", 6299.00m, 20);
        _productRepository.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);

        var handler = CreateHandler();
        var command = new CreateCartCommand([new CreateCartItemRequest(product.Id, 2)], null);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(18, product.Quantity);
        Assert.Equal("Closed", result.Value.Status);
        Assert.Single(result.Value.Items);
        _cartRepository.Verify(r => r.Add(It.IsAny<Cart>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithValidCoupon_AppliesDiscount()
    {
        var product = Product.Create("Produto", 200m, 10);
        _productRepository.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);

        var cupom = new Cupom("PROMO10", DateTime.UtcNow.AddDays(1), 10m, DiscountType.Percentage);
        _cupomRepository.Setup(r => r.GetByCodeAsync("PROMO10", It.IsAny<CancellationToken>())).ReturnsAsync(cupom);

        var handler = CreateHandler();
        var command = new CreateCartCommand([new CreateCartItemRequest(product.Id, 1)], "PROMO10");

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(20m, result.Value.Discount);
        Assert.Equal(180m, result.Value.TotalPrice);
    }

    [Fact]
    public async Task Handle_WhenProductNotFound_ReturnsNotFoundFailure()
    {
        _productRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var handler = CreateHandler();
        var command = new CreateCartCommand([new CreateCartItemRequest(Guid.NewGuid(), 1)], null);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        _cartRepository.Verify(r => r.Add(It.IsAny<Cart>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenInsufficientStock_ReturnsFailureWithoutSaving()
    {
        var product = Product.Create("Produto", 100m, 2);
        _productRepository.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);

        var handler = CreateHandler();
        var command = new CreateCartCommand([new CreateCartItemRequest(product.Id, 5)], null);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
        Assert.Equal(2, product.Quantity);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenCouponNotFound_ReturnsNotFoundFailure()
    {
        var product = Product.Create("Produto", 100m, 10);
        _productRepository.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        _cupomRepository
            .Setup(r => r.GetByCodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cupom?)null);

        var handler = CreateHandler();
        var command = new CreateCartCommand([new CreateCartItemRequest(product.Id, 1)], "NAOEXISTE");

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    [Fact]
    public async Task Handle_WhenCouponExpired_ReturnsFailure()
    {
        var product = Product.Create("Produto", 100m, 10);
        _productRepository.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);

        var expiredCupom = new Cupom("VENCIDO", DateTime.UtcNow.AddDays(-1), 10m, DiscountType.Percentage);
        _cupomRepository.Setup(r => r.GetByCodeAsync("VENCIDO", It.IsAny<CancellationToken>())).ReturnsAsync(expiredCupom);

        var handler = CreateHandler();
        var command = new CreateCartCommand([new CreateCartItemRequest(product.Id, 1)], "VENCIDO");

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
    }

    [Fact]
    public async Task Handle_WithDuplicateProductLines_AggregatesQuantityBeforeValidatingStock()
    {
        var product = Product.Create("Produto", 100m, 15);
        _productRepository.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);

        var handler = CreateHandler();
        var command = new CreateCartCommand(
        [
            new CreateCartItemRequest(product.Id, 10),
            new CreateCartItemRequest(product.Id, 10)
        ], null);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
        Assert.Equal(15, product.Quantity);
    }
}
