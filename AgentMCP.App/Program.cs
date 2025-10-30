using AgentMCP.App.Agents;
using AgentMCP.App.Models;
using AgentMCP.App.Services;
using AgentMCP.App.Tools;
using Microsoft.Agent.Framework;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AgentMCP.App;

class Program
{
    static async Task<int> Main(string[] args)
    {
        // Check if user wants to run the mock server
        if (args.Length > 0 && (args[0] == "--server" || args[0] == "server"))
        {
            Console.WriteLine("Starting Mock MCP Server...\n");
            var cts = new CancellationTokenSource();
            Console.CancelKeyPress += (s, e) =>
            {
                e.Cancel = true;
                cts.Cancel();
            };
            await SimpleMockServer.RunAsync(cts.Token);
            return 0;
        }

        // Build the host with dependency injection and configuration
        var host = CreateHostBuilder(args).Build();

        try
        {
            // Get the logger for application-level logging
            var logger = host.Services.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("AgentMCP.App starting...");

            // Resolve the WeatherAgent from DI container
            var weatherAgent = host.Services.GetRequiredService<WeatherAgent>();

            // Example queries to demonstrate agent execution
            var queries = new[]
            {
                "What's the weather in Seattle?",
                "Weather for New York",
                "Boston"
            };

            foreach (var query in queries)
            {
                Console.WriteLine($"\n{'=',-60}");
                Console.WriteLine($"Query: {query}");
                Console.WriteLine($"{'=',-60}");

                // Execute the agent with the query
                var result = await weatherAgent.ExecuteAsync(query, CancellationToken.None);

                if (result.Success)
                {
                    Console.WriteLine("\n✓ Agent execution successful!");
                    Console.WriteLine($"\nResult:\n{result.Output}");

                    if (result.Metadata != null && result.Metadata.Any())
                    {
                        Console.WriteLine("\nMetadata:");
                        foreach (var (key, value) in result.Metadata)
                        {
                            Console.WriteLine($"  {key}: {value}");
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"\n✗ Agent execution failed: {result.Error}");
                }
            }

            logger.LogInformation("AgentMCP.App completed successfully");
            return 0;
        }
        catch (Exception ex)
        {
            var logger = host.Services.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "Application terminated unexpectedly");
            Console.WriteLine($"\nFatal error: {ex.Message}");
            return 1;
        }
    }

    /// <summary>
    /// Configure the host with DI, configuration, and agent framework.
    /// Follows Microsoft.Extensions.Hosting patterns for .NET 8.
    /// </summary>
    static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((context, config) =>
            {
                // Add appsettings.json configuration
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            })
            .ConfigureServices((context, services) =>
            {
                // Register configuration options
                services.Configure<McpServerOptions>(
                    context.Configuration.GetSection(McpServerOptions.SectionName));

                // Register HttpClient for MCP Server communication using HttpClientFactory
                services.AddHttpClient<IMcpClient, McpClient>((serviceProvider, client) =>
                {
                    var options = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<McpServerOptions>>().Value;
                    client.BaseAddress = new Uri(options.BaseUrl);
                    client.Timeout = TimeSpan.FromSeconds(30);
                });

                // Configure Agent Framework using AgentBuilder
                var agentBuilder = new AgentBuilder(services);
                
                // Register tools that agents can use
                agentBuilder.AddTool<WeatherTool>();
                
                // Register agents
                agentBuilder.AddAgent<WeatherAgent>();

                // Build the agent framework services
                agentBuilder.Build();
            })
            .ConfigureLogging((context, logging) =>
            {
                // Configure logging to console with appropriate log levels
                logging.ClearProviders();
                logging.AddConsole();
                logging.SetMinimumLevel(LogLevel.Information);
            });
}
