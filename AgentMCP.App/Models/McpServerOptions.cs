namespace AgentMCP.App.Models;

/// <summary>
/// Configuration options for MCP Server connection.
/// </summary>
public class McpServerOptions
{
    public const string SectionName = "McpServer";

    public string BaseUrl { get; set; } = "http://localhost:5001";
    public string WeatherEndpoint { get; set; } = "/mcp/weather";
}
