using ShoppingCart.Api;
using ShoppingCart.Api.Endpoints;
using ShoppingCart.Application;
using ShoppingCart.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApi();
builder.Services.AddApplication();
builder.Services.AddPersistence(builder.Configuration);

var app = builder.Build();

app.UseApi();
app.UseHttpsRedirection();

app.MapProductEndpoints();
app.MapCupomEndpoints();
app.MapCartEndpoints();

app.Run();
