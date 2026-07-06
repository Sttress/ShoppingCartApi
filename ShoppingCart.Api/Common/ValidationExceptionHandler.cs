using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingCart.Api.Common;

/// <summary>
/// Intercepta <see cref="ValidationException"/> do FluentValidation lançada pelo
/// ValidationBehavior e retorna 400 <see cref="ValidationProblemDetails"/>.
/// Registrado via services.AddExceptionHandler&lt;ValidationExceptionHandler&gt;()
/// e ativado com app.UseExceptionHandler().
/// </summary>
internal sealed class ValidationExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not ValidationException validationException)
        {
            return false;
        }

        var errors = validationException.Errors
            .GroupBy(f => f.PropertyName, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).ToArray());

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        await httpContext.Response.WriteAsJsonAsync(
            new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Um ou mais erros de validação ocorreram.",
            },
            cancellationToken);

        return true;
    }
}
