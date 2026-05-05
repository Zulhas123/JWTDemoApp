using System.Security.Cryptography;
using System.Text;
using JWTDemoAPP.Application.Abstractions;

namespace JWTDemoAPP.Tests;

internal sealed class SimplePasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    public bool Verify(string passwordHash, string password) => passwordHash == Hash(password);
}

