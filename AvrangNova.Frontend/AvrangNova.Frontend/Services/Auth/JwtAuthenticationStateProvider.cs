using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace AvrangNova.Frontend.Services.Auth;

public class JwtAuthenticationStateProvider(BrowserStorageService storageService) : AuthenticationStateProvider
{
    private readonly BrowserStorageService _storageService = storageService;
    private ClaimsPrincipal _current = new(new ClaimsIdentity());

    public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
        Task.FromResult(new AuthenticationState(_current));

    public async Task InitializeAsync()
    {
        var token = await _storageService.GetTokenAsync();
        _current = BuildPrincipal(token);
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public async Task SetTokenAsync(string token)
    {
        await _storageService.SetTokenAsync(token);
        _current = BuildPrincipal(token);
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public async Task ClearTokenAsync()
    {
        await _storageService.RemoveTokenAsync();
        _current = new ClaimsPrincipal(new ClaimsIdentity());
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    private static ClaimsPrincipal BuildPrincipal(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return new ClaimsPrincipal(new ClaimsIdentity());
        }

        var handler = new JwtSecurityTokenHandler();

        if (!handler.CanReadToken(token))
        {
            return new ClaimsPrincipal(new ClaimsIdentity());
        }

        var jwt = handler.ReadJwtToken(token);

        if (jwt.ValidTo <= DateTime.UtcNow)
        {
            return new ClaimsPrincipal(new ClaimsIdentity());
        }

        var claims = jwt.Claims.ToList();

        var identity = new ClaimsIdentity(claims, authenticationType: "jwt", ClaimTypes.Name, ClaimTypes.Role);
        return new ClaimsPrincipal(identity);
    }
}
