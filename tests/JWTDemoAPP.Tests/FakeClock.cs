using JWTDemoAPP.Application.Abstractions;

namespace JWTDemoAPP.Tests;

internal sealed class FakeClock : IDateTimeProvider
{
    public DateTimeOffset UtcNow { get; set; } = new DateTimeOffset(2026, 5, 5, 0, 0, 0, TimeSpan.Zero);
}

