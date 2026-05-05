using JWTDemoAPP.Application.Abstractions;
using JWTDemoAPP.Domain.Users;

namespace JWTDemoAPP.Tests;

internal sealed class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<Guid, User> _byId = new();

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        _byId.TryGetValue(id, out var user);
        return Task.FromResult(user);
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var match = _byId.Values.SingleOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(match);
    }

    public Task AddAsync(User user, CancellationToken cancellationToken)
    {
        _byId.Add(user.Id, user);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(User user, CancellationToken cancellationToken)
    {
        _byId[user.Id] = user;
        return Task.CompletedTask;
    }
}

