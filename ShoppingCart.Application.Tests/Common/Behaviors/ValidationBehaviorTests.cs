using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Moq;
using ShoppingCart.Application.Common.Behaviors;

namespace ShoppingCart.Application.Tests.Common.Behaviors;

public class ValidationBehaviorTests
{
    public sealed record TestRequest(string Name) : IRequest<string>;

    [Fact]
    public async Task Handle_WithNoValidators_CallsNext()
    {
        var behavior = new ValidationBehavior<TestRequest, string>([]);
        var nextCalled = false;

        var response = await behavior.Handle(new TestRequest("ok"), _ =>
        {
            nextCalled = true;
            return Task.FromResult("ok");
        }, CancellationToken.None);

        Assert.True(nextCalled);
        Assert.Equal("ok", response);
    }

    [Fact]
    public async Task Handle_WhenValidationPasses_CallsNext()
    {
        var validator = new Mock<IValidator<TestRequest>>();
        validator
            .Setup(v => v.ValidateAsync(It.IsAny<TestRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        var behavior = new ValidationBehavior<TestRequest, string>([validator.Object]);
        var nextCalled = false;

        var response = await behavior.Handle(new TestRequest("ok"), _ =>
        {
            nextCalled = true;
            return Task.FromResult("ok");
        }, CancellationToken.None);

        Assert.True(nextCalled);
        Assert.Equal("ok", response);
    }

    [Fact]
    public async Task Handle_WhenValidationFails_ThrowsValidationExceptionWithoutCallingNext()
    {
        var failures = new List<ValidationFailure> { new("Name", "Nome é obrigatório") };
        var validator = new Mock<IValidator<TestRequest>>();
        validator
            .Setup(v => v.ValidateAsync(It.IsAny<TestRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(failures));

        var behavior = new ValidationBehavior<TestRequest, string>([validator.Object]);
        var nextCalled = false;

        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            behavior.Handle(new TestRequest(""), _ =>
            {
                nextCalled = true;
                return Task.FromResult("ok");
            }, CancellationToken.None));

        Assert.False(nextCalled);
        Assert.Contains(exception.Errors, e => e.PropertyName == "Name");
    }
}
