using SignSecure;

namespace SignSecure.Examples;

/// <summary>
/// Demonstrates the typed error hierarchy and typed detail accessors.
/// </summary>
public static class ErrorHandling
{
    public static async Task RunAsync()
    {
        using var client = new SignSecureClient();

        try
        {
            // Intentionally invalid: missing required fileName-derived data, etc.
            await client.Envelopes.GetAsync("envelope_that_does_not_exist");
        }
        catch (NotFoundException ex)
        {
            Console.WriteLine($"404 Not found — code={ex.Code}, requestId={ex.RequestId}");
        }
        catch (ValidationException ex)
        {
            Console.WriteLine($"400 Validation failed — {ex.Message}");
            var details = ex.ValidationDetails();
            if (details is not null)
            {
                foreach (var (field, errors) in details.FieldErrors)
                {
                    Console.WriteLine($"  {field}: {string.Join(", ", errors)}");
                }
            }
        }
        catch (AuthenticationException ex)
        {
            Console.WriteLine($"401 Unauthorized — check your API key. requestId={ex.RequestId}");
        }
        catch (PermissionException ex)
        {
            Console.WriteLine($"403 Forbidden — {ex.Message}");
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
        catch (ConflictException ex)
        {
            Console.WriteLine($"409 Conflict — {ex.Message}");
        }
        catch (ServerException ex)
        {
            Console.WriteLine($"5xx Server error — {ex.Message} (requestId={ex.RequestId})");
        }
        catch (TimeoutException ex)
        {
            Console.WriteLine($"Request timed out — {ex.Message}");
        }
        catch (NetworkException ex)
        {
            Console.WriteLine($"Network failure — {ex.Message}");
        }
        catch (ApiException ex)
        {
            // Catch-all for any other non-2xx status.
            Console.WriteLine($"API error {ex.StatusCode} {ex.Code}: {ex.Message}");
        }
        catch (SignSecureException ex)
        {
            // Base type — configuration errors and anything else the SDK throws.
            Console.WriteLine($"SDK error: {ex.Message}");
        }
    }
}
