using AvrangNova.Frontend.Models;
using AvrangNova.Frontend.Services.Api;
using AvrangNova.Frontend.Services.Ui;
using WebApi.DTOs;

namespace AvrangNova.Frontend.Services.Auth;

public class AuthService(
    BackendApiClient apiClient,
    JwtAuthenticationStateProvider authStateProvider,
    ToastService toastService)
{
    private readonly BackendApiClient _apiClient = apiClient;
    private readonly JwtAuthenticationStateProvider _authStateProvider = authStateProvider;
    private readonly ToastService _toastService = toastService;

    public async Task LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        var response = await _apiClient.PostAsync<AuthTokenResponse>("/api/auth/login", dto, ct);
        await _authStateProvider.SetTokenAsync(response.Token);
        _toastService.ShowSuccess("?? ??????? ????? ? ???????.");
    }

    public async Task RegisterAsync(RegisterDto dto, CancellationToken ct = default)
    {
        var response = await _apiClient.PostAsync<AuthTokenResponse>("/api/auth/register", dto, ct);
        await _authStateProvider.SetTokenAsync(response.Token);
        _toastService.ShowSuccess("??????????? ?????????.");
    }

    public async Task LogoutAsync(CancellationToken ct = default)
    {
        try
        {
            await _apiClient.PostAsync<AuthMessageResponse>("/api/auth/logout", new { }, ct);
        }
        catch
        {
            // Ignore logout transport errors and clear local auth state.
        }

        await _authStateProvider.ClearTokenAsync();
        _toastService.ShowSuccess("?? ????? ?? ???????.");
    }

    public Task<MeResponse> GetProfileAsync(CancellationToken ct = default) =>
        _apiClient.GetAsync<MeResponse>("/api/auth/me", null, ct);
}
