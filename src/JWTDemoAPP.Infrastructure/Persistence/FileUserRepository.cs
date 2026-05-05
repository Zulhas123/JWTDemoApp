using System.Text.Json;
using JWTDemoAPP.Application.Abstractions;
using JWTDemoAPP.Domain.Users;
using JWTDemoAPP.Infrastructure.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace JWTDemoAPP.Infrastructure.Persistence;

public sealed class FileUserRepository : IUserRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string _absolutePath;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public FileUserRepository(IOptions<StorageOptions> options, IHostEnvironment env)
    {
        var relativePath = options.Value.UsersFilePath;
        _absolutePath = Path.IsPathRooted(relativePath)
            ? relativePath
            : Path.Combine(env.ContentRootPath, relativePath);
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            var users = await LoadAsync(cancellationToken);
            return users.SingleOrDefault(u => u.Id == id);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email)) return null;
        var normalized = email.Trim().ToUpperInvariant();

        await _lock.WaitAsync(cancellationToken);
        try
        {
            var users = await LoadAsync(cancellationToken);
            return users.SingleOrDefault(u => u.Email.Trim().ToUpperInvariant() == normalized);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            var users = await LoadAsync(cancellationToken);
            if (users.Any(u => u.Email.Trim().Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("User already exists.");

            users.Add(user);
            await SaveAsync(users, cancellationToken);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task UpdateAsync(User user, CancellationToken cancellationToken)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            var users = await LoadAsync(cancellationToken);
            var index = users.FindIndex(u => u.Id == user.Id);
            if (index < 0) throw new InvalidOperationException("User not found.");
            users[index] = user;
            await SaveAsync(users, cancellationToken);
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<List<User>> LoadAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_absolutePath)) return [];

        await using var stream = new FileStream(_absolutePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        var users = await System.Text.Json.JsonSerializer.DeserializeAsync<List<User>>(stream, SerializerOptions, cancellationToken);
        return users ?? [];
    }

    private async Task SaveAsync(List<User> users, CancellationToken cancellationToken)
    {
        var dir = Path.GetDirectoryName(_absolutePath);
        if (!string.IsNullOrWhiteSpace(dir))
            Directory.CreateDirectory(dir);

        var tmpPath = _absolutePath + ".tmp";
        await using (var stream = new FileStream(tmpPath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            await System.Text.Json.JsonSerializer.SerializeAsync(stream, users, SerializerOptions, cancellationToken);
        }

        File.Copy(tmpPath, _absolutePath, overwrite: true);
        File.Delete(tmpPath);
    }
}

