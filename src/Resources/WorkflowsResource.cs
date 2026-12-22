namespace SignSecure.Resources;

/// <summary>Reusable, versioned workflow definitions and launches.</summary>
public sealed class WorkflowsResource
{
    private readonly SignSecureTransport _transport;

    /// <summary>Creates a workflow resource using the supplied client transport.</summary>
    public WorkflowsResource(SignSecureTransport transport) => _transport = transport;
    private static string E(string value) => Uri.EscapeDataString(value);

    /// <summary>Lists workflow definitions in the current API key scope.</summary>
    public async Task<IReadOnlyList<WorkflowDefinition>> ListAsync(CancellationToken cancellationToken = default)
        => (await _transport.SendAsync<WorkflowListResponse>(HttpVerb.Get, "/workflows", cancellationToken: cancellationToken)).Items;

    /// <summary>Creates a definition and its first draft. The response contains definition and version entries.</summary>
    public Task<Dictionary<string, object?>> CreateAsync(object request, CancellationToken cancellationToken = default)
        => _transport.SendAsync<Dictionary<string, object?>>(HttpVerb.Post, "/workflows", body: request, cancellationToken: cancellationToken);

    /// <summary>Gets a workflow definition and its version history by workflow ID.</summary>
    public Task<WorkflowDefinition> GetAsync(string id, CancellationToken cancellationToken = default)
        => _transport.SendAsync<WorkflowDefinition>(HttpVerb.Get, $"/workflows/{E(id)}", cancellationToken: cancellationToken);

    /// <summary>Updates metadata or draft configuration. Publish the draft to use it in new launches.</summary>
    public Task<WorkflowDefinition> UpdateAsync(string id, object request, CancellationToken cancellationToken = default)
        => _transport.SendAsync<WorkflowDefinition>(HttpVerb.Patch, $"/workflows/{E(id)}", body: request, cancellationToken: cancellationToken);

    /// <summary>Publishes the current draft and returns the newly published version.</summary>
    public Task<WorkflowVersion> PublishAsync(string id, CancellationToken cancellationToken = default)
        => _transport.SendAsync<WorkflowVersion>(HttpVerb.Post, $"/workflows/{E(id)}/publish", cancellationToken: cancellationToken);

    /// <summary>Creates a document using the latest published version. Check the returned dispatch result before assuming invitations were sent.</summary>
    public Task<WorkflowRun> RunAsync(string id, object request, CancellationToken cancellationToken = default)
        => _transport.SendAsync<WorkflowRun>(HttpVerb.Post, $"/workflows/{E(id)}/runs", body: request, cancellationToken: cancellationToken);
}
