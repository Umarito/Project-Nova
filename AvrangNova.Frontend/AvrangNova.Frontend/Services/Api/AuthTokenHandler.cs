using System.Net;
using AvrangNova.Frontend.Services.Auth;
using AvrangNova.Frontend.Services.Ui;

namespace AvrangNova.Frontend.Services.Api;

public class AuthTokenHandler(
    BrowserStorageService storageService,
    JwtAuthenticationStateProvider authProvider,
    ToastService toastService) : DelegatingHandler
{
    private readonly BrowserStorageService _storageService = storageService;
    private readonly JwtAuthenticationStateProvider _authProvider = authProvider;
    private readonly ToastService _toastService = toastService;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await _storageService.GetTokenAsync();

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await _authProvider.ClearTokenAsync();
            _toastService.ShowError("?????? ???????. ??????? ?????.");
        }
        else if (response.StatusCode == HttpStatusCode.Forbidden)
        {
            _toastService.ShowError("???????????? ???? ??? ????? ????????.");
        }

        return response;
    }
}
