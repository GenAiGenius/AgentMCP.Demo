namespace Microsoft.Agent.Framework;

/// <summary>
/// Represents the result of an agent execution.
/// </summary>
public class AgentResult
{
    public bool Success { get; set; }
    public string? Output { get; set; }
    public string? Error { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }

    public static AgentResult CreateSuccess(string output, Dictionary<string, object>? metadata = null)
    {
        return new AgentResult
        {
            Success = true,
            Output = output,
            Metadata = metadata
        };
    }

    public static AgentResult CreateError(string error)
    {
        return new AgentResult
        {
            Success = false,
            Error = error
        };
    }
}
