using AgentMCP.App.Agents;
using AgentMCP.App.Models;
using AgentMCP.App.Services;
using AgentMCP.App.Tools;
using Microsoft.Agent.Framework;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;
using System.Net;
using System.Text.Json;

namespace AgentMCP.Tests;

/// <summary>
/// Integration tests for WeatherAgent to verify MCP Server tool invocation.
/// Uses Moq to mock HTTP responses from MCP Server.
/// </summary>
public class WeatherAgentTests
{
    [Fact]
    public async Task WeatherAgent_Should_Invoke_MCPServer_Successfully()
    {
        // Arrange: Set up the test environment with mocked MCP Server
        var expectedWeather = new WeatherResponse
        {
            Location = "Seattle",
            Temperature = 65.5,
            Condition = "Partly Cloudy",
            Humidity = 72,
            Timestamp = DateTime.UtcNow
        };

        var mcpClient = CreateMockMcpClient(expectedWeather);
        var weatherTool = CreateWeatherTool(mcpClient);
        var weatherAgent = CreateWeatherAgent(weatherTool);

        // Act: Execute the agent with a weather query
        var result = await weatherAgent.ExecuteAsync(
            "What's the weather in Seattle?",
            CancellationToken.None);

        // Assert: Verify the agent successfully called MCP Server and returned results
        Assert.NotNull(result);
        Assert.True(result.Success, $"Agent execution failed: {result.Error}");
        Assert.NotNull(result.Output);
        Assert.Contains("Seattle", result.Output);
        Assert.Contains("65.5", result.Output);
        Assert.Contains("Partly Cloudy", result.Output);
        
        // Verify metadata
        Assert.NotNull(result.Metadata);
        Assert.Equal("seattle", result.Metadata["location"].ToString()?.ToLowerInvariant());
        Assert.Equal("get_weather", result.Metadata["tool_used"]);
    }

    [Fact]
    public async Task WeatherAgent_Should_Handle_MCP_Server_Error()
    {
        // Arrange: Mock MCP client that throws an exception
        var mockMcpClient = new Mock<IMcpClient>();
        mockMcpClient
            .Setup(x => x.GetWeatherAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("MCP Server is unavailable"));

        var weatherTool = CreateWeatherTool(mockMcpClient.Object);
        var weatherAgent = CreateWeatherAgent(weatherTool);

        // Act
        var result = await weatherAgent.ExecuteAsync(
            "Weather in Boston",
            CancellationToken.None);

        // Assert: Verify error handling
        Assert.NotNull(result);
        Assert.False(result.Success);
        Assert.NotNull(result.Error);
        Assert.Contains("failed", result.Error.ToLowerInvariant());
    }

    [Fact]
    public async Task WeatherAgent_Should_Extract_Location_From_Query()
    {
        // Arrange
        var capturedLocation = string.Empty;
        var mockMcpClient = new Mock<IMcpClient>();
        mockMcpClient
            .Setup(x => x.GetWeatherAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Callback<string, CancellationToken>((loc, ct) => capturedLocation = loc)
            .ReturnsAsync(new WeatherResponse
            {
                Location = "New York",
                Temperature = 72.0,
                Condition = "Sunny",
                Humidity = 60,
                Timestamp = DateTime.UtcNow
            });

        var weatherTool = CreateWeatherTool(mockMcpClient.Object);
        var weatherAgent = CreateWeatherAgent(weatherTool);

        // Act
        await weatherAgent.ExecuteAsync("What's the weather in New York?", CancellationToken.None);

        // Assert: Verify the agent correctly extracted "New York" from the query
        Assert.Equal("new york", capturedLocation.ToLowerInvariant());
    }

    [Fact]
    public async Task WeatherTool_Should_Call_MCP_Endpoint_With_Correct_Parameters()
    {
        // Arrange: Create a mock HTTP handler to verify the request
        var expectedLocation = "Portland";
        var weatherResponse = new WeatherResponse
        {
            Location = expectedLocation,
            Temperature = 68.0,
            Condition = "Rainy",
            Humidity = 85,
            Timestamp = DateTime.UtcNow
        };

        var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Get &&
                    req.RequestUri!.AbsoluteUri.Contains("/mcp/weather") &&
                    req.RequestUri.Query.Contains($"location={expectedLocation}")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(JsonSerializer.Serialize(weatherResponse))
            });

        var httpClient = new HttpClient(mockHttpMessageHandler.Object)
        {
            BaseAddress = new Uri("http://localhost:5001")
        };

        var options = Options.Create(new McpServerOptions
        {
            BaseUrl = "http://localhost:5001",
            WeatherEndpoint = "/mcp/weather"
        });

        var mcpClient = new McpClient(
            httpClient,
            Mock.Of<ILogger<McpClient>>(),
            options);

        var weatherTool = new WeatherTool(mcpClient, Mock.Of<ILogger<WeatherTool>>());

        // Act: Execute the tool
        var parameters = new Dictionary<string, object> { ["location"] = expectedLocation };
        var result = await weatherTool.ExecuteAsync(parameters, CancellationToken.None);

        // Assert: Verify the tool successfully called the MCP endpoint
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        var data = result.Data as WeatherResponse;
        Assert.NotNull(data);
        Assert.Equal(expectedLocation, data.Location);

        // Verify the HTTP call was made
        mockHttpMessageHandler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.IsAny<HttpRequestMessage>(),
            ItExpr.IsAny<CancellationToken>());
    }

    #region Helper Methods

    private IMcpClient CreateMockMcpClient(WeatherResponse weatherResponse)
    {
        var mockMcpClient = new Mock<IMcpClient>();
        mockMcpClient
            .Setup(x => x.GetWeatherAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(weatherResponse);

        return mockMcpClient.Object;
    }

    private WeatherTool CreateWeatherTool(IMcpClient mcpClient)
    {
        var logger = Mock.Of<ILogger<WeatherTool>>();
        return new WeatherTool(mcpClient, logger);
    }

    private WeatherAgent CreateWeatherAgent(WeatherTool weatherTool)
    {
        var logger = Mock.Of<ILogger<WeatherAgent>>();
        var serviceProvider = Mock.Of<IServiceProvider>();
        var tools = new List<ITool> { weatherTool };

        return new WeatherAgent(logger, serviceProvider, tools);
    }

    #endregion
}