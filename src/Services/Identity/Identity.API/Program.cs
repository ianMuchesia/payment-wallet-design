using Identity.API.Contracts;
using Identity.API.Utilities;
using Identity.Application;
using Identity.Application.Features.Login;
using Identity.Application.Features.Logout;
using Identity.Application.Features.RefreshToken;
using Identity.Application.Features.RegisterUser;
using Identity.Infrastructure;
using MediatR;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services);
});

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();

app.MapPost("/api/auth/register", async (RegisterUserRequest request, ISender sender) =>
{
    var command = new RegisterUserCommand(request.Email, request.Phone, request.Password);
    var result = await sender.Send(command);
    if (result.IsFailure)
    {
        return result.ToHttpResult();
    }

    return result.ToCreatedResult($"/api/auth/users/{result.Value}");
});

app.MapPost("/api/auth/login", async (LoginRequest request, ISender sender) =>
{
    var command = new LoginCommand(request.Email, request.Password);
    var result = await sender.Send(command);
    return result.ToHttpResult();
});

app.MapPost("/api/auth/refresh", async (RefreshTokenRequest request, ISender sender) =>
{
    var command = new RefreshTokenCommand(request.Token, request.RefreshToken);
    var result = await sender.Send(command);
    return result.ToHttpResult();
});

app.MapPost("/api/auth/logout", async (LogoutRequest request, ISender sender) =>
{
    var command = new LogoutCommand(request.AccessToken);
    var result = await sender.Send(command);
    return result.ToHttpResult();
});

app.Run();

public partial class Program { }
