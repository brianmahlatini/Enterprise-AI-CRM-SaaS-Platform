namespace Crm.Infrastructure.Auth;

public sealed class JwtOptions
{
    public string Issuer { get; init; } = "EnterpriseCrm";
    public string Audience { get; init; } = "EnterpriseCrm.Web";
    public string SigningKey { get; init; } = string.Empty;
    public int ExpiryMinutes { get; init; } = 30;
}

