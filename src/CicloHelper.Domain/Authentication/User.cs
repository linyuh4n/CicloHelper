using CicloHelper.Domain.Common;

namespace CicloHelper.Domain.Authentication;

public sealed class User : BaseEntity
{
    private User() { } // EF Core

    public User(string normalizedEmail, UserRole role = UserRole.User, AuthProvider provider = AuthProvider.EmailCode)
    {
        NormalizedEmail = normalizedEmail;
        Role = role;
        Provider = provider;
    }

    public string NormalizedEmail { get; private set; } = string.Empty;
    public string? DisplayName { get; private set; }
    public UserRole Role { get; private set; }
    public AuthProvider Provider { get; private set; }
    public DateTimeOffset? LastLoginAtUtc { get; private set; }
    public bool IsActive { get; private set; } = true;

    public void RecordLogin()
    {
        LastLoginAtUtc = DateTimeOffset.UtcNow;
        SetUpdatedAt();
    }

    public void SetDisplayName(string displayName)
    {
        DisplayName = displayName;
        SetUpdatedAt();
    }

    public void Deactivate()
    {
        IsActive = false;
        SetUpdatedAt();
    }
}
