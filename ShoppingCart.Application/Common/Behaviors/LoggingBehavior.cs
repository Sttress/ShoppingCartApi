using MediatR;
using Microsoft.Extensions.Logging;

namespace ShoppingCart.Application.Common.Behaviors;

public sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var name = typeof(TRequest).Name;

        logger.LogInformation("[ShoppingCart] → {Request}", name);

        try
        {
            var response = await next(cancellationToken);
            logger.LogInformation("[ShoppingCart] ✓ {Request}", name);
            return response;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[ShoppingCart] ✗ {Request}", name);
            throw;
        }
    }
}
