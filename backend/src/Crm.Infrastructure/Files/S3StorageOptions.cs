namespace Crm.Infrastructure.Files;

public sealed class S3StorageOptions
{
    public string Bucket { get; init; } = string.Empty;
    public string Region { get; init; } = "us-east-1";
}

