using Crm.Application.Abstractions;
using Crm.Domain.Identity;
using Crm.Domain.Tenants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Crm.Application.Auth;

public sealed record RegisterCompanyCommand(string CompanyName, string Slug, string OwnerName, string OwnerEmail, string Password)
    : IRequest<AuthResult>;

public sealed record AuthResult(string AccessToken, string RefreshToken, Guid TenantId, Guid UserId, string Email, string DisplayName);

public sealed class RegisterCompanyCommandHandler(IApplicationDbContext dbContext, IJwtTokenService jwtTokenService)
    : IRequestHandler<RegisterCompanyCommand, AuthResult>
{
    public async Task<AuthResult> Handle(RegisterCompanyCommand request, CancellationToken cancellationToken)
    {
        var slug = request.Slug.Trim().ToLowerInvariant();
        var email = request.OwnerEmail.Trim().ToLowerInvariant();

        if (await dbContext.Tenants.AnyAsync(x => x.Slug == slug, cancellationToken))
        {
            throw new InvalidOperationException("Company slug is already registered.");
        }

        if (await dbContext.Users.AnyAsync(x => x.Email == email, cancellationToken))
        {
            throw new InvalidOperationException("A user with this email already exists.");
        }

        var tenant = new Tenant(request.CompanyName, slug, email);
        var user = new AppUser(email, request.OwnerName, BCrypt.Net.BCrypt.HashPassword(request.Password));
        var member = new TenantMember(tenant.Id, user.Id, "Owner");
        var refreshToken = SecureToken.Create();
        var refreshTokenEntity = new RefreshToken(user.Id, tenant.Id, SecureToken.Hash(refreshToken), DateTimeOffset.UtcNow.AddDays(30));
        var session = new UserSession(tenant.Id, user.Id, "registration", "company-registration");

        dbContext.Tenants.Add(tenant);
        dbContext.Users.Add(user);
        dbContext.TenantMembers.Add(member);
        dbContext.RefreshTokens.Add(refreshTokenEntity);
        dbContext.UserSessions.Add(session);

        await dbContext.SaveChangesAsync(cancellationToken);

        var token = jwtTokenService.CreateAccessToken(user.Id, tenant.Id, user.Email, ["Owner"]);
        return new AuthResult(token, refreshToken, tenant.Id, user.Id, user.Email, user.DisplayName);
    }
}
