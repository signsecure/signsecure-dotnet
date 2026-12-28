using SignSecure;

namespace SignSecure.Examples;

/// <summary>
/// Minimal quickstart: create an envelope, upload the PDF, and send it.
/// </summary>
public static class Quickstart
{
    public static async Task RunAsync()
    {
        // Reads SIGNSECURE_API_KEY from the environment (or pass a key explicitly).
        using var client = new SignSecureClient();

        var pdf = await File.ReadAllBytesAsync("contract.pdf");

        // Create + upload in a single convenience call.
        var envelope = await client.Envelopes.CreateAndUploadAsync(pdf, new CreateEnvelopeRequest
        {
            FileName = "contract.pdf",
            Title = "Q3 Contract",
            Recipients = new[]
            {
                new RecipientInput
                {
                    Name = "Jane Doe",
                    Email = "jane@example.com",
                    Role = RecipientRole.Signer,
                    // Where the signature goes, in PDF points from the top left.
                    SignaturePlacement = new CoordinatePlacement
                    {
                        Positions = new[]
                        {
                            new SignaturePosition { PageNumber = 1, X = 48, Y = 600, Width = 200, Height = 56 },
                        },
                    },
                },
            },
        });

        Console.WriteLine($"Created envelope {envelope.Id} ({envelope.Status})");

        var sent = await client.Envelopes.SendAsync(envelope.Id);
        Console.WriteLine($"Sent — status is now {sent.Status}");
    }
}
