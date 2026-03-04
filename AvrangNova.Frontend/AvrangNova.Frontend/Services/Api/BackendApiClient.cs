using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AvrangNova.Frontend.Services.Ui;

namespace AvrangNova.Frontend.Services.Api;

public class BackendApiClient(HttpClient httpClient, LoadingStateService loadingStateService)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient = httpClient;
    private readonly LoadingStateService _loadingStateService = loadingStateService;

    public Task<T> GetAsync<T>(string path, object? query, CancellationToken ct = default)
    {
        var url = query is null ? path : QueryStringBuilder.Build(path, query);
        return SendAsync<T>(new HttpRequestMessage(HttpMethod.Get, url), ct);
    }

    public Task<T> GetAsync<T>(string path, object? queryA, object? queryB, CancellationToken ct = default)
    {
        var url = QueryStringBuilder.Build(path, queryA, queryB);
        return SendAsync<T>(new HttpRequestMessage(HttpMethod.Get, url), ct);
    }

    public Task<T> PostAsync<T>(string path, object body, CancellationToken ct = default) =>
        SendWithBodyAsync<T>(HttpMethod.Post, path, body, ct);

    public Task<T> PutAsync<T>(string path, object body, CancellationToken ct = default) =>
        SendWithBodyAsync<T>(HttpMethod.Put, path, body, ct);

    public Task<T> DeleteAsync<T>(string path, CancellationToken ct = default) =>
        SendAsync<T>(new HttpRequestMessage(HttpMethod.Delete, path), ct);

    private Task<T> SendWithBodyAsync<T>(HttpMethod method, string path, object body, CancellationToken ct)
    {
        var request = new HttpRequestMessage(method, path)
        {
            Content = new StringContent(JsonSerializer.Serialize(body, JsonOptions), Encoding.UTF8, "application/json")
        };

        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        return SendAsync<T>(request, ct);
    }

    private async Task<T> SendAsync<T>(HttpRequestMessage request, CancellationToken ct)
    {
        _loadingStateService.Start();

        try
        {
            try
            {
                using var response = await _httpClient.SendAsync(request, ct);
                var payload = await response.Content.ReadAsStringAsync(ct);

                if (!response.IsSuccessStatusCode)
                {
                    throw new ApiException(response.StatusCode, BuildErrorMessage(response.StatusCode, payload), payload);
                }

                if (typeof(T) == typeof(object) || string.IsNullOrWhiteSpace(payload))
                {
                    return (T)(object)new object();
                }

                var result = JsonSerializer.Deserialize<T>(payload, JsonOptions);

                if (result is null)
                {
                    throw new ApiException(HttpStatusCode.InternalServerError, "Empty response payload from API.", payload);
                }

                return result;
            }
            catch (ApiException)
            {
                throw;
            }
            catch (HttpRequestException ex)
            {
                throw new ApiException(
                    HttpStatusCode.ServiceUnavailable,
                    "Cannot connect to backend API. Verify API is running and BaseUrl is correct.",
                    ex.Message);
            }
            catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
            {
                throw new ApiException(
                    HttpStatusCode.RequestTimeout,
                    "Backend API request timed out.",
                    ex.Message);
            }
        }
        finally
        {
            _loadingStateService.Stop();
        }
    }

    private static string BuildErrorMessage(HttpStatusCode statusCode, string payload)
    {
        var fallback = statusCode switch
        {
            HttpStatusCode.BadRequest => "Request validation failed.",
            HttpStatusCode.Unauthorized => "Authorization required.",
            HttpStatusCode.Forbidden => "Access denied.",
            HttpStatusCode.NotFound => "Resource not found.",
            _ => "API request failed."
        };

        if (string.IsNullOrWhiteSpace(payload))
        {
            return fallback;
        }

        try
        {
            using var doc = JsonDocument.Parse(payload);
            var root = doc.RootElement;

            if (root.TryGetProperty("errors", out var errorsElement))
            {
                if (errorsElement.ValueKind == JsonValueKind.Array)
                {
                    var messages = errorsElement.EnumerateArray()
                        .Select(x => x.GetString())
                        .Where(x => !string.IsNullOrWhiteSpace(x));
                    var joined = string.Join(" ", messages);
                    return string.IsNullOrWhiteSpace(joined) ? fallback : joined;
                }

                if (errorsElement.ValueKind == JsonValueKind.Object)
                {
                    var validationMessages = new List<string>();
                    foreach (var prop in errorsElement.EnumerateObject())
                    {
                        if (prop.Value.ValueKind != JsonValueKind.Array)
                        {
                            continue;
                        }

                        validationMessages.AddRange(
                            prop.Value.EnumerateArray()
                                .Select(x => x.GetString())
                                .Where(x => !string.IsNullOrWhiteSpace(x))!);
                    }

                    var joined = string.Join(" ", validationMessages);
                    return string.IsNullOrWhiteSpace(joined) ? fallback : joined;
                }
            }

            if (root.TryGetProperty("message", out var messageElement))
            {
                var message = messageElement.GetString();
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return message;
                }
            }
        }
        catch
        {
            // Fallback to raw payload below when API doesn't return JSON.
        }

        return $"{fallback} {payload}";
    }
}
