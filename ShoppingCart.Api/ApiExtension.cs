using System.Text.Json.Serialization;
using Scalar.AspNetCore;
using ShoppingCart.Api.Common;

namespace ShoppingCart.Api;

public static class ApiExtension
{
    private const string AngularDevCorsPolicy = "AngularDev";

    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddOpenApi();
        services.AddProblemDetails();
        services.AddExceptionHandler<ValidationExceptionHandler>();
        services.ConfigureHttpJsonOptions(options =>
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        services.AddCors(options =>
            options.AddPolicy(AngularDevCorsPolicy, policy =>
                policy.WithOrigins("http://localhost:4200")
                    .AllowAnyHeader()
                    .AllowAnyMethod()));

        return services;
    }

    public static WebApplication UseApi(this WebApplication app)
    {
        app.UseExceptionHandler();

        app.MapOpenApi();
        app.MapScalarApiReference();

        app.UseCors(AngularDevCorsPolicy);

        return app;
    }
}
