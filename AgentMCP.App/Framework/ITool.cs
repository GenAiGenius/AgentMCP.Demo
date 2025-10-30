namespace Microsoft.Agent.Framework;

/// <summary>
/// Defines a tool that can be used by an agent.
/// Tools provide specific capabilities like calling external APIs.
/// </summary>
public interface ITool
{
    string Name { get; }
    string Description { get; }
    
    /// <summary>
    /// Execute the tool with the given parameters.
    /// </summary>
    Task<ToolResult> ExecuteAsync(Dictionary<string, object> parameters, CancellationToken cancellationToken = default);
}
