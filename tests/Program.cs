using System.Net;
using SignSecure;

ModelContractTest.Run();
await IdempotencyTest.RunAsync();

const string workspace = "X-SignSecure-Workspace-Id";
const string baseUrl = "https://api.example.test/api/v1";
var handler = new RecordingHandler();
using var http = new HttpClient(handler);
using var client = new SignSecureClient(new SignSecureClientOptions
{
    ApiKey = "test",
    BaseUrl = baseUrl,
    WorkspaceId = "slug:acme",
    HttpClient = http,
    MaxRetries = 1,
    DefaultHeaders = new Dictionary<string, string> { [workspace.ToLowerInvariant()] = "old" }
});

await client.Health.CheckAsync();
try
{
    await client.Templates.CreateEnvelopeAsync("tpl", new CreateEnvelopeFromTemplateRequest { Title = "Offer" });
    throw new Exception("Expected template creation to fail.");
}
catch (ServerException) { }

if (handler.Requests.Count != 3 ||
    handler.Requests.Take(2).Any(r => r.Method != HttpMethod.Get ||
        r.RequestUri?.AbsoluteUri != baseUrl + "/health" ||
        r.Headers.Authorization != null || r.Headers.Contains(workspace)))
{
    throw new Exception("Expected two unauthenticated health checks and exactly one POST.");
}

var post = handler.Requests.Last();
if (post.Method != HttpMethod.Post || post.RequestUri?.AbsoluteUri != baseUrl + "/templates/tpl/documents" ||
    post.Headers.Authorization?.ToString() != "Bearer test" || post.Headers.GetValues(workspace).Single() != "slug:acme")
{
    throw new Exception("Incorrect template request or workspace headers.");
}

handler.Statuses.Enqueue(HttpStatusCode.TooManyRequests);
handler.Statuses.Enqueue(HttpStatusCode.Forbidden);
using var quotaClient = new SignSecureClient(new SignSecureClientOptions
{
    ApiKey = "test", BaseUrl = baseUrl, HttpClient = http, MaxRetries = 2
});
try
{
    await quotaClient.Health.InfoAsync();
    throw new Exception("Expected a quota failure.");
}
catch (RateLimitException ex) when (ex.StatusCode == 403 && handler.Requests.Count == 5) { }

foreach (var invalid in new[] { "", " ", "slug:", "a\r\nb", "a,b" })
{
    try
    {
        using var invalidClient = new SignSecureClient(new SignSecureClientOptions { ApiKey = "test", WorkspaceId = invalid });
        throw new Exception("Invalid workspace selector accepted.");
    }
    catch (SignSecureConfigurationException) { }
}

internal sealed class RecordingHandler : HttpMessageHandler
{
    public List<HttpRequestMessage> Requests { get; } = new();
    public Queue<HttpStatusCode> Statuses { get; } = new(new[]
    {
        HttpStatusCode.ServiceUnavailable, HttpStatusCode.OK, HttpStatusCode.ServiceUnavailable
    });

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request);
        var status = Statuses.Dequeue();
        var body = status == HttpStatusCode.Forbidden
            ? "{\"code\":\"FORBIDDEN\",\"message\":\"API key usage limit exceeded\"}"
            : "{}";
        return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });
    }
}
