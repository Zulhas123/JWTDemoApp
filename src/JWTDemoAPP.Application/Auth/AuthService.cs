using JWTDemoAPP.Application.Abstractions;
using JWTDemoAPP.Application.Common;
using JWTDemoAPP.Domain.Users;

namespace JWTDemoAPP.Application.Auth;

public sealed class AuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IDateTimeProvider _clock;

    public AuthService(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        IDateTimeProvider clock)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _clock = clock;
    }

    public async Task<Result<AuthResult>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return Result<AuthResult>.Failure("auth.invalid_email", "Email is required.");

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
            return Result<AuthResult>.Failure("auth.weak_password", "Password must be at least 6 characters.");

        var existing = await _users.GetByEmailAsync(request.Email, cancellationToken);
        if (existing is not null)
            return Result<AuthResult>.Failure("auth.email_taken", "A user with that email already exists.");

        var passwordHash = _passwordHasher.Hash(request.Password);
        var user = new User(Guid.NewGuid(), request.Email, passwordHash, _clock.UtcNow);
        await _users.AddAsync(user, cancellationToken);

        var token = _jwtTokenGenerator.Generate(user);
        return Result<AuthResult>.Success(new AuthResult(user.Id, user.Email, token));
    }

    public async Task<Result<AuthResult>> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return Result<AuthResult>.Failure("auth.invalid_credentials", "Invalid email or password.");

        var user = await _users.GetByEmailAsync(request.Email, cancellationToken);
        if (user is null || !_passwordHasher.Verify(user.PasswordHash, request.Password))
            return Result<AuthResult>.Failure("auth.invalid_credentials", "Invalid email or password.");

        var token = _jwtTokenGenerator.Generate(user);
        return Result<AuthResult>.Success(new AuthResult(user.Id, user.Email, token));
    }
}

