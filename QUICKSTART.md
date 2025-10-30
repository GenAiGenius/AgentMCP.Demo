# Quick Start Guide

Get started with AgentMCP.Demo in 3 simple steps!

## Prerequisites

- .NET 8 SDK installed ([Download here](https://dotnet.microsoft.com/download/dotnet/8.0))
- PowerShell (Windows) or Bash (Linux/Mac)

## Quick Start (Windows with PowerShell)

### Step 1: Start the Mock MCP Server

Open a **first terminal** and run:

```powershell
.\run-mock-server.ps1
```

You should see:
```
=============================================
   Mock MCP Server for AgentMCP.Demo
=============================================

Mock MCP Server started on http://localhost:5001/
Listening for weather requests at /mcp/weather...
```

Keep this terminal open.

### Step 2: Run the Weather Agent

Open a **second terminal** and run:

```powershell
.\run-agent.ps1
```

The agent will execute several weather queries and display results.

### Step 3: Run the Tests

In any terminal:

```bash
dotnet test
```

All 4 tests should pass! ✅

---

## Manual Commands (Alternative)

If you prefer manual commands:

### Terminal 1 - Start Mock Server:
```bash
cd AgentMCP.App
# Use the C# MockMcpServer class - create a temporary runner
dotnet build
# Then manually start on localhost:5001 or use run-mock-server.ps1
```

### Terminal 2 - Run Agent:
```bash
cd AgentMCP.App
dotnet run
```

### Run Tests:
```bash
dotnet test
```

---

## Expected Output

### Mock Server Output:
```
[14:30:15] GET /mcp/weather?location=seattle
  → Returned weather for: seattle
[14:30:16] GET /mcp/weather?location=new%20york
  → Returned weather for: new york
```

### Agent Output:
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
  location: seattle
  tool_used: get_weather
  timestamp: 10/30/2025 2:00:05 AM
```

---

## Troubleshooting

### "Connection refused" error
- Make sure the Mock MCP Server is running on port 5001
- Check if another application is using port 5001

### Tests failing
- Ensure all projects are built: `dotnet build`
- Check .NET SDK version: `dotnet --version` (should be 8.0+)

### Build errors
- Clean and rebuild: `dotnet clean && dotnet build`
- Restore packages: `dotnet restore`

---

## What's Happening?

1. **Mock MCP Server** listens on `http://localhost:5001/mcp/weather`
2. **WeatherAgent** receives a natural language query
3. Agent **reasons** about the input and extracts location
4. Agent invokes **WeatherTool** which calls the MCP Server
5. **McpClient** makes HTTP request to server
6. Server responds with weather data (JSON)
7. Agent **formats** and displays the result

This demonstrates the complete **Microsoft Agent Framework → MCP Server** integration!

---

## Next Steps

- Modify `WeatherAgent.cs` to add custom reasoning logic
- Create new tools by implementing `ITool` interface
- Add more agents by extending the `Agent` base class
- Update `appsettings.json` to point to a real MCP Server

Enjoy exploring Microsoft Agent Framework! 🚀
