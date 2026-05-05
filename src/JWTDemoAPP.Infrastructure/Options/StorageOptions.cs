namespace JWTDemoAPP.Infrastructure.Options;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    public string UsersFilePath { get; init; } = "App_Data/users.json";
}

