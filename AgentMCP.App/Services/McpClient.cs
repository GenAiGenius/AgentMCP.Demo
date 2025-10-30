using AgentMCP.App.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace AgentMCP.App.Services;

/// <summary>
/// HTTP client for communicating with MCP Server.
/// Uses HttpClientFactory for proper connection management.
/// </summary>
public class McpClient : IMcpClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<McpClient> _logger;
    private readonly McpServerOptions _options;

    public McpClient(
        HttpClient httpClient,
        ILogger<McpClient> logger,
        IOptions<McpServerOptions> options)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
    }

    public async Task<WeatherResponse?> GetWeatherAsync(string location, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Calling MCP Server for weather data: {Location}", location);

            // Build the request URL with query parameter
            var url = $"{_options.BaseUrl}{_options.WeatherEndpoint}?location={Uri.EscapeDataString(location)}";

            // Call the MCP Server endpoint
            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            // Deserialize the JSON response
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var weatherData = JsonSerializer.Deserialize<WeatherResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            _logger.LogInformation("Successfully retrieved weather data for {Location}", location);
            return weatherData;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error calling MCP Server for location: {Location}", location);
            throw;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to deserialize MCP Server response for location: {Location}", location);
            throw;
        }
    }
}
