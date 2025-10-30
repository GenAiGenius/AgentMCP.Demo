using System.Net;
using System.Text;
using System.Text.Json;
using AgentMCP.App.Models;

namespace AgentMCP.App;

/// <summary>
/// Standalone simple mock MCP server program.
/// Can be run separately from the main agent application.
/// </summary>
public static class SimpleMockServer
{
    private static readonly Random Random = new();

    public static async Task RunAsync(CancellationToken cancellationToken = default)
    {
        var listener = new HttpListener();
        listener.Prefixes.Add("http://localhost:5001/");
        
        try
        {
            listener.Start();
            Console.WriteLine("=============================================");
            Console.WriteLine("   Mock MCP Server for AgentMCP.Demo");
            Console.WriteLine("=============================================");
            Console.WriteLine();
            Console.WriteLine($"Mock MCP Server started on http://localhost:5001/");
            Console.WriteLine("Listening for weather requests at /mcp/weather...");
            Console.WriteLine("Press Ctrl+C to stop the server");
            Console.WriteLine();

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var context = await listener.GetContextAsync();
                    _ = Task.Run(() => HandleRequest(context), CancellationToken.None);
                }
                catch (HttpListenerException) when (cancellationToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
        finally
        {
            listener.Stop();
            Console.WriteLine("\nMock MCP Server stopped.");
        }
    }

    private static void HandleRequest(HttpListenerContext context)
    {
        var request = context.Request;
        var response = context.Response;

        try
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {request.HttpMethod} {request.Url?.PathAndQuery}");

            if (request.Url?.AbsolutePath == "/mcp/weather")
            {
                var location = request.QueryString["location"] ?? "Unknown";
                var weatherData = new WeatherResponse
                {
                    Location = location,
                    Temperature = Random.Next(30, 90) + Random.NextDouble(),
                    Condition = GetRandomCondition(),
                    Humidity = Random.Next(40, 95),
                    Timestamp = DateTime.UtcNow
                };

                var json = JsonSerializer.Serialize(weatherData);
                response.ContentType = "application/json";
                response.StatusCode = 200;

                var buffer = Encoding.UTF8.GetBytes(json);
                response.OutputStream.Write(buffer, 0, buffer.Length);

                Console.WriteLine($"  → Returned weather for: {location}");
            }
            else
            {
                response.StatusCode = 404;
                var errorMsg = Encoding.UTF8.GetBytes("Endpoint not found");
                response.OutputStream.Write(errorMsg, 0, errorMsg.Length);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  → Error: {ex.Message}");
            response.StatusCode = 500;
        }
        finally
        {
            response.Close();
        }
    }

    private static string GetRandomCondition()
    {
        var conditions = new[] { "Sunny", "Partly Cloudy", "Cloudy", "Rainy", "Snowy", "Windy" };
        return conditions[Random.Next(conditions.Length)];
    }
}
