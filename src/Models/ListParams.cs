namespace SignSecure;

/// <summary>
/// Query parameters for <see cref="Resources.EnvelopesResource.ListAsync"/> and
/// <see cref="Resources.EnvelopesResource.ListAllAsync"/>. All members are
/// optional; omitted values are not sent.
/// </summary>
public sealed record EnvelopeListParams
{
    /// <summary>The 1-indexed page number to fetch (API default 1).</summary>
    public int? Page { get; init; }

    /// <summary>The page size, i.e. items per page (API default 50).</summary>
    public int? Limit { get; init; }

    /// <summary>Filter by envelope status.</summary>
    public EnvelopeStatus? Status { get; init; }

    /// <summary>Free-text search across envelope titles.</summary>
    public string? Search { get; init; }
}

/// <summary>
/// Sort key for <see cref="TemplateListParams"/>.
/// </summary>
public enum TemplateSortBy
{
    /// <summary>Sort by template name.</summary>
    Name,

    /// <summary>Sort by creation time.</summary>
    CreatedAt,

    /// <summary>Sort by usage count.</summary>
    UsageCount,
}

/// <summary>
/// Sort direction for <see cref="TemplateListParams"/>.
/// </summary>
public enum SortOrder
{
    /// <summary>Ascending order.</summary>
    Ascending,

    /// <summary>Descending order.</summary>
    Descending,
}

/// <summary>
/// Query parameters for <see cref="Resources.TemplatesResource.ListAsync"/> and
/// <see cref="Resources.TemplatesResource.ListAllAsync"/>. All members are
/// optional; omitted values are not sent.
/// </summary>
public sealed record TemplateListParams
{
    /// <summary>The 1-indexed page number to fetch (API default 1).</summary>
    public int? Page { get; init; }

    /// <summary>The page size, i.e. items per page (API default 50).</summary>
    public int? Limit { get; init; }

    /// <summary>Filter by template status.</summary>
    public TemplateStatus? Status { get; init; }

    /// <summary>Free-text search across template names.</summary>
    public string? Search { get; init; }

    /// <summary>Sort key (name, creation time, or usage count).</summary>
    public TemplateSortBy? SortBy { get; init; }

    /// <summary>Sort direction (ascending or descending).</summary>
    public SortOrder? SortOrder { get; init; }
}

/// <summary>
/// Query parameters for
/// <see cref="Resources.CreditsResource.ListTransactionsAsync"/> and
/// <see cref="Resources.CreditsResource.ListTransactionsAllAsync"/>. All members
/// are optional; omitted values are not sent.
/// </summary>
public sealed record CreditTransactionListParams
{
    /// <summary>The 1-indexed page number to fetch (API default 1).</summary>
    public int? Page { get; init; }

    /// <summary>The page size, i.e. items per page (API default 50).</summary>
    public int? Limit { get; init; }

    /// <summary>Filter by transaction type (consume, add, or refund).</summary>
    public CreditTransactionType? Type { get; init; }
}

/// <summary>
/// Query parameters for <see cref="Resources.CreditsResource.GetUsageAsync"/>.
/// Both members are optional; omitted values are not sent.
/// </summary>
public sealed record CreditUsageParams
{
    /// <summary>Inclusive start of the usage window (ISO-8601 date, e.g. <c>2026-01-01</c>).</summary>
    public string? StartDate { get; init; }

    /// <summary>Inclusive end of the usage window (ISO-8601 date, e.g. <c>2026-01-31</c>).</summary>
    public string? EndDate { get; init; }
}
