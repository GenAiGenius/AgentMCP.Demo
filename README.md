# AgentMCP.Demo

A demonstration of **Microsoft Agent Framework (MAF)** integration with **MCP (Model Context Protocol) Server** using .NET 8.

## 📋 Overview

This solution showcases how to build intelligent agents using the Microsoft Agent Framework that can invoke external tools via MCP Server endpoints. It demonstrates the complete flow from agent reasoning to tool execution and result processing.

## 🏗️ Project Structure

```
AgentMCP.Demo/
├── AgentMCP.App/                    # Main console application
│   ├── Framework/                   # MAF core abstractions
│   │   ├── Agent.cs                 # Base agent class
│   │   ├── AgentBuilder.cs          # Fluent API for agent configuration
│   │   ├── AgentResult.cs           # Agent execution results
│   │   ├── ITool.cs                 # Tool interface
│   │   └── ToolResult.cs            # Tool execution results
│   ├── Agents/
│   │   └── WeatherAgent.cs          # Weather-specialized agent
│   ├── Tools/
│   │   └── WeatherTool.cs           # MCP weather tool implementation
│   ├── Services/
│   │   ├── IMcpClient.cs            # MCP client interface
│   │   └── McpClient.cs             # HTTP client for MCP Server
│   ├── Models/
│   │   ├── McpServerOptions.cs      # Configuration model
│   │   └── WeatherResponse.cs       # Weather data model
│   ├── Program.cs                   # Application entry point
│   ├── MockMcpServer.cs             # Mock MCP Server for testing
│   └── appsettings.json             # Configuration file
│
└── AgentMCP.Tests/                  # xUnit test project
    └── UnitTest1.cs                 # Integration tests

```

## 🔑 Key Features

### Microsoft Agent Framework Integration
- **Agent Base Class**: Extensible agent foundation with reasoning capabilities
- **AgentBuilder API**: Fluent configuration for agents and tools
- **Tool System**: Pluggable tools that agents can invoke
- **Dependency Injection**: Full DI support using `Microsoft.Extensions.DependencyInjection`

### MCP Server Integration
- **HttpClientFactory Pattern**: Proper HTTP connection management
- **Async/Await**: Fully asynchronous tool execution
- **Configuration-based URLs**: Configurable MCP endpoints via `appsettings.json`
- **Error Handling**: Comprehensive error handling and logging

### Agent Execution Flow
1. **Input**: User provides a natural language query
2. **Reasoning**: Agent analyzes the input to determine action
3. **Tool Selection**: Agent selects appropriate tool (e.g., weather tool)
4. **MCP Invocation**: Tool calls MCP Server endpoint
5. **Result Processing**: Agent formats and returns the result

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022 / VS Code / Rider (optional)

### Installation

1. **Clone or navigate to the solution**:
   ```bash
   cd AgentMCP.Demo
   ```

2. **Restore dependencies**:
   ```bash
   dotnet restore
   ```

3. **Build the solution**:
   ```bash
   dotnet build
   ```

## 🎮 Running the Demo

### Option 1: Run with Mock MCP Server

**Step 1: Start the Mock MCP Server** (in terminal 1):
```bash
cd AgentMCP.App
dotnet run --server
```

Or use the PowerShell script:
```powershell
.\run-mock-server.ps1
```

The mock server will start on `http://localhost:5001` and log incoming requests.

**Step 2: Run the Agent Application** (in terminal 2):
```bash
cd AgentMCP.App
dotnet run
```

The agent will execute sample weather queries and display results.

### Option 2: Point to a Real MCP Server

Update `appsettings.json`:
```json
{
  "McpServer": {
    "BaseUrl": "https://your-mcp-server.com",
    "WeatherEndpoint": "/api/weather"
  }
}
```

Then run:
```bash
dotnet run --project AgentMCP.App
```

## 🧪 Running Tests

Execute the xUnit tests to verify MCP integration:

```bash
dotnet test
```

Or run specific test:
```bash
dotnet test --filter "WeatherAgent_Should_Invoke_MCPServer_Successfully"
```

### Test Coverage

