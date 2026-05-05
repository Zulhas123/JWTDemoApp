namespace JWTDemoAPP.Domain.Users;

public sealed class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }

    public User(Guid id, string email, string passwordHash, DateTimeOffset createdAtUtc)
    {
        if (id == Guid.Empty) throw new ArgumentException("User id must be non-empty.", nameof(id));
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email is required.", nameof(email));
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("PasswordHash is required.", nameof(passwordHash));

        Id = id;
        Email = email.Trim();
        PasswordHash = passwordHash;
        CreatedAtUtc = createdAtUtc;
    }

    public void ChangePasswordHash(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash)) throw new ArgumentException("PasswordHash is required.", nameof(newPasswordHash));
        PasswordHash = newPasswordHash;
    }
}

