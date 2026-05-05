using System.IdentityModel.Tokens.Jwt;
using System.Text;
using JWTDemoAPP.Application.Auth;
using Microsoft.IdentityModel.Tokens;

namespace JWTDemoAPP.Tests;

internal static class Program
{
    private static async Task<int> Main()
    {
        try
        {
            await Auth_Register_Then_Login_Works();
            await Auth_Invalid_Password_Fails();
            Jwt_Token_Can_Be_Validated();

            Console.WriteLine("All tests passed.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Test failure:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }

    private static async Task Auth_Register_Then_Login_Works()
    {
        var repo = new InMemoryUserRepository();
        var clock = new FakeClock();
        var auth = new AuthService(repo, new SimplePasswordHasher(), new SimpleJwtTokenGenerator(), clock);

        var register = await auth.RegisterAsync(new RegisterRequest("user@example.com", "password1"), CancellationToken.None);
        AssertEx.True(register.IsSuccess, "Register should succeed.");
        AssertEx.NotNull(register.Value, "Register result should contain a value.");
        AssertEx.Equal("user@example.com", register.Value!.Email, "Email should match.");

        var login = await auth.LoginAsync(new LoginRequest("user@example.com", "password1"), CancellationToken.None);
        AssertEx.True(login.IsSuccess, "Login should succeed.");
        AssertEx.NotNull(login.Value, "Login result should contain a value.");
        AssertEx.Equal(register.Value!.UserId, login.Value!.UserId, "Login should return same user id.");
    }

    private static async Task Auth_Invalid_Password_Fails()
    {
        var repo = new InMemoryUserRepository();
        var clock = new FakeClock();
        var auth = new AuthService(repo, new SimplePasswordHasher(), new SimpleJwtTokenGenerator(), clock);

        var register = await auth.RegisterAsync(new RegisterRequest("user2@example.com", "password1"), CancellationToken.None);
        AssertEx.True(register.IsSuccess, "Register should succeed.");

        var login = await auth.LoginAsync(new LoginRequest("user2@example.com", "wrongpass"), CancellationToken.None);
        AssertEx.True(!login.IsSuccess, "Login should fail with wrong password.");
        AssertEx.NotNull(login.Error, "Login failure should include an error.");
    }

    private static void Jwt_Token_Can_Be_Validated()
    {
        var handler = new JwtSecurityTokenHandler();
        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = SimpleJwtTokenGenerator.Issuer,
            ValidateAudience = true,
            ValidAudience = SimpleJwtTokenGenerator.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SimpleJwtTokenGenerator.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(1),
        };

        var fakeUser = new JWTDemoAPP.Domain.Users.User(Guid.NewGuid(), "x@example.com", "hash", DateTimeOffset.UtcNow);
        var token = new SimpleJwtTokenGenerator().Generate(fakeUser);

        handler.ValidateToken(token, parameters, out var validatedToken);
        AssertEx.NotNull(validatedToken, "Validated token should not be null.");
    }
}