The test suite includes:
- ✅ **Successful MCP Server invocation**: Verifies end-to-end agent → tool → MCP flow
- ✅ **Error handling**: Tests agent behavior when MCP Server is unavailable
- ✅ **Location extraction**: Validates natural language parsing
- ✅ **HTTP request verification**: Ensures correct MCP endpoint calls with proper parameters

## 📝 Configuration

### appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  },
  "McpServer": {
    "BaseUrl": "http://localhost:5001",
    "WeatherEndpoint": "/mcp/weather"
  }
}
```

- **BaseUrl**: MCP Server base address
- **WeatherEndpoint**: Relative path to weather API endpoint

## 🔧 Architecture

### Agent Framework Components

#### 1. **Agent** (Base Class)
```csharp
public abstract class Agent
{
    public abstract Task<AgentResult> ExecuteAsync(string input, CancellationToken cancellationToken);
    protected virtual Task<string> ReasonAsync(string input, CancellationToken cancellationToken);
}
```

#### 2. **ITool** (Tool Interface)
```csharp
public interface ITool
{
    string Name { get; }
    string Description { get; }
    Task<ToolResult> ExecuteAsync(Dictionary<string, object> parameters, CancellationToken cancellationToken);
}
```

#### 3. **AgentBuilder** (Configuration)
```csharp
var agentBuilder = new AgentBuilder(services);
agentBuilder.AddTool<WeatherTool>();
agentBuilder.AddAgent<WeatherAgent>();
```

### Dependency Injection Setup

```csharp
services.Configure<McpServerOptions>(configuration.GetSection("McpServer"));

services.AddHttpClient<IMcpClient, McpClient>((sp, client) =>
{
    var options = sp.GetRequiredService<IOptions<McpServerOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl);
});

var agentBuilder = new AgentBuilder(services);
agentBuilder.AddTool<WeatherTool>();
agentBuilder.AddAgent<WeatherAgent>();
```

## 📊 Example Output

```
============================================================
Query: What's the weather in Seattle?
============================================================

✓ Agent execution successful!

Result:
Weather in Seattle:
  Temperature: 65.5°F
  Condition: Partly Cloudy
  Humidity: 72%
  Last Updated: 2025-10-30 02:00:00 UTC

Metadata:
  location: Seattle
  tool_used: get_weather
  timestamp: 10/30/2025 2:00:05 AM
```

## 🛠️ Extending the Demo

### Add a New Tool

1. **Create tool class**:
```csharp
public class MyCustomTool : ITool
{
    public string Name => "my_tool";
    public string Description => "Description of what the tool does";
    
    public async Task<ToolResult> ExecuteAsync(Dictionary<string, object> parameters, CancellationToken cancellationToken)
    {
        // Implementation
    }
}
```

2. **Register in Program.cs**:
```csharp
agentBuilder.AddTool<MyCustomTool>();
```

### Create a New Agent

1. **Inherit from Agent**:
```csharp
public class MyAgent : Agent
{
    public MyAgent(ILogger<MyAgent> logger, IServiceProvider serviceProvider, IEnumerable<ITool> tools)
        : base(logger, serviceProvider) { }
    
    public override async Task<AgentResult> ExecuteAsync(string input, CancellationToken cancellationToken)
    {
        // Agent logic
    }
}
```

2. **Register the agent**:
```csharp
agentBuilder.AddAgent<MyAgent>();
```

## 📚 Technologies Used

- **.NET 8**: Latest .NET framework
- **Microsoft.Extensions.Hosting**: Generic host for DI and configuration
- **Microsoft.Extensions.Http**: HttpClientFactory for resilient HTTP calls
- **xUnit**: Unit testing framework
- **Moq**: Mocking library for tests
- **System.Text.Json**: JSON serialization

## 🤝 Contributing

This is a demonstration project. Feel free to fork and extend for your own use cases.

## 📄 License

This project is provided as-is for educational and demonstration purposes.

## 🔗 Related Resources

- [Microsoft Agent Framework Documentation](https://learn.microsoft.com/en-us/azure/bot-service/)
- [Model Context Protocol Specification](https://modelcontextprotocol.io/)
- [.NET 8 Documentation](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-8)

---

**Built with ❤️ using .NET 8 and Microsoft Agent Framework**
