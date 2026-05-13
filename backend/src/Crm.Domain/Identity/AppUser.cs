using Crm.Domain.Common;

namespace Crm.Domain.Identity;

public sealed class AppUser : Entity
{
    private AppUser()
    {
    }

    public AppUser(string email, string displayName, string passwordHash)
    {
        Email = email.Trim().ToLowerInvariant();
        DisplayName = displayName.Trim();
        PasswordHash = passwordHash;
    }

    public string Email { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public bool MfaEnabled { get; private set; }
    public string? MfaSecret { get; private set; }
    public string? GoogleSubject { get; private set; }
    public DateTimeOffset? LastLoginAt { get; private set; }

    public void MarkLoggedIn()
    {
        LastLoginAt = DateTimeOffset.UtcNow;
        Touch();
    }

    public void EnableMfa(string secret)
    {
        MfaSecret = secret;
        MfaEnabled = true;
        Touch();
    }

    public void LinkGoogleAccount(string googleSubject)
    {
        GoogleSubject = googleSubject;
        Touch();
    }
}
