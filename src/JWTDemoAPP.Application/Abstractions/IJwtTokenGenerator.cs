using JWTDemoAPP.Domain.Users;

namespace JWTDemoAPP.Application.Abstractions;

public interface IJwtTokenGenerator
{
    string Generate(User user);
}

