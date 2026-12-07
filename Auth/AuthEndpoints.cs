using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Options;

namespace BackendDevModule2.Auth;

public record LoginRequest(string Username, string Password);

/// <summary>Bound from the "Auth" section of appsettings.json.</summary>
public sealed class AuthOptions
{
    public const string Section = "Auth";
    public string Username { get; init; } = "";
    public string Password { get; init; } = "";
}

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/login", Login)
            .AllowAnonymous()
            .WithTags("Auth")
            .WithSummary("Log in and receive a bearer token");
        return app;
    }

    // ponytail: single demo account from config; swap for a user store with hashed passwords when real users log in
    private static Results<SignInHttpResult, UnauthorizedHttpResult> Login(LoginRequest req, IOptions<AuthOptions> options)
    {
        var cfg = options.Value;
        if (!SecureEquals(req.Username, cfg.Username) || !SecureEquals(req.Password, cfg.Password))
            return TypedResults.Unauthorized();

        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, req.Username)], BearerTokenDefaults.AuthenticationScheme);
        return TypedResults.SignIn(new ClaimsPrincipal(identity), authenticationScheme: BearerTokenDefaults.AuthenticationScheme);
    }

    // Constant-time compare so response timing doesn't leak how much of the secret matched.
    private static bool SecureEquals(string? a, string b) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a ?? ""), Encoding.UTF8.GetBytes(b));
}
