using System.Text.Json;
using System.Text.Json.Serialization;

namespace SignSecure;

/// <summary>
/// A single credit transaction.
/// </summary>
public sealed record CreditTransaction
{
    /// <summary>The transaction id.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;

    /// <summary>The transaction type.</summary>
    [JsonPropertyName("type")] public CreditTransactionType Type { get; init; }

    /// <summary>The amount of credits.</summary>
    [JsonPropertyName("amount")] public double Amount { get; init; }

    /// <summary>The balance after this transaction, or null when the workspace balance is hidden.</summary>
    [JsonPropertyName("balanceAfter")] public double? BalanceAfter { get; init; }

    /// <summary>A short reason code.</summary>
    [JsonPropertyName("reason")] public string? Reason { get; init; }

    /// <summary>A human-readable description.</summary>
    [JsonPropertyName("description")] public string? Description { get; init; }

    /// <summary>The related envelope id, if any.</summary>
    [JsonPropertyName("documentId")] public string? DocumentId { get; init; }

    /// <summary>Compatibility alias for <see cref="DocumentId"/>.</summary>
    [JsonIgnore] public string? EnvelopeId { get => DocumentId; init => DocumentId = value; }

    /// <summary>The related signature method, if any.</summary>
    [JsonPropertyName("signatureMethod")] public string? SignatureMethod { get; init; }

    /// <summary>The origin of the transaction.</summary>
    [JsonPropertyName("source")] public CreditTransactionSource Source { get; init; }

    /// <summary>When the transaction occurred.</summary>
    [JsonPropertyName("createdAt")] public DateTimeOffset CreatedAt { get; init; }
}

/// <summary>
/// The current credit balance. The shape varies by the API key's context
/// (personal vs. organization owner/admin vs. organization member). This record
/// exposes all possible fields as nullable; inspect <see cref="Context"/> and the
/// presence of <see cref="WalletBalance"/> / <see cref="Allocated"/> to
/// distinguish the variants.
/// </summary>
public sealed record CreditBalance
{
    /// <summary>The balance context is personal, organization, or workspace_member.</summary>
    [JsonPropertyName("context")] public string Context { get; init; } = string.Empty;

    /// <summary>Current spendable credit balance (present in all variants).</summary>
    [JsonPropertyName("balance")] public double Balance { get; init; }

    /// <summary>Lifetime credits consumed (personal and org owner/admin).</summary>
    [JsonPropertyName("totalUsed")] public double? TotalUsed { get; init; }

    /// <summary>Lifetime credits added (personal and org owner/admin).</summary>
    [JsonPropertyName("totalAdded")] public double? TotalAdded { get; init; }

    /// <summary>The organization id (organization contexts only).</summary>
    [JsonPropertyName("organizationId")] public string? OrganizationId { get; init; }

    /// <summary>Total credits in the org wallet (org owner/admin only).</summary>
    [JsonPropertyName("walletBalance")] public double? WalletBalance { get; init; }

    /// <summary>Total credits allocated to this member (org member only).</summary>
    [JsonPropertyName("allocatedCredits")] public double? AllocatedCredits { get; init; }

    /// <summary>Credits consumed by this member from their allocation (org member only).</summary>
    [JsonPropertyName("usedAllocatedCredits")] public double? UsedAllocatedCredits { get; init; }

    /// <summary>The unused part of the member's allocation.</summary>
    [JsonPropertyName("remainingCredits")] public double? RemainingCredits { get; init; }

    /// <summary>Compatibility alias for <see cref="AllocatedCredits"/>.</summary>
    [JsonIgnore] public double? Allocated { get => AllocatedCredits; init => AllocatedCredits = value; }

    /// <summary>Compatibility alias for <see cref="UsedAllocatedCredits"/>.</summary>
    [JsonIgnore] public double? Used { get => UsedAllocatedCredits; init => UsedAllocatedCredits = value; }

    /// <summary>Whether this is a personal-context balance.</summary>
    [JsonIgnore] public bool IsPersonal => Context == "personal";

    /// <summary>Whether this is an organization owner/admin balance (has a wallet balance).</summary>
    [JsonIgnore] public bool IsOrganizationOwner => Context == "organization" && WalletBalance is not null;

    /// <summary>Whether this is an organization member balance (has an allocation).</summary>
    [JsonIgnore] public bool IsOrganizationMember =>
        Context == "workspace_member" || (Context == "organization" && Allocated is not null);
}

/// <summary>
/// The date range covered by a <see cref="CreditUsage"/> result.
/// </summary>
public sealed record CreditUsagePeriod
{
    /// <summary>Start of the usage period.</summary>
    [JsonPropertyName("startDate")] public DateTimeOffset? StartDate { get; init; }

    /// <summary>End of the usage period.</summary>
    [JsonPropertyName("endDate")] public DateTimeOffset? EndDate { get; init; }
}

/// <summary>
/// The per-category breakdown within a <see cref="CreditUsage"/> result.
/// </summary>
public sealed record CreditUsageBreakdown
{
    /// <summary>Credits used for document signing.</summary>
    [JsonPropertyName("document_signing")] public double DocumentSigning { get; init; }

    /// <summary>Credits used for Aadhaar eSign.</summary>
    [JsonPropertyName("aadhaar_esign")] public double AadhaarEsign { get; init; }

    /// <summary>Usage totals for other reason codes returned by the API.</summary>
    [JsonExtensionData] public Dictionary<string, JsonElement> OtherReasons { get; init; } = new();
}

/// <summary>
/// Credit usage statistics for a given period.
/// </summary>
public sealed record CreditUsage
{
    /// <summary>The total credits used in the period.</summary>
    [JsonPropertyName("totalUsed")] public double TotalUsed { get; init; }

    /// <summary>The period covered.</summary>
    [JsonPropertyName("period")] public CreditUsagePeriod? Period { get; init; }

    /// <summary>The per-category breakdown.</summary>
    [JsonPropertyName("breakdown")] public CreditUsageBreakdown? Breakdown { get; init; }
}
