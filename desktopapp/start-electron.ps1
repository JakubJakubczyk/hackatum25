# PowerShell script to start Electron desktop app
Write-Host "Starting Vite dev server..." -ForegroundColor Green

# Start Vite dev server in the background
$viteJob = Start-Job -ScriptBlock {
    Set-Location "c:\Users\ooknu\OneDrive\Dokumente\Arbeit & Praktika\Hackathons\hackatum2025\hackatum25\desktopapp"
    $env:BROWSER = "none"
    npx vite
}

Write-Host "Waiting for dev server to be ready..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

# Test if server is ready
$maxAttempts = 10
$attempt = 0
$serverReady = $false

while ($attempt -lt $maxAttempts -and -not $serverReady) {
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:5173" -UseBasicParsing -TimeoutSec 2 -ErrorAction SilentlyContinue
        $serverReady = $true
        Write-Host "Dev server is ready!" -ForegroundColor Green
    } catch {
        $attempt++
        Write-Host "Waiting for server... (attempt $attempt/$maxAttempts)" -ForegroundColor Yellow
        Start-Sleep -Seconds 2
    }
}

if (-not $serverReady) {
    Write-Host "Dev server failed to start!" -ForegroundColor Red
    Stop-Job $viteJob
    Remove-Job $viteJob
    exit 1
}

# Compile Electron TypeScript
Write-Host "Compiling Electron TypeScript..." -ForegroundColor Green
npx tsc -p electron/tsconfig.json

if ($LASTEXITCODE -ne 0) {
    Write-Host "TypeScript compilation failed!" -ForegroundColor Red
    Stop-Job $viteJob
    Remove-Job $viteJob
    exit 1
}

# Start Electron
Write-Host "Starting Electron app..." -ForegroundColor Green
$env:VITE_DEV_SERVER_URL = "http://localhost:5173"
npx electron .

# Cleanup when Electron closes
Write-Host "Cleaning up..." -ForegroundColor Yellow
Stop-Job $viteJob
Remove-Job $viteJob
Write-Host "Done!" -ForegroundColor Green
