using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace SecureNotes.Web.Services;

public sealed class TokenStore
{
    private const string TokenKey = "sn.access_token";
    private const string ProfileKey = "sn.profile";
    private readonly ProtectedSessionStorage _storage;

    public TokenStore(ProtectedSessionStorage storage)
    {
        _storage = storage;
    }

    public async Task SaveAsync(string token, UserProfile profile)
    {
        await _storage.SetAsync(TokenKey, token);
        await _storage.SetAsync(ProfileKey, profile);
    }

    public async Task<string?> GetTokenAsync()
    {
        try
        {
            var result = await _storage.GetAsync<string>(TokenKey);
            return result.Success ? result.Value : null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<UserProfile?> GetProfileAsync()
    {
        try
        {
            var result = await _storage.GetAsync<UserProfile>(ProfileKey);
            return result.Success ? result.Value : null;
        }
        catch
        {
            return null;
        }
    }

    public async Task ClearAsync()
    {
        await _storage.DeleteAsync(TokenKey);
        await _storage.DeleteAsync(ProfileKey);
    }
}

public sealed class UserProfile
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}
