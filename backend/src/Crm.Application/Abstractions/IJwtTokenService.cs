namespace Crm.Application.Abstractions;

public interface IJwtTokenService
{
    string CreateAccessToken(Guid userId, Guid tenantId, string email, IReadOnlyCollection<string> roles);
}

