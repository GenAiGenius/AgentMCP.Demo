using AgentMCP.App.Services;
using Microsoft.Agent.Framework;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace AgentMCP.App.Tools;

/// <summary>
/// Tool for retrieving weather information via MCP Server.
/// Implements the ITool interface from Microsoft Agent Framework.
/// </summary>
public class WeatherTool : ITool
{
    private readonly IMcpClient _mcpClient;
    private readonly ILogger<WeatherTool> _logger;

    public string Name => "get_weather";
    public string Description => "Retrieves current weather information for a specified location via MCP Server";

    public WeatherTool(IMcpClient mcpClient, ILogger<WeatherTool> logger)
    {
        _mcpClient = mcpClient ?? throw new ArgumentNullException(nameof(mcpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ToolResult> ExecuteAsync(
        Dictionary<string, object> parameters,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Extract location parameter
            if (!parameters.TryGetValue("location", out var locationObj))
            {
                return ToolResult.CreateError("Missing required parameter: location");
            }

            var location = locationObj.ToString();
            if (string.IsNullOrWhiteSpace(location))
            {
                return ToolResult.CreateError("Location parameter cannot be empty");
            }

            _logger.LogInformation("Executing weather tool for location: {Location}", location);

            // Call MCP Server via the client
            var weatherData = await _mcpClient.GetWeatherAsync(location, cancellationToken);

            if (weatherData == null)
            {
                return ToolResult.CreateError($"No weather data found for location: {location}");
            }

            // Return the weather data as tool result
            return ToolResult.CreateSuccess(weatherData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing weather tool");
            return ToolResult.CreateError($"Tool execution failed: {ex.Message}");
        }
    }
}
