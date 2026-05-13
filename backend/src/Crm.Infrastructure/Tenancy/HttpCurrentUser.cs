using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Crm.Application.Abstractions;
using Microsoft.AspNetCore.Http;

namespace Crm.Infrastructure.Tenancy;

public sealed class HttpCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid UserId
    {
        get
        {
            var user = httpContextAccessor.HttpContext?.User;
            var value = user?.FindFirstValue(ClaimTypes.NameIdentifier) ?? user?.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return Guid.TryParse(value, out var userId)
                ? userId
                : throw new InvalidOperationException("User context is required.");
        }
    }

    public string Email => httpContextAccessor.HttpContext?.User.FindFirstValue(JwtRegisteredClaimNames.Email) ?? string.Empty;
}

