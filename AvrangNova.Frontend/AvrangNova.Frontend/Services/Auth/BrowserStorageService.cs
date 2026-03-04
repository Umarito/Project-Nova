using Microsoft.JSInterop;

namespace AvrangNova.Frontend.Services.Auth;

public class BrowserStorageService(IJSRuntime jsRuntime)
{
    private const string TokenKey = "avrang.jwt";
    private readonly IJSRuntime _jsRuntime = jsRuntime;

    public async Task<string?> GetTokenAsync()
    {
        try
        {
            return await _jsRuntime.InvokeAsync<string?>("avrangStorage.get", TokenKey);
        }
        catch
        {
            return null;
        }
    }

    public async Task SetTokenAsync(string token)
    {
        await _jsRuntime.InvokeVoidAsync("avrangStorage.set", TokenKey, token);
    }

    public async Task RemoveTokenAsync()
    {
        await _jsRuntime.InvokeVoidAsync("avrangStorage.remove", TokenKey);
    }
}
