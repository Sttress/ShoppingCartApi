namespace ShoppingCart.Application.Common;

public enum ErrorType
{
    Failure,
    NotFound,
    Validation
}

public record Error(string Code, string Message, ErrorType Type = ErrorType.Failure)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);
    public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation);
    public static Error Failure(string code, string message) => new(code, message, ErrorType.Failure);
}

public sealed record ValidationError(IReadOnlyDictionary<string, string[]> Failures)
    : Error("Validation.Failed", "Um ou mais erros de validação ocorreram.", ErrorType.Validation)
{
    public static ValidationError FromFailures(IEnumerable<FluentValidation.Results.ValidationFailure> failures) =>
        new(failures
            .GroupBy(f => f.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).ToArray()));
}
