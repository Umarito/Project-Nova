using System.Net;

namespace AvrangNova.Frontend.Services.Api;

public class ApiException(HttpStatusCode statusCode, string message, string? payload = null)
    : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;

    public string? Payload { get; } = payload;
}
