# Sign-Pad C# and .NET SDK by SignSecure

This server-side client targets [REST API v1](https://docs.signpad.signsecure.in/docs/api-reference).
The default base URL is `https://api.signpad.signsecure.in/api/v1`.
Set `SIGNSECURE_API_KEY` in the server environment. Use a key issued for the same
[environment](https://docs.signpad.signsecure.in/docs/api-reference#environments) as the API.

## Install

Use .NET 8 or later. In your application directory, install [Sign-Pad from NuGet](https://www.nuget.org/packages/SignSecure.Sign-Pad/1.2.0).

```bash
dotnet add package SignSecure.Sign-Pad --version 1.2.0
```

Upgrading from `SignSecure`? Replace the package reference and keep `using SignSecure;` in your code.

### Install from source

Extract the ZIP and keep the directory name shown in the install command.

[Download C# / .NET SDK](https://docs.signpad.signsecure.in/sdks/signsecure-dotnet.zip)

Use .NET 8 or later. Keep the extracted SDK next to your application directory to avoid compiling its source twice. Run this command inside the application directory.

```bash
dotnet add reference ../signsecure-dotnet/SignSecure.csproj
```

## Check your balance

```csharp
using System;
using SignSecure;

using var client = new SignSecureClient();
var credits = await client.Credits.GetBalanceAsync();
Console.WriteLine($"{credits.Context} {credits.Balance}");
```

Use `new SignSecureClientOptions { WorkspaceId = "slug:acme" }` with an All resources key to select a workspace.

An All resources key defaults to personal data. Omit the selector for keys
bound to a single scope. Check `context` for `personal`, `organization` or
`workspace_member` before making changes.

## Send a document

Follow the [full signing example](https://github.com/signsecure/signsecure-dotnet/blob/v1.2.0/examples/FullSigningWorkflow.cs) with a test PDF. Set `SIGNER_EMAIL` to an address you control before running it.
Sending can use credits and notify recipients. The upload helper creates a draft,
then posts the signed form and PDF to storage. Send the draft only after the upload succeeds.

[Reusable workflows](https://docs.signpad.signsecure.in/docs/api-reference/reusable-workflows) let you publish a definition and
launch a document from it. Check the run's `dispatch` result to see whether
invitations went out. See the [SDK guide](https://docs.signpad.signsecure.in/docs/api-reference/sdks#coverage-and-retries)
for operations available through REST.

## Configuration

```csharp
var client = new SignSecureClient(new SignSecureClientOptions
{
    ApiKey     = "signsecure_your_key",             // env fallback: SIGNSECURE_API_KEY
    BaseUrl    = SignSecureClientOptions.ProductionBaseUrl, // default
    Timeout    = TimeSpan.FromSeconds(30),          // per-attempt (default)
    MaxRetries = 2,                                  // default
    UserAgentSuffix = "my-app/1.4",                  // optional; appended to the UA
});
```

| Option            | Default                                   | Notes |
|-------------------|-------------------------------------------|-------|
| `ApiKey`          | *required* (env `SIGNSECURE_API_KEY`)     | Throws at construction if absent. |
| `WorkspaceId` | Omitted | Select a workspace by ID or `slug:acme`, or use `personal`. |
| `BaseUrl`         | `https://api.signpad.signsecure.in/api/v1`       | Use `SignSecureClientOptions.LocalBaseUrl` for local dev. Trailing slash trimmed. |
| `Timeout`         | 30 seconds                                | Applies to each individual HTTP attempt. |
| `MaxRetries`      | 2                                         | Up to 3 total attempts on transient GET failures. |
| `UserAgentSuffix` | none                                      | Appended to `signsecure-dotnet/1.2.0`. |
| `DefaultHeaders`  | none                                      | Applied to API requests. Cannot override `Authorization`. |
| `HttpClient`      | SDK-owned                                 | Inject your own for testing / custom handlers. |

The public SDK version is available as `SignSecureClient.VERSION` (`"1.2.0"`).

---
## Resources

| Accessor            | Operations |
|---------------------|-----------|
| `client.Health`     | `CheckAsync`, `InfoAsync` |
| `client.Envelopes`  | `CreateAsync`, `CreateAndUploadAsync`, `ListAsync`, `GetAsync`, `UpdateAsync`, `DeleteAsync`, `GenerateUploadUrlAsync`, `GetDownloadUrlAsync`, `SendAsync`, `GetStatusAsync`, `CancelAsync` |
| `client.Recipients` | `AddAsync`, `ListAsync`, `RemoveAsync`, `SendReminderAsync` |
| `client.FormFields` | `SaveAsync`, `ListAsync`, `DeleteAllAsync`, `DeleteAsync`, `GetValuesAsync` |
| `client.Templates`  | `CreateAsync`, `CreateAndUploadAsync`, `ListAsync`, `GetAsync`, `UpdateAsync`, `DeleteAsync`, `CreateEnvelopeAsync`, `DuplicateAsync` |
| `client.Credits`    | `GetBalanceAsync`, `ListTransactionsAsync`, `GetUsageAsync` |
| `client.Workflows` | `ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync`, `PublishAsync`, `RunAsync` |

```csharp
// Health
var health = await client.Health.CheckAsync();      // unauthenticated

// Templates
var template = await client.Templates.GetAsync("tpl_123");

// Reusable workflows
var definitions = await client.Workflows.ListAsync();

// Credits
var balance = await client.Credits.GetBalanceAsync();
Console.WriteLine(balance.IsPersonal ? $"Personal: {balance.Balance}" : $"Org: {balance.Balance}");
```

---

## Error handling

Retry guidance below applies only to GET requests. A 403 usage limit requires a quota or key change.

Every non-2xx response is mapped to a typed exception derived from
`SignSecureException`. Each `ApiException` carries `StatusCode`, `Code`,
`Details`, `RequestId`, and `Timestamp`.

```csharp
try
{
    await client.Envelopes.GetAsync("does_not_exist");
}
catch (NotFoundException ex)
{
    Console.WriteLine($"Not found (requestId={ex.RequestId})");
}
catch (ValidationException ex)
{
    // Typed accessor for VALIDATION_ERROR details.
    var vd = ex.ValidationDetails();
    foreach (var (field, errors) in vd?.FieldErrors ?? new Dictionary<string, IReadOnlyList<string>>())
        Console.WriteLine($"{field}: {string.Join(", ", errors)}");
}
catch (RateLimitException ex)
{
    if (ex.StatusCode == 403)
        Console.WriteLine("API key quota exhausted. Check the key's usage limit.");
    else if (ex.RetryAfter is { } delay)
        Console.WriteLine($"Rate limited. Wait {delay.TotalSeconds}s.");
    else
        Console.WriteLine("Rate limited. Back off before trying again.");
}
catch (ApiException ex)
{
    Console.WriteLine($"API error {ex.StatusCode} {ex.Code}: {ex.Message}");
}
catch (SignSecureException ex)
{
    // NetworkException, TimeoutException, or configuration errors.
    Console.WriteLine($"SDK error: {ex.Message}");
}
```

**Exception hierarchy**

```
SignSecureException
├── SignSecureConfigurationException   (bad config, e.g. no API key)
├── ApiException                       (any non-2xx; StatusCode/Code/Details/RequestId/Timestamp)
│   ├── AuthenticationException        (401)
│   ├── PermissionException            (403, non-rate-limit)
│   ├── NotFoundException              (404)
│   ├── ValidationException            (400/422)
│   ├── ConflictException              (409)
│   ├── RateLimitException             (429 or 403 usage-limit; RetryAfter)
│   └── ServerException                (5xx)                                  [retryable]
├── NetworkException                   (connection failure)                  [retryable]
└── TimeoutException                   (per-request timeout)                 [retryable]
```

---

## Pagination

List endpoints return a typed `Page<T>` with `Items` and `PageInfo`. You can page
manually or let the SDK walk every page for you.

```csharp
// One page at a time.
var page = await client.Envelopes.ListAsync(new EnvelopeListParams { Page = 1, Limit = 50 });
Console.WriteLine($"{page.Items.Count} of {page.PageInfo.Total}");

// Auto-pagination: transparently walks all pages via IAsyncEnumerable.
await foreach (var env in client.Envelopes.ListAllAsync(new EnvelopeListParams { Status = EnvelopeStatus.Pending }))
{
    Console.WriteLine(env.Title);
}
```

Under the hood `ListAllAsync` returns an `AutoPager<T>` (an `IAsyncEnumerable<T>`)
that starts at the requested page and advances while `PageInfo.HasNext` is true.

---

## Retries and timeouts

Each attempt has a 30-second timeout by default. The client retries GET requests
up to twice on transient failures such as HTTP 429, 5xx, timeouts or connection
errors. A 403 usage limit stops immediately. Writes and PDF uploads are
attempted once. Keep the API error's `requestId` for support.

### Repeat a request safely

A send that times out may still have worked. Give the action a key, and make the
same call with the same key to repeat it:

```csharp
await client.WithIdempotencyKey("order-1042-send").Envelopes.SendAsync(id);
```

For 24 hours a repeated `POST` returns the first answer and does nothing new.
Use one key for one action. Without a key, check for an existing document before
you try again. See [the error codes](https://docs.signpad.signsecure.in/docs/api-reference#repeat-requests-safely)
for a key that is still in use or was used for another request.

## Versioning

This SDK follows [Semantic Versioning](https://semver.org). The current version is
**1.2.0**, exposed as `SignSecureClient.VERSION`. It targets version `v1` of the
SignSecure REST API. Breaking changes to the public SDK surface will bump the
major version; new backwards-compatible features bump the minor version; fixes
bump the patch version. Unrecognized enum values returned by newer API versions
deserialize to each enum's `Unknown` member rather than throwing, so forward
compatibility is preserved across minor API additions.

See [CHANGELOG.md](CHANGELOG.md) for release notes.

---

## License

MIT © SignSecure. See [LICENSE](LICENSE).
