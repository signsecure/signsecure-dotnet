using SignSecure;

namespace SignSecure.Examples;

/// <summary>
/// Demonstrates manual paging and transparent auto-pagination.
/// </summary>
public static class PaginationExample
{
    public static async Task RunAsync()
    {
        using var client = new SignSecureClient();

        // --- Manual, one page at a time ---
        var firstPage = await client.Envelopes.ListAsync(new EnvelopeListParams
        {
            Page = 1,
            Limit = 25,
            Status = EnvelopeStatus.Pending,
        });

        Console.WriteLine($"Page {firstPage.PageInfo.Page} of {firstPage.PageInfo.TotalPages} " +
                          $"({firstPage.PageInfo.Total} total)");
        foreach (var env in firstPage.Items)
        {
            Console.WriteLine($"  {env.Id}  {env.Title}  [{env.Status}]");
        }

        // --- Auto-pagination: walk every matching envelope across all pages ---
        var count = 0;
        await foreach (var env in client.Envelopes.ListAllAsync(new EnvelopeListParams
        {
            Status = EnvelopeStatus.Completed,
            Limit = 100,
        }))
        {
            count++;
            Console.WriteLine($"{count,4}. {env.Title}");
        }
        Console.WriteLine($"Walked {count} completed envelopes across all pages.");

        // --- Auto-pagination also works for templates, credits, recipients ---
        await foreach (var tx in client.Credits.ListTransactionsAllAsync(new CreditTransactionListParams
        {
            Type = CreditTransactionType.Consume,
        }))
        {
            Console.WriteLine($"{tx.CreatedAt:d}  {tx.Amount}  {tx.Description}");
        }
    }
}
