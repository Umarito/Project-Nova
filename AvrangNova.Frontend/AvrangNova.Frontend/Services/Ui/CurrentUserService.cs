using AvrangNova.Frontend.Services.Auth;
using Microsoft.AspNetCore.Components.Authorization;

namespace AvrangNova.Frontend.Services.Ui;

public class CurrentUserService(AuthenticationStateProvider authStateProvider)
{
    private readonly AuthenticationStateProvider _authStateProvider = authStateProvider;

    public async Task<bool> IsAuthenticatedAsync()
    {
        var auth = await _authStateProvider.GetAuthenticationStateAsync();
        return auth.User.Identity?.IsAuthenticated ?? false;
    }

    public async Task<string?> GetUserIdAsync()
    {
        var auth = await _authStateProvider.GetAuthenticationStateAsync();
        var claim = auth.User.Claims.FirstOrDefault(c =>
            c.Type.Contains("nameidentifier", StringComparison.OrdinalIgnoreCase) ||
            c.Type.Equals("sub", StringComparison.OrdinalIgnoreCase));

        return claim?.Value;
    }

    public async Task<string?> GetEmailAsync()
    {
        var auth = await _authStateProvider.GetAuthenticationStateAsync();
        var claim = auth.User.Claims.FirstOrDefault(c =>
            c.Type.Contains("email", StringComparison.OrdinalIgnoreCase));

        return claim?.Value;
    }
}
