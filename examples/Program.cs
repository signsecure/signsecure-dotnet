using SignSecure.Examples;

// Simple dispatcher: `dotnet run -- <example>`.
var which = args.Length > 0 ? args[0].ToLowerInvariant() : "quickstart";

Task task = which switch
{
    "quickstart" => Quickstart.RunAsync(),
    "full" or "full-signing-workflow" => FullSigningWorkflow.RunAsync(),
    "errors" or "error-handling" => ErrorHandling.RunAsync(),
    "pagination" => PaginationExample.RunAsync(),
    _ => throw new ArgumentException(
        $"Unknown example '{which}'. Try: quickstart | full | errors | pagination"),
};

await task;
