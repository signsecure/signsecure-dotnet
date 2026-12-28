using System.Net;
using System.Text.Json;
using SignSecure;

internal static class IdempotencyTest
{
    private const string Header = "Idempotency-Key";

    public static async Task RunAsync()
    {
        var handler = new Handler();
        using var http = new HttpClient(handler);
        using var client = new SignSecureClient(new SignSecureClientOptions
        {
            ApiKey = "test", BaseUrl = "https://api.example.test/api/v1", WorkspaceId = "slug:acme", HttpClient = http,
            DefaultHeaders = new Dictionary<string, string> { [Header.ToLowerInvariant()] = "old" }
        });

        // The key goes with POST requests only and leaves the first client alone.
        using (var once = client.WithIdempotencyKey("order-1042-send"))
        {
            await once.Envelopes.SendAsync("env");
            await once.Transport.SendNoContentAsync(HttpVerb.Patch, "/envelopes/env");
            await once.Transport.SendNoContentAsync(HttpVerb.Get, "/envelopes/env");
        }
        await client.Envelopes.SendAsync("env");
        Expect("POST order-1042-send|PATCH old|GET old|POST old", string.Join("|", handler.Sent), "keys");
        Expect("Bearer test", handler.First!.Headers.Authorization?.ToString(), "authorization");
        Expect("slug:acme", handler.First.Headers.GetValues("X-SignSecure-Workspace-Id").Single(), "workspace");

        // Storage never gets the key.
        handler.Sent.Clear();
        await client.WithIdempotencyKey("create-1").Transport.UploadToPresignedPostAsync(
            new PresignedPostUpload { Url = "https://storage.example.test/upload" }, [1], "offer.pdf");
        Expect("POST ", string.Join("|", handler.Sent), "storage key");

        // A write is sent once, and a key in use is a conflict.
        handler.Sent.Clear();
        handler.Status = HttpStatusCode.Conflict;
        try
        {
            await client.WithIdempotencyKey("k").Envelopes.SendAsync("env");
            throw new Exception("Expected a conflict.");
        }
        catch (ConflictException ex) when (ex.Code == "IDEMPOTENCY_IN_PROGRESS") { }
        Expect("POST k", string.Join("|", handler.Sent), "attempts");

        foreach (var invalid in new[] { "", " ", "a b", "a\r\nb", "a\n", "caf\u00e9", new string('x', 256) })
        {
            try
            {
                client.WithIdempotencyKey(invalid);
            }
            catch (SignSecureConfigurationException)
            {
                continue;
            }
            throw new Exception("Accepted an invalid idempotency key.");
        }
        client.WithIdempotencyKey(new string('x', 255));

        SignatureMethods();
    }

    private static void SignatureMethods()
    {
        const string wire = """["aadhaar_otp","aadhaar_biometric"]""";
        var input = new RecipientInput
        {
            Name = "Asha", SignatureMethod = SignatureMethod.All,
            SignatureMethods = [SignatureMethod.AadhaarOtp, SignatureMethod.AadhaarBiometric]
        };
        var body = JsonSerializer.SerializeToElement(input, Serialization.Options);
        Expect(wire, body.GetProperty("signatureMethods").GetRawText(), "methods sent");
        if (JsonSerializer.Serialize(new RecipientInput { Name = "Asha" }, Serialization.Options).Contains("signatureMethods"))
            throw new Exception("Sent an unset choice of methods.");
        var limited = JsonSerializer.Deserialize<Recipient>($$"""{"signatureMethods":{{wire}}}""", Serialization.Options)!;
        if (!limited.SignatureMethods!.SequenceEqual(input.SignatureMethods))
            throw new Exception("Choice of methods lost.");
        if (JsonSerializer.Deserialize<Recipient>("""{"signatureMethods":null}""", Serialization.Options)!.SignatureMethods != null)
            throw new Exception("An unlimited choice must stay null.");
    }

    private static void Expect(string expected, string? actual, string what)
    {
        if (expected != actual) throw new Exception($"Incorrect {what}: expected {expected}, got {actual}.");
    }

    private sealed class Handler : HttpMessageHandler
    {
        public List<string> Sent { get; } = [];
        public HttpRequestMessage? First { get; private set; }
        public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            First ??= request;
            Sent.Add($"{request.Method} {(request.Headers.TryGetValues(Header, out var keys) ? string.Join(",", keys) : "")}");
            var body = Status == HttpStatusCode.OK ? "{}" : """{"code":"IDEMPOTENCY_IN_PROGRESS","message":"Still running"}""";
            return Task.FromResult(new HttpResponseMessage(Status) { Content = new StringContent(body) });
        }
    }
}
