# Changelog

All notable changes to the SignSecure .NET SDK are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.2.0] - 2026-12-28

### Added

- Repeat a create, send or launch safely with `client.WithIdempotencyKey(key)`. It sends the `Idempotency-Key` header with `POST` requests.
- Let a signer choose from a list of methods with `SignatureMethods` on a recipient.
- Ask for an Aadhaar biometric signature with `SignatureMethod.AadhaarBiometric`.

## [1.1.0] - 2026-12-22

### Added

- Install the Sign-Pad C# and .NET SDK by SignSecure as `SignSecure.Sign-Pad`.
- Replace the package reference and keep `using SignSecure;` in your code.

## [1.0.0] - 2026-12-22

### Added

- Select a workspace for an All resources key and check the active credit context.
- Create, publish and run reusable workflows. Inspect the run’s dispatch status before retrying.

- Initial release of the official SignSecure .NET SDK targeting `net8.0` with
  zero external dependencies (built on `System.Net.Http` and `System.Text.Json`).
- `SignSecureClient` with configurable `apiKey` (env fallback `SIGNSECURE_API_KEY`),
  `baseUrl` (production default), `timeout` (30s), and `maxRetries` (2), plus a
  public `VERSION` constant (`1.0.0`).
- HTTP transport layer that sends `Authorization: Bearer <apiKey>`,
  `User-Agent: signsecure-dotnet/1.0.0`, and `Accept: application/json`, encodes
  and decodes JSON, enforces a per-attempt timeout, and retries GET requests with exponential
  backoff and full jitter on HTTP 429, 5xx, network, and timeout errors,
  honoring the `Retry-After` header.
- Typed error hierarchy: `SignSecureException` base; `ApiException`
  (`StatusCode`, `Code`, `Details`, `RequestId`, `Timestamp`) with subclasses
  `AuthenticationException` (401), `PermissionException` (403), `NotFoundException`
  (404), `ValidationException` (400/422), `ConflictException` (409),
  `RateLimitException` (429 / 403 usage-limit, exposes `RetryAfter`), and
  `ServerException` (5xx); plus `NetworkException` and `TimeoutException`.
- Fully typed models and enums for every API schema, with exact camelCase wire
  keys and forward-compatible enum handling (unknown values map to `Unknown`).
- `Page<T>` pagination wrapper and `AutoPager<T>` (an `IAsyncEnumerable<T>`) that
  transparently walks all pages of the paginated list endpoints, plus an
  `ItemsResult<T>` wrapper for the two non-paginated `{ items, total }` field lists.
- Resource accessors on `SignSecureClient` — `Health`, `Envelopes`,
  `Recipients`, `FormFields`, `Templates`, `Credits` and `Workflows` — expose
  strongly typed async methods that accept a `CancellationToken`.
  - **Health:** `CheckAsync` (unauthenticated), `InfoAsync`.
  - **Envelopes:** `CreateAsync`, `CreateAndUploadAsync`, `ListAsync`,
    `ListAllAsync`, `GetAsync`, `UpdateAsync`, `DeleteAsync`,
    `GenerateUploadUrlAsync`, `GetDownloadUrlAsync`, `SendAsync`, `GetStatusAsync`,
    `CancelAsync`.
  - **Recipients:** `AddAsync`, `ListAsync`, `RemoveAsync`, `SendReminderAsync`.
  - **FormFields:** `SaveAsync`, `ListAsync`, `DeleteAllAsync`, `DeleteAsync`,
    `GetValuesAsync`.
  - **Templates:** `CreateAsync`, `CreateAndUploadAsync`, `ListAsync`,
    `ListAllAsync`, `GetAsync`, `UpdateAsync`, `DeleteAsync`, `CreateEnvelopeAsync`,
    `DuplicateAsync`.
  - **Credits:** `GetBalanceAsync`, `ListTransactionsAsync`,
    `ListTransactionsAllAsync`, `GetUsageAsync`.
- Presigned multipart S3 upload support on the transport, used by the
  `Envelopes.CreateAndUploadAsync` and `Templates.CreateAndUploadAsync`
  convenience helpers (create a draft, then upload the PDF via the presigned POST).

[1.2.0]: https://github.com/signsecure/signsecure-dotnet/releases/tag/v1.2.0
[1.1.0]: https://github.com/signsecure/signsecure-dotnet/releases/tag/v1.1.0
[1.0.0]: https://github.com/signsecure/signsecure-dotnet/releases/tag/v1.0.0
