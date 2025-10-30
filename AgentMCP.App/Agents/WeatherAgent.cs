using AgentMCP.App.Models;
using Microsoft.Agent.Framework;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace AgentMCP.App.Agents;

/// <summary>
/// Weather agent that uses MCP Server tools to retrieve weather information.
/// Demonstrates agent reasoning flow: input → tool selection → tool execution → result formatting.
/// </summary>
public class WeatherAgent : Agent
{
    private readonly IEnumerable<ITool> _tools;

    public WeatherAgent(
        ILogger<WeatherAgent> logger,
        IServiceProvider serviceProvider,
        IEnumerable<ITool> tools)
        : base(logger, serviceProvider)
    {
        _tools = tools ?? throw new ArgumentNullException(nameof(tools));
    }

    public override async Task<AgentResult> ExecuteAsync(string input, CancellationToken cancellationToken = default)
    {
        try
        {
            Logger.LogInformation("WeatherAgent started execution with input: {Input}", input);

            // Step 1: Agent reasoning - determine what to do
            var reasoning = await ReasonAsync(input, cancellationToken);
            Logger.LogInformation("Agent reasoning complete: {Reasoning}", reasoning);

            // Step 2: Select the appropriate tool (in this case, weather tool)
            var weatherTool = _tools.FirstOrDefault(t => t.Name == "get_weather");
            if (weatherTool == null)
            {
                Logger.LogError("Weather tool not found");
                return AgentResult.CreateError("Required tool 'get_weather' is not available");
            }

            // Step 3: Prepare tool parameters from input
            // Simple parsing: extract location from input
            var location = ExtractLocation(input);
            if (string.IsNullOrWhiteSpace(location))
            {
                return AgentResult.CreateError("Could not determine location from input");
            }

            var parameters = new Dictionary<string, object>
            {
                ["location"] = location
            };

            Logger.LogInformation("Invoking weather tool with location: {Location}", location);

            // Step 4: Execute the tool (calls MCP Server)
            var toolResult = await weatherTool.ExecuteAsync(parameters, cancellationToken);

            // Step 5: Process and format the result
            if (!toolResult.Success)
            {
                Logger.LogWarning("Tool execution failed: {Error}", toolResult.Error);
                return AgentResult.CreateError(toolResult.Error ?? "Tool execution failed");
            }

            // Format the weather data for output
            var weatherData = toolResult.Data as WeatherResponse;
            if (weatherData == null)
            {
                return AgentResult.CreateError("Invalid weather data received from tool");
            }

            var output = FormatWeatherOutput(weatherData);
            
            Logger.LogInformation("WeatherAgent execution completed successfully");

            return AgentResult.CreateSuccess(output, new Dictionary<string, object>
            {
                ["location"] = location,
                ["tool_used"] = weatherTool.Name,
                ["timestamp"] = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error during agent execution");
            return AgentResult.CreateError($"Agent execution failed: {ex.Message}");
        }
    }

    protected override Task<string> ReasonAsync(string input, CancellationToken cancellationToken)
    {
        // Simple reasoning: if input contains weather-related keywords, use weather tool
        var reasoning = input.ToLowerInvariant().Contains("weather") 
            ? "User is asking about weather information. Will use weather tool to retrieve data."
            : "Interpreting input as location-based weather query.";
        
        return Task.FromResult(reasoning);
    }

    private string ExtractLocation(string input)
    {
        // Simple location extraction logic
        // In production, you'd use NLP or more sophisticated parsing
        var lowerInput = input.ToLowerInvariant();
        
        // Remove common weather-related words
        var cleanInput = lowerInput
            .Replace("what's the weather in", "")
            .Replace("what is the weather in", "")
            .Replace("weather in", "")
            .Replace("weather for", "")
            .Replace("?", "")
            .Trim();

        return string.IsNullOrWhiteSpace(cleanInput) ? "Seattle" : cleanInput;
    }

    private string FormatWeatherOutput(WeatherResponse weather)
    {
        return $"Weather in {weather.Location}:\n" +
               $"  Temperature: {weather.Temperature}°F\n" +
               $"  Condition: {weather.Condition}\n" +
               $"  Humidity: {weather.Humidity}%\n" +
               $"  Last Updated: {weather.Timestamp:yyyy-MM-dd HH:mm:ss UTC}";
    }
}
