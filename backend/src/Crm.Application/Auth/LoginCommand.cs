using Crm.Application.Abstractions;
using Crm.Domain.Identity;
using Crm.Domain.Tenants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Crm.Application.Auth;

public sealed record LoginCommand(string Email, string Password, string TenantSlug) : IRequest<AuthResult>;

public sealed class LoginCommandHandler(IApplicationDbContext dbContext, IJwtTokenService jwtTokenService)
    : IRequestHandler<LoginCommand, AuthResult>
{
    public async Task<AuthResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var tenantSlug = request.TenantSlug.Trim().ToLowerInvariant();
        var tenant = await dbContext.Tenants.SingleOrDefaultAsync(x => x.Slug == tenantSlug, cancellationToken)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");
        var user = await dbContext.Users.SingleOrDefaultAsync(x => x.Email == email, cancellationToken)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");
        var member = await dbContext.TenantMembers.SingleOrDefaultAsync(x => x.TenantId == tenant.Id && x.UserId == user.Id, cancellationToken)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        user.MarkLoggedIn();
        var refreshToken = SecureToken.Create();
        dbContext.RefreshTokens.Add(new RefreshToken(user.Id, tenant.Id, SecureToken.Hash(refreshToken), DateTimeOffset.UtcNow.AddDays(30)));
        dbContext.UserSessions.Add(new UserSession(tenant.Id, user.Id, "login", "password-login"));
        await dbContext.SaveChangesAsync(cancellationToken);

        var token = jwtTokenService.CreateAccessToken(user.Id, tenant.Id, user.Email, [member.Role]);
        return new AuthResult(token, refreshToken, tenant.Id, user.Id, user.Email, user.DisplayName);
    }
}

public sealed record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResult>;

public sealed class RefreshTokenCommandHandler(IApplicationDbContext dbContext, IJwtTokenService jwtTokenService)
    : IRequestHandler<RefreshTokenCommand, AuthResult>
{
    public async Task<AuthResult> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = SecureToken.Hash(request.RefreshToken);
        var storedToken = await dbContext.RefreshTokens.SingleOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken)
            ?? throw new UnauthorizedAccessException("Invalid refresh token.");

        if (!storedToken.IsActive)
        {
            throw new UnauthorizedAccessException("Refresh token expired or revoked.");
        }

        var user = await dbContext.Users.SingleAsync(x => x.Id == storedToken.UserId, cancellationToken);
        var roles = await dbContext.TenantMembers
            .Where(x => x.TenantId == storedToken.TenantId && x.UserId == user.Id)
            .Select(x => x.Role)
            .ToListAsync(cancellationToken);

        storedToken.Revoke();
        var refreshToken = SecureToken.Create();
        dbContext.RefreshTokens.Add(new RefreshToken(user.Id, storedToken.TenantId, SecureToken.Hash(refreshToken), DateTimeOffset.UtcNow.AddDays(30)));
        await dbContext.SaveChangesAsync(cancellationToken);

        var accessToken = jwtTokenService.CreateAccessToken(user.Id, storedToken.TenantId, user.Email, roles);
        return new AuthResult(accessToken, refreshToken, storedToken.TenantId, user.Id, user.Email, user.DisplayName);
    }
}

public sealed record EnableMfaCommand : IRequest<MfaSetupResult>;
public sealed record MfaSetupResult(string Secret, string RecoveryCode);

public sealed class EnableMfaCommandHandler(IApplicationDbContext dbContext, ICurrentUser currentUser)
    : IRequestHandler<EnableMfaCommand, MfaSetupResult>
{
    public async Task<MfaSetupResult> Handle(EnableMfaCommand request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users.SingleAsync(x => x.Id == currentUser.UserId, cancellationToken);
        var secret = SecureToken.Create()[..32];
        user.EnableMfa(secret);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new MfaSetupResult(secret, SecureToken.Create()[..16]);
    }
}

public sealed record GoogleOAuthLoginCommand(string TenantSlug, string Email, string DisplayName, string GoogleSubject) : IRequest<AuthResult>;

public sealed class GoogleOAuthLoginCommandHandler(IApplicationDbContext dbContext, IJwtTokenService jwtTokenService)
    : IRequestHandler<GoogleOAuthLoginCommand, AuthResult>
{
    public async Task<AuthResult> Handle(GoogleOAuthLoginCommand request, CancellationToken cancellationToken)
    {
        var tenant = await dbContext.Tenants.SingleAsync(x => x.Slug == request.TenantSlug.Trim().ToLowerInvariant(), cancellationToken);
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await dbContext.Users.SingleOrDefaultAsync(x => x.Email == email, cancellationToken);

        if (user is null)
        {
            user = new AppUser(email, request.DisplayName, BCrypt.Net.BCrypt.HashPassword(SecureToken.Create()));
            user.LinkGoogleAccount(request.GoogleSubject);
            dbContext.Users.Add(user);
            dbContext.TenantMembers.Add(new TenantMember(tenant.Id, user.Id, "Sales"));
        }
        else
        {
            user.LinkGoogleAccount(request.GoogleSubject);
        }

        var refreshToken = SecureToken.Create();
        dbContext.RefreshTokens.Add(new RefreshToken(user.Id, tenant.Id, SecureToken.Hash(refreshToken), DateTimeOffset.UtcNow.AddDays(30)));
        await dbContext.SaveChangesAsync(cancellationToken);

        var accessToken = jwtTokenService.CreateAccessToken(user.Id, tenant.Id, user.Email, ["Sales"]);
        return new AuthResult(accessToken, refreshToken, tenant.Id, user.Id, user.Email, user.DisplayName);
    }
}
