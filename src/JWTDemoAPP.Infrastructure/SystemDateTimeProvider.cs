using JWTDemoAPP.Application.Abstractions;

namespace JWTDemoAPP.Infrastructure;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}

