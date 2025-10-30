using System.Net;
using System.Text;
using System.Text.Json;
using AgentMCP.App.Models;

namespace AgentMCP.App;

/// <summary>
/// Simple mock MCP Server for testing purposes.
/// Listens on http://localhost:5001 and responds to weather queries.
/// Run this in a separate process before running the agent.
/// </summary>
public class MockMcpServer
{
    private readonly HttpListener _listener;
    private readonly Random _random = new();
    private bool _isRunning;

    public MockMcpServer(string prefix = "http://localhost:5001/")
    {
        _listener = new HttpListener();
        _listener.Prefixes.Add(prefix);
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        _listener.Start();
        _isRunning = true;
        Console.WriteLine($"Mock MCP Server started on {string.Join(", ", _listener.Prefixes)}");
        Console.WriteLine("Listening for weather requests at /mcp/weather...\n");

        while (_isRunning && !cancellationToken.IsCancellationRequested)
        {
            try
            {
                var context = await _listener.GetContextAsync();
                _ = Task.Run(() => HandleRequestAsync(context), cancellationToken);
            }
            catch (HttpListenerException) when (!_isRunning)
            {
                // Expected when stopping the server
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    public void Stop()
    {
        _isRunning = false;
        _listener.Stop();
        _listener.Close();
        Console.WriteLine("\nMock MCP Server stopped.");
    }

    private async Task HandleRequestAsync(HttpListenerContext context)
    {
        var request = context.Request;
        var response = context.Response;

        try
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {request.HttpMethod} {request.Url?.PathAndQuery}");

            if (request.Url?.AbsolutePath == "/mcp/weather")
            {
                var location = request.QueryString["location"] ?? "Unknown";
                var weatherData = GenerateMockWeatherData(location);
                var json = JsonSerializer.Serialize(weatherData);

                response.ContentType = "application/json";
                response.StatusCode = 200;

                var buffer = Encoding.UTF8.GetBytes(json);
                await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);

                Console.WriteLine($"  → Returned weather for: {location}");
            }
            else
            {
                response.StatusCode = 404;
                var errorMsg = Encoding.UTF8.GetBytes("Endpoint not found");
                await response.OutputStream.WriteAsync(errorMsg, 0, errorMsg.Length);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  → Error handling request: {ex.Message}");
            response.StatusCode = 500;
        }
        finally
        {
            response.Close();
        }
    }

    private WeatherResponse GenerateMockWeatherData(string location)
    {
        var conditions = new[] { "Sunny", "Partly Cloudy", "Cloudy", "Rainy", "Snowy", "Windy" };

        return new WeatherResponse
        {
            Location = location,
            Temperature = _random.Next(30, 90) + _random.NextDouble(),
            Condition = conditions[_random.Next(conditions.Length)],
            Humidity = _random.Next(40, 95),
            Timestamp = DateTime.UtcNow
        };
    }


}
