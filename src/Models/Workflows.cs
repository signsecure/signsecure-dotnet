using System.Text.Json;
using System.Text.Json.Serialization;

namespace SignSecure;

/// <summary>A reusable workflow in the selected personal account or workspace.</summary>
public sealed record WorkflowDefinition
{
    /// <summary>The workflow ID used to retrieve, edit, publish or run this definition.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;
    /// <summary>The workspace ID, or null for a personal definition.</summary>
    [JsonPropertyName("organizationId")] public string? OrganizationId { get; init; }
    /// <summary>The display name shown when selecting a workflow.</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;
    /// <summary>Optional description of when to use the workflow.</summary>
    [JsonPropertyName("description")] public string? Description { get; init; }
    /// <summary>The lifecycle state, such as draft, published or archived.</summary>
    [JsonPropertyName("status")] public string Status { get; init; } = string.Empty;
    /// <summary>The user who owns the workflow.</summary>
    [JsonPropertyName("ownerId")] public string OwnerId { get; init; } = string.Empty;
    /// <summary>The user responsible for maintaining this workflow.</summary>
    [JsonPropertyName("custodianUserId")] public string CustodianUserId { get; init; } = string.Empty;
    /// <summary>The most recent published revision number, or null before first publication.</summary>
    [JsonPropertyName("latestPublishedVersion")] public int? LatestPublishedVersion { get; init; }
    /// <summary>When this resource was created.</summary>
    [JsonPropertyName("createdAt")] public DateTimeOffset CreatedAt { get; init; }
    /// <summary>When this resource last changed.</summary>
    [JsonPropertyName("updatedAt")] public DateTimeOffset UpdatedAt { get; init; }
    /// <summary>Revision history returned with the workflow detail. List results may omit it.</summary>
    [JsonPropertyName("versions")] public IReadOnlyList<WorkflowVersion>? Versions { get; init; }
}

/// <summary>A draft or published revision of a workflow.</summary>
public sealed record WorkflowVersion
{
    /// <summary>The revision ID referenced by documents created from this version.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;
    /// <summary>The ID of the parent workflow definition.</summary>
    [JsonPropertyName("workflowDefinitionId")] public string WorkflowDefinitionId { get; init; } = string.Empty;
    /// <summary>The revision number within the workflow definition.</summary>
    [JsonPropertyName("version")] public int Version { get; init; }
    /// <summary>The lifecycle state, such as draft, published or archived.</summary>
    [JsonPropertyName("status")] public string Status { get; init; } = string.Empty;
    /// <summary>The templates, participants, approval stages and execution policy for this revision.</summary>
    [JsonPropertyName("config")] public JsonElement Config { get; init; }
    /// <summary>The user who created this revision.</summary>
    [JsonPropertyName("createdById")] public string CreatedById { get; init; } = string.Empty;
    /// <summary>The user who published this revision, if published.</summary>
    [JsonPropertyName("publishedById")] public string? PublishedById { get; init; }
    /// <summary>When this revision became available to launch, if published.</summary>
    [JsonPropertyName("publishedAt")] public DateTimeOffset? PublishedAt { get; init; }
    /// <summary>When this resource was created.</summary>
    [JsonPropertyName("createdAt")] public DateTimeOffset CreatedAt { get; init; }
    /// <summary>When this resource last changed.</summary>
    [JsonPropertyName("updatedAt")] public DateTimeOffset UpdatedAt { get; init; }
}

/// <summary>Sending can fail or be deferred even when launch creates a document.</summary>
public sealed record WorkflowDispatch
{
    /// <summary>True when the service attempted to send the new document.</summary>
    [JsonPropertyName("attempted")] public bool Attempted { get; init; }
    /// <summary>Whether sending succeeded. Null when no attempt was made.</summary>
    [JsonPropertyName("success")] public bool? Success { get; init; }
    /// <summary>Failure details from a send attempt, if any.</summary>
    [JsonPropertyName("error")] public string? Error { get; init; }
}

/// <summary>A document created from a published workflow. Check approval and dispatch separately.</summary>
public sealed record WorkflowRun
{
    /// <summary>The new document ID. Use it to check signing progress before retrying a send.</summary>
    [JsonPropertyName("envelopeId")] public string EnvelopeId { get; init; } = string.Empty;
    /// <summary>The ID of the parent workflow definition.</summary>
    [JsonPropertyName("workflowDefinitionId")] public string WorkflowDefinitionId { get; init; } = string.Empty;
    /// <summary>The published revision ID used for this launch.</summary>
    [JsonPropertyName("workflowVersionId")] public string WorkflowVersionId { get; init; } = string.Empty;
    /// <summary>Whether the service tried to send the document and the outcome of that attempt.</summary>
    [JsonPropertyName("dispatch")] public WorkflowDispatch? Dispatch { get; init; }
    /// <summary>The approval state, such as not_required, pending, approved or rejected.</summary>
    [JsonPropertyName("approvalStatus")] public string ApprovalStatus { get; init; } = string.Empty;
}

internal sealed record WorkflowListResponse
{
    [JsonPropertyName("items")] public IReadOnlyList<WorkflowDefinition> Items { get; init; } = [];
}
