using System.Net.Http.Json;
using Identity.Application.Common.Interfaces;
using Identity.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using System.Net.Http.Json;

namespace Identity.IntegrationTests;

public sealed class RegisterUserTests : IClassFixture<IdentityApiFactory>
{
    private readonly IdentityApiFactory _factory;

    public RegisterUserTests(IdentityApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task RegisterUser_ReturnsCreated_AndStoresHashedPassword()
    {
        var client = _factory.CreateClient();

        var request = new
        {
            email = $"user-{Guid.NewGuid()}@example.com",
            phone = "+15551234567",
            password = "P@ssw0rd!123"
        };

        var response = await client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IIdentityDbContext>();

        var userResult = await dbContext.GetUserByEmailAsync(request.email, CancellationToken.None);
        Assert.True(userResult.IsSuccess);
        Assert.NotNull(userResult.Value);

        var user = userResult.Value!;
        Assert.NotEqual(request.password, user.Password.HashedValue);
    }
}