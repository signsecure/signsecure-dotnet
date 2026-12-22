using System;
using System.Text.Json;
using SignSecure;

internal static class ModelContractTest
{
    public static void Run()
    {
        var balance = JsonSerializer.Deserialize<CreditBalance>("""
            {"context":"workspace_member","allocatedCredits":10,"usedAllocatedCredits":0,"remainingCredits":10}
            """, Serialization.Options)!;
        if (!balance.IsOrganizationMember || balance.Used != 0 || balance.RemainingCredits != 10)
            throw new Exception("Member credit fields lost.");

        var transaction = JsonSerializer.Deserialize<CreditTransaction>("""
            {"documentId":"doc","balanceAfter":null}
            """, Serialization.Options)!;
        if (transaction.EnvelopeId != "doc" || transaction.BalanceAfter is not null)
            throw new Exception("Masked transaction decoded incorrectly.");

        var usage = JsonSerializer.Deserialize<CreditUsage>("""
            {"period":{"startDate":"2026-01-01","endDate":null},"breakdown":{"stamp":2}}
            """, Serialization.Options)!;
        if (usage.Period?.StartDate?.Year != 2026 || usage.Period.EndDate != null ||
            usage.Breakdown?.OtherReasons["stamp"].GetDouble() != 2)
            throw new Exception("Incorrect usage dates or reason totals.");

        var request = new CreateEnvelopeFromTemplateRequest
        {
            Title = "NDA",
            PrefillValues = [new TemplatePrefillValue("f", "ok", false)]
        };
        var body = JsonSerializer.SerializeToElement(request, Serialization.Options);
        if (body.GetProperty("prefillValues")[0].GetProperty("value").GetBoolean())
            throw new Exception("False prefill value lost.");

        var update = new UpdateTemplateRequest { FormFields = [] };
        if (JsonSerializer.Serialize(update, Serialization.Options) != """{"formFields":[]}""")
            throw new Exception("Clearing template fields must preserve an empty list.");

        var run = JsonSerializer.Deserialize<WorkflowRun>("""
            {"dispatch":{"attempted":true,"success":false,"error":"failed"}}
            """, Serialization.Options)!;
        if (run.Dispatch?.Success != false || run.Dispatch.Error != "failed")
            throw new Exception("Workflow dispatch failure lost.");
    }
}
