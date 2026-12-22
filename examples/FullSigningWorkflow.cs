using SignSecure;

namespace SignSecure.Examples;

/// <summary>
/// End-to-end signing workflow: create → upload → add recipients → add fields →
/// send → poll status until completion.
/// </summary>
public static class FullSigningWorkflow
{
    public static async Task RunAsync()
    {
        var email = Environment.GetEnvironmentVariable("SIGNER_EMAIL");
        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidOperationException("Set SIGNER_EMAIL to a test address you control");
        using var client = new SignSecureClient();

        // 1-2. Read the PDF before creating and uploading the draft.
        var pdfBytes = await File.ReadAllBytesAsync("contract.pdf");
        var created = await client.Envelopes.CreateAndUploadAsync(pdfBytes, new CreateEnvelopeRequest
        {
            FileName = "contract.pdf",
            Title = "Mutual NDA",
            Workflow = new WorkflowConfig
            {
                Mode = WorkflowMode.Sequential,
                VerificationMethod = VerificationMethod.EmailVerification,
                EmailNotifications = EmailNotificationPreference.All,
            },
        });

        // 3. Add recipients.
        var added = await client.Recipients.AddAsync(created.Id, new AddRecipientsRequest
        {
            Recipients = new[]
            {
                new RecipientInput { Name = "Alice", Email = email, Role = RecipientRole.Signer, Order = 1 },
            },
        });

        // 4. Add a signature field for the first signer.
        await client.FormFields.SaveAsync(created.Id, new SaveFieldsRequest
        {
            Fields = new[]
            {
                new FormFieldInput
                {
                    Type = FieldType.Signature,
                    FieldKey = "alice_signature",
                    PageNumber = 1, X = 72, Y = 640, Width = 200, Height = 50,
                    RecipientId = added.Recipients[0].Id,
                    Required = true,
                },
            },
        });

        // 5. Send for signing.
        var sent = await client.Envelopes.SendAsync(created.Id);
        Console.WriteLine($"Envelope {sent.EnvelopeId} is now {sent.Status}");

        // 6. Poll status until it reaches a terminal state.
        for (var attempt = 0; attempt < 12; attempt++)
        {
            var progress = await client.Envelopes.GetStatusAsync(created.Id);
            Console.WriteLine($"{progress.CompletedCount}/{progress.TotalRecipients} signed ({progress.Percentage:0}%)");

            if (progress.Status is EnvelopeStatus.Completed or EnvelopeStatus.Rejected or EnvelopeStatus.Expired or EnvelopeStatus.Failed)
            {
                Console.WriteLine($"Final status: {progress.Status}");
                break;
            }

            await Task.Delay(TimeSpan.FromSeconds(10));
        }
    }
}
