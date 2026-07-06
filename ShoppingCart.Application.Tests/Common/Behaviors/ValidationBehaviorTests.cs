using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Moq;
using ShoppingCart.Application.Common;
using ShoppingCart.Application.Common.Behaviors;

namespace ShoppingCart.Application.Tests.Common.Behaviors;

public class ValidationBehaviorTests
{
    public sealed record TestRequest(string Name) : IRequest<Result<string>>;

    [Fact]
    public async Task Handle_WithNoValidators_CallsNext()
    {
        var behavior = new ValidationBehavior<TestRequest, Result<string>>([]);
        var nextCalled = false;

        var response = await behavior.Handle(new TestRequest("ok"), _ =>
        {
            nextCalled = true;
            return Task.FromResult(Result.Success("ok"));
        }, CancellationToken.None);

        Assert.True(nextCalled);
        Assert.True(response.IsSuccess);
    }

    [Fact]
    public async Task Handle_WhenValidationPasses_CallsNext()
    {
        var validator = new Mock<IValidator<TestRequest>>();
        validator
            .Setup(v => v.ValidateAsync(It.IsAny<TestRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        var behavior = new ValidationBehavior<TestRequest, Result<string>>([validator.Object]);
        var nextCalled = false;

        var response = await behavior.Handle(new TestRequest("ok"), _ =>
        {
            nextCalled = true;
            return Task.FromResult(Result.Success("ok"));
        }, CancellationToken.None);

        Assert.True(nextCalled);
        Assert.True(response.IsSuccess);
    }

    [Fact]
    public async Task Handle_WhenValidationFails_ReturnsFailureWithoutCallingNext()
    {
        var failures = new List<ValidationFailure> { new("Name", "Nome é obrigatório") };
        var validator = new Mock<IValidator<TestRequest>>();
        validator
            .Setup(v => v.ValidateAsync(It.IsAny<TestRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(failures));

        var behavior = new ValidationBehavior<TestRequest, Result<string>>([validator.Object]);
        var nextCalled = false;

        var response = await behavior.Handle(new TestRequest(""), _ =>
        {
            nextCalled = true;
            return Task.FromResult(Result.Success("ok"));
        }, CancellationToken.None);

        Assert.False(nextCalled);
        Assert.True(response.IsFailure);
        var validationError = Assert.IsType<ValidationError>(response.Error);
        Assert.Contains("Name", validationError.Failures.Keys);
    }
}
