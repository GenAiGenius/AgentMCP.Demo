# PowerShell script to run the Mock MCP Server
# This script should be run in a separate terminal before running the agent

Write-Host "=============================================" -ForegroundColor Cyan
Write-Host "   Mock MCP Server for AgentMCP.Demo" -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host ""

# Check if dotnet is available
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Host "ERROR: .NET SDK not found. Please install .NET 8 SDK." -ForegroundColor Red
    exit 1
}

# Navigate to the app directory
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location (Join-Path $scriptDir "AgentMCP.App")

Write-Host "Building the project..." -ForegroundColor Yellow
dotnet build --verbosity quiet

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed!" -ForegroundColor Red
    exit 1
}

Write-Host "Starting Mock MCP Server on http://localhost:5001..." -ForegroundColor Green
Write-Host ""
Write-Host "The server will respond to requests at /mcp/weather" -ForegroundColor Gray
Write-Host "Press Ctrl+C to stop the server" -ForegroundColor Gray
Write-Host ""

# Start the mock server by running it programmatically
Add-Type -TypeDefinition @"
using System;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

public class QuickMockServer
{
    public static void Run()
    {
        var listener = new HttpListener();
        listener.Prefixes.Add("http://localhost:5001/");
        listener.Start();
        Console.WriteLine("[{0:HH:mm:ss}] Mock MCP Server started", DateTime.Now);
        
        while (true)
        {
            try
            {
                var context = listener.GetContext();
                var request = context.Request;
                var response = context.Response;
                
                Console.WriteLine("[{0:HH:mm:ss}] {1} {2}", DateTime.Now, request.HttpMethod, request.Url.PathAndQuery);
                
                if (request.Url.AbsolutePath == "/mcp/weather")
                {
                    var location = request.QueryString["location"] ?? "Unknown";
                    var json = String.Format(
                        "{{\"location\":\"{0}\",\"temperature\":{1},\"condition\":\"{2}\",\"humidity\":{3},\"timestamp\":\"{4}\"}}",
                        location,
                        new Random().Next(30, 90),
                        "Sunny",
                        new Random().Next(40, 95),
                        DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
                    );
                    
                    response.ContentType = "application/json";
                    response.StatusCode = 200;
                    var buffer = Encoding.UTF8.GetBytes(json);
                    response.OutputStream.Write(buffer, 0, buffer.Length);
                    Console.WriteLine("  -> Returned weather for: {0}", location);
                }
                else
                {
                    response.StatusCode = 404;
                }
                
                response.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: {0}", ex.Message);
            }
        }
    }
}
"@ -ReferencedAssemblies System.Net, System.Net.HttpListener

try {
    [QuickMockServer]::Run()
}
catch {
    Write-Host "Server stopped" -ForegroundColor Yellow
}
