using ShoppingCart.Application.Common;
using ShoppingCart.Domain;

namespace ShoppingCart.Api.Common;

public static class ResultExtensions
{
    public static IResult ToHttpResult<T>(this Result<T> result) =>
        result.IsSuccess ? Results.Ok(result.Value) : ToProblem(result.Error);

    public static IResult ToHttpResult(this Result result) =>
        result.IsSuccess ? Results.Ok() : ToProblem(result.Error);

    private static IResult ToProblem(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        };

        var title = error.Type switch
        {
            ErrorType.NotFound => "Recurso não encontrado",
            ErrorType.Validation => "Erro de validação",
            ErrorType.Conflict => "Conflito de estado",
            _ => "Erro na requisição"
        };

        return Results.Problem(
            title: title,
            detail: error.Message,
            statusCode: statusCode,
            extensions: new Dictionary<string, object?> { ["errorCode"] = error.Code });
    }
}
