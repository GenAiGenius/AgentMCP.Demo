namespace Microsoft.Agent.Framework;

/// <summary>
/// Represents the result of a tool execution.
/// </summary>
public class ToolResult
{
    public bool Success { get; set; }
    public object? Data { get; set; }
    public string? Error { get; set; }

    public static ToolResult CreateSuccess(object data)
    {
        return new ToolResult
        {
            Success = true,
            Data = data
        };
    }

    public static ToolResult CreateError(string error)
    {
        return new ToolResult
        {
            Success = false,
            Error = error
        };
    }
}
