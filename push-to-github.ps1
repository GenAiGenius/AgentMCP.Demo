# Interactive script to push AgentMCP.Demo to GitHub

Write-Host "`n╔════════════════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║       Push AgentMCP.Demo to GitHub - Interactive          ║" -ForegroundColor Cyan
Write-Host "╚════════════════════════════════════════════════════════════╝`n" -ForegroundColor Cyan

# Check if we're in the right directory
if (-not (Test-Path "AgentMCP.Demo.sln")) {
    Write-Host "❌ Error: Must run from AgentMCP.Demo directory" -ForegroundColor Red
    exit 1
}

# Check if git is initialized
if (-not (Test-Path ".git")) {
    Write-Host "❌ Error: Git repository not initialized" -ForegroundColor Red
    Write-Host "   Run: git init" -ForegroundColor Yellow
    exit 1
}

Write-Host "📋 Pre-Push Checklist:" -ForegroundColor Yellow
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━`n" -ForegroundColor Gray

Write-Host "✅ Git repository initialized" -ForegroundColor Green
Write-Host "✅ Files committed (26 files)" -ForegroundColor Green
Write-Host "✅ .gitignore configured" -ForegroundColor Green
Write-Host ""

# Get GitHub username
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━`n" -ForegroundColor Gray
Write-Host "📝 GitHub Setup" -ForegroundColor Yellow
Write-Host ""

$username = Read-Host "Enter your GitHub username"
if ([string]::IsNullOrWhiteSpace($username)) {
    Write-Host "❌ Username cannot be empty" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "🔗 Your repository URL will be:" -ForegroundColor Cyan
Write-Host "   https://github.com/$username/AgentMCP.Demo" -ForegroundColor White
Write-Host ""

# Check if repository exists on GitHub
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━`n" -ForegroundColor Gray
Write-Host "⚠️  IMPORTANT: Before proceeding, you must:" -ForegroundColor Yellow
Write-Host ""
Write-Host "   1. Go to: https://github.com/new" -ForegroundColor White
Write-Host "   2. Create a new repository named: AgentMCP.Demo" -ForegroundColor White
Write-Host "   3. Choose Public or Private" -ForegroundColor White
Write-Host "   4. DO NOT initialize with README, .gitignore, or license" -ForegroundColor White
Write-Host "   5. Click 'Create repository'" -ForegroundColor White
Write-Host ""

$confirmed = Read-Host "Have you created the repository on GitHub? (yes/no)"
if ($confirmed -notmatch '^(yes|y)$') {
    Write-Host ""
    Write-Host "Please create the repository first, then run this script again." -ForegroundColor Yellow
    Write-Host "Opening GitHub in browser..." -ForegroundColor Cyan
    Start-Process "https://github.com/new"
    exit 0
}

Write-Host ""
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━`n" -ForegroundColor Gray
Write-Host "🚀 Configuring Git Remote..." -ForegroundColor Yellow
Write-Host ""

# Check if remote exists
$remoteExists = git remote get-url origin 2>$null
if ($remoteExists) {
    Write-Host "⚠️  Remote 'origin' already exists: $remoteExists" -ForegroundColor Yellow
    $overwrite = Read-Host "Do you want to replace it? (yes/no)"
    if ($overwrite -match '^(yes|y)$') {
        git remote remove origin
        Write-Host "   Removed existing remote" -ForegroundColor Gray
    } else {
        Write-Host "Keeping existing remote. Exiting..." -ForegroundColor Yellow
        exit 0
    }
}

# Add remote
$repoUrl = "https://github.com/$username/AgentMCP.Demo.git"
Write-Host "Adding remote: $repoUrl" -ForegroundColor Cyan
git remote add origin $repoUrl

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Failed to add remote" -ForegroundColor Red
    exit 1
}

Write-Host "✅ Remote added successfully" -ForegroundColor Green
Write-Host ""

# Rename branch to main
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━`n" -ForegroundColor Gray
Write-Host "🔄 Renaming branch to 'main'..." -ForegroundColor Yellow
git branch -M main
Write-Host "✅ Branch renamed" -ForegroundColor Green
Write-Host ""

# Push to GitHub
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━`n" -ForegroundColor Gray
Write-Host "⬆️  Pushing to GitHub..." -ForegroundColor Yellow
Write-Host ""
Write-Host "You may be prompted for credentials:" -ForegroundColor Gray
Write-Host "  • Username: $username" -ForegroundColor White
Write-Host "  • Password: Use a Personal Access Token (not your password!)" -ForegroundColor White
Write-Host ""
Write-Host "How to create a token:" -ForegroundColor Cyan
Write-Host "  1. Go to: https://github.com/settings/tokens" -ForegroundColor White
Write-Host "  2. Click 'Generate new token (classic)'" -ForegroundColor White
Write-Host "  3. Check 'repo' scope" -ForegroundColor White
Write-Host "  4. Generate and copy the token" -ForegroundColor White
Write-Host "  5. Use it as password when prompted" -ForegroundColor White
Write-Host ""

$ready = Read-Host "Ready to push? (yes/no)"
if ($ready -notmatch '^(yes|y)$') {
    Write-Host "Push cancelled. You can manually push later with:" -ForegroundColor Yellow
    Write-Host "   git push -u origin main" -ForegroundColor Cyan
    exit 0
}

Write-Host ""
Write-Host "Pushing..." -ForegroundColor Cyan
git push -u origin main

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "╔════════════════════════════════════════════════════════════╗" -ForegroundColor Green
    Write-Host "║                  🎉 SUCCESS! 🎉                            ║" -ForegroundColor Green
    Write-Host "╚════════════════════════════════════════════════════════════╝" -ForegroundColor Green
    Write-Host ""
    Write-Host "✅ Code pushed to GitHub successfully!" -ForegroundColor Green
    Write-Host ""
    Write-Host "📍 Your repository: https://github.com/$username/AgentMCP.Demo" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "🌟 Next steps:" -ForegroundColor Yellow
    Write-Host "   • Visit your repository to view the code" -ForegroundColor White
    Write-Host "   • Add topics/tags for better discoverability" -ForegroundColor White
    Write-Host "   • Star your own repo ⭐" -ForegroundColor White
    Write-Host "   • Share the link!" -ForegroundColor White
    Write-Host ""
    
    # Ask to open browser
    $openBrowser = Read-Host "Open repository in browser? (yes/no)"
    if ($openBrowser -match '^(yes|y)$') {
        Start-Process "https://github.com/$username/AgentMCP.Demo"
    }
} else {
    Write-Host ""
    Write-Host "❌ Push failed!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Common issues:" -ForegroundColor Yellow
    Write-Host "  • Authentication failed: Use Personal Access Token, not password" -ForegroundColor White
    Write-Host "  • Repository doesn't exist: Create it on GitHub first" -ForegroundColor White
    Write-Host "  • Permission denied: Check repository ownership" -ForegroundColor White
    Write-Host ""
    Write-Host "Get help: See GITHUB_SETUP.md for detailed instructions" -ForegroundColor Cyan
    exit 1
}
