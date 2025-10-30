# PowerShell script to run the Agent application
# Make sure the Mock MCP Server is running first (run-mock-server.ps1)

Write-Host "=============================================" -ForegroundColor Cyan
Write-Host "   AgentMCP.Demo - Running Weather Agent" -ForegroundColor Cyan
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

Write-Host ""
Write-Host "NOTE: Make sure the Mock MCP Server is running on http://localhost:5001" -ForegroundColor Yellow
Write-Host "      Run 'run-mock-server.ps1' in another terminal if not started." -ForegroundColor Yellow
Write-Host ""
Write-Host "Starting Weather Agent..." -ForegroundColor Green
Write-Host ""

# Run the agent
dotnet run --no-build

Write-Host ""
Write-Host "Agent execution completed." -ForegroundColor Green
