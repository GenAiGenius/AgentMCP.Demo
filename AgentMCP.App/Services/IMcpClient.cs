using AgentMCP.App.Models;

namespace AgentMCP.App.Services;

/// <summary>
/// Interface for MCP Server client operations.
/// </summary>
public interface IMcpClient
{
    /// <summary>
    /// Get weather information for a specific location from MCP Server.
    /// </summary>
    Task<WeatherResponse?> GetWeatherAsync(string location, CancellationToken cancellationToken = default);
}
