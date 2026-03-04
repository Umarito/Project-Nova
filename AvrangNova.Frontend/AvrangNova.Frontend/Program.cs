using AvrangNova.Frontend.Components;
using AvrangNova.Frontend.Options;
using AvrangNova.Frontend.Services.Api;
using AvrangNova.Frontend.Services.Auth;
using AvrangNova.Frontend.Services.Ui;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorizationCore();
builder.Services.Configure<BackendApiOptions>(builder.Configuration.GetSection("BackendApi"));

builder.Services.AddScoped<LoadingStateService>();
builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<DemoContentService>();
builder.Services.AddScoped<CurrentUserService>();
builder.Services.AddScoped<ShoppingService>();
builder.Services.AddScoped<OrderDraftService>();
builder.Services.AddScoped<BrowserStorageService>();
builder.Services.AddScoped<JwtAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<JwtAuthenticationStateProvider>());
builder.Services.AddScoped<AuthService>();

builder.Services.AddTransient<AuthTokenHandler>();
builder.Services.AddHttpClient<BackendApiClient>((sp, client) =>
{
    var options = sp.GetRequiredService<IOptions<BackendApiOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl);
})
.AddHttpMessageHandler<AuthTokenHandler>();

builder.Services.AddScoped<AttributesApiService>();
builder.Services.AddScoped<BannersApiService>();
builder.Services.AddScoped<BrandsApiService>();
builder.Services.AddScoped<CartItemsApiService>();
builder.Services.AddScoped<CartsApiService>();
builder.Services.AddScoped<CategoriesApiService>();
builder.Services.AddScoped<CitiesApiService>();
builder.Services.AddScoped<ContactMessagesApiService>();
builder.Services.AddScoped<InstallmentsApiService>();
builder.Services.AddScoped<OrderItemsApiService>();
builder.Services.AddScoped<OrdersApiService>();
builder.Services.AddScoped<PagesApiService>();
builder.Services.AddScoped<ProductAttributesApiService>();
builder.Services.AddScoped<ProductImagesApiService>();
builder.Services.AddScoped<ProductsApiService>();
builder.Services.AddScoped<ReviewsApiService>();
builder.Services.AddScoped<StoreLocationsApiService>();
builder.Services.AddScoped<UsersApiService>();
builder.Services.AddScoped<WishlistsApiService>();
builder.Services.AddScoped<MailTestingApiService>();
builder.Services.AddScoped<ApiCoverageService>();

// If the default port is already in use (common during iterative development),
// pick a free local port and use it so the host starts instead of crashing.
int defaultPort = 5214;
int portToUse = defaultPort;
bool portChanged = false;

bool IsPortInUse(int port)
{
    try
    {
        var props = System.Net.NetworkInformation.IPGlobalProperties.GetIPGlobalProperties();
        return props.GetActiveTcpListeners().Any(ep => ep.Port == port);
    }
    catch
    {
        return false;
    }
}

int GetFreePort()
{
    var listener = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
    listener.Start();
    var port = ((System.Net.IPEndPoint)listener.LocalEndpoint).Port;
    listener.Stop();
    return port;
}

if (IsPortInUse(defaultPort))
{
    var free = GetFreePort();
    builder.WebHost.UseUrls($"http://localhost:{free}");
    portToUse = free;
    portChanged = true;
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(AvrangNova.Frontend.Client._Imports).Assembly);

try
{
    if (portChanged)
    {
        Console.WriteLine($"Default port {defaultPort} was in use — starting on http://localhost:{portToUse} instead.");
    }

    app.Run();
}
catch (System.IO.IOException ex) when (ex.Message?.Contains("address already in use", StringComparison.OrdinalIgnoreCase) == true || ex.InnerException is Microsoft.AspNetCore.Connections.AddressInUseException)
{
    // As a last resort, try one more time on a fresh free port.
    var free = GetFreePort();
    Console.WriteLine($"Port bind failed; retrying on http://localhost:{free}");
    builder.WebHost.UseUrls($"http://localhost:{free}");
    var retryApp = builder.Build();
    retryApp.UseHttpsRedirection();
    retryApp.UseAntiforgery();
    retryApp.MapStaticAssets();
    retryApp.MapRazorComponents<App>()
        .AddInteractiveServerRenderMode()
        .AddInteractiveWebAssemblyRenderMode()
        .AddAdditionalAssemblies(typeof(AvrangNova.Frontend.Client._Imports).Assembly);
    retryApp.Run();
}
