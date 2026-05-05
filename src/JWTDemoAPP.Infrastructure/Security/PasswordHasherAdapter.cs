using JWTDemoAPP.Application.Abstractions;
using Microsoft.AspNetCore.Identity;

namespace JWTDemoAPP.Infrastructure.Security;

public sealed class PasswordHasherAdapter : IPasswordHasher
{
    private readonly PasswordHasher<object> _hasher = new();
    private static readonly object _dummy = new();

    public string Hash(string password) => _hasher.HashPassword(_dummy, password);

    public bool Verify(string passwordHash, string password)
    {
        var result = _hasher.VerifyHashedPassword(_dummy, passwordHash, password);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}

