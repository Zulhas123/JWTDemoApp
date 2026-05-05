# JWTDemoAPP (Clean Architecture + JWT)

Minimal but real-world-structured .NET solution demonstrating:

- Clean Architecture layers (Domain, Application, Infrastructure, Presentation/API)
- SOLID + dependency inversion (Application defines abstractions; Infrastructure implements them)
- JWT-based authentication with register/login
- Basic user management (`/api/users/me`)
- A small test runner validating core auth behavior

## Tech stack

- .NET `net10.0`
- ASP.NET Core Web API (controllers)
- JWT Bearer authentication (symmetric signing key)
- File-based persistence for users (JSON) to keep dependencies minimal/offline-friendly

## Folder structure

```
src/
  JWTDemoAPP.Domain/           # Entities + domain rules (no external dependencies)
  JWTDemoAPP.Application/      # Use-cases + abstractions (depends on Domain)
  JWTDemoAPP.Infrastructure/   # Implementations (JWT, hashing, persistence, DI)
  JWTDemoAPP.Api/              # Presentation (HTTP API, DI composition root)
tests/
  JWTDemoAPP.Tests/            # Lightweight test runner (no NuGet test packages)
```

## Architecture (what goes where)

- **Domain** (`src/JWTDemoAPP.Domain`)
  - `Users/User.cs`: core entity.
- **Application** (`src/JWTDemoAPP.Application`)
  - `Abstractions/*`: interfaces the app needs (repositories, hashing, JWT, clock).
  - `Auth/AuthService.cs`: register/login use-cases.
  - `Common/Result.cs`: tiny `Result<T>` for success/failure without extra dependencies.
- **Infrastructure** (`src/JWTDemoAPP.Infrastructure`)
  - `Security/JwtTokenGenerator.cs`: JWT creation.
  - `Security/PasswordHasherAdapter.cs`: wraps ASP.NET Core password hashing.
  - `Persistence/FileUserRepository.cs`: JSON file repository.
  - `DependencyInjection.cs`: registers implementations + configures JWT bearer auth.
- **API** (`src/JWTDemoAPP.Api`)
  - `Program.cs`: composition root.
  - `Controllers/*`: HTTP endpoints.

The dependency direction is always inward:

`Api -> (Application + Infrastructure) -> Application -> Domain`

## API endpoints

- `GET /api/health` (public)
- `POST /api/auth/register` (public)
  - body: `{ "email": "user@example.com", "password": "password1" }`
- `POST /api/auth/login` (public)
  - body: `{ "email": "user@example.com", "password": "password1" }`
- `GET /api/users/me` (requires `Authorization: Bearer <token>`)

## Configuration (JWT + storage)

Configuration is read via normal ASP.NET Core configuration providers (appsettings + environment variables).

### JWT settings

- `Jwt:Issuer`
- `Jwt:Audience`
- `Jwt:Key` (**required**, min 32 chars)
- `Jwt:AccessTokenMinutes`

In development, `src/JWTDemoAPP.Api/appsettings.Development.json` contains a dev-only key so you can run immediately.
For real usage, set the key via environment variables or user-secrets.

PowerShell example (recommended for local runs):

```powershell
$env:Jwt__Key="replace_with_a_long_random_secret_at_least_32_chars"
```

### User storage (file)

- `Storage:UsersFilePath` (default: `App_Data/users.json` relative to API content root)

PowerShell example:

```powershell
$env:Storage__UsersFilePath="App_Data/users.json"
```

## Running the API

From the repo root:

```powershell
dotnet run --project src/JWTDemoAPP.Api/JWTDemoAPP.Api.csproj
```

Then try:

1) `POST /api/auth/register`
2) `POST /api/auth/login` (copy `accessToken`)
3) `GET /api/users/me` with header `Authorization: Bearer <accessToken>`

Users are persisted to `src/JWTDemoAPP.Api/App_Data/users.json` by default.

## Running tests

This repo includes a lightweight console-based test runner (so it works even without restoring test framework packages).

```powershell
dotnet run --project tests/JWTDemoAPP.Tests/JWTDemoAPP.Tests.csproj
```

It validates:

- Register then login works
- Login fails with invalid password
- Generated JWT can be validated with expected issuer/audience/signing key

## Extending the project (common interview talking points)

### Replace file storage with a database (recommended next step)

The only thing `AuthService` needs is `IUserRepository`. To switch persistence:

1. Implement `IUserRepository` in `Infrastructure` (e.g., EF Core repository).
2. Swap the registration in `src/JWTDemoAPP.Infrastructure/DependencyInjection.cs`.

### Add roles/permissions

1. Add role data to `Domain.Users.User` (or a separate aggregate).
2. Add role claims in `JwtTokenGenerator`.
3. Use `[Authorize(Policy = "...")]` or `[Authorize(Roles = "...")]` in the API.

### Add standard unit/integration tests

If you have access to NuGet, you can replace the console runner with a conventional test project:

- xUnit or NUnit for unit tests
- `Microsoft.AspNetCore.Mvc.Testing` for API integration tests

The current `tests/JWTDemoAPP.Tests` project is intentionally dependency-free to keep this demo portable.

## Development process (what was done and why)

1. **Created a solution** (`JWTDemoAPP.sln`) with `src/` and `tests/` roots.
2. **Split into layers** to enforce clean dependency direction.
3. **Defined abstractions in Application** (`IUserRepository`, `IPasswordHasher`, `IJwtTokenGenerator`, `IDateTimeProvider`) to follow dependency inversion.
4. **Implemented Infrastructure adapters** (JWT, hashing, and persistence) with single responsibilities.
5. **Composed everything in the API** (`Program.cs`) as the only place where concrete implementations are wired up.
6. **Added a minimal test runner** to validate core behavior without extra package complexity.

