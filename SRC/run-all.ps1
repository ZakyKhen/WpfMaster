# הרצת Backend + Frontend + seed
# אם seed נכשל: הרץ Backend\Migrations\001_classes.sql ב-Supabase SQL Editor

$ErrorActionPreference = "Stop"
$scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path

Write-Host "=== WpfMaster - הרצה מלאה ===" -ForegroundColor Cyan

# 1. בדיקת Backend
Write-Host "`n[1] בודק Backend..." -ForegroundColor Yellow
try {
    Invoke-WebRequest -Uri "http://localhost:5261/api/health" -UseBasicParsing -TimeoutSec 2 | Out-Null
    Write-Host "    Backend כבר פועל" -ForegroundColor Green
} catch {
    Write-Host "    מפעיל Backend..." -ForegroundColor Yellow
    Start-Process -FilePath "cmd.exe" -ArgumentList "/c", "`"$scriptRoot\run-server.bat`"" -WorkingDirectory $scriptRoot
    Start-Sleep -Seconds 8
}

# 2. seed-admin
Write-Host "`n[2] seed-admin..." -ForegroundColor Yellow
Invoke-WebRequest -Uri "http://localhost:5261/api/auth/seed-admin" -UseBasicParsing | Out-Null
Write-Host "    OK" -ForegroundColor Green

# 3. seed-classes
Write-Host "`n[3] seed-classes..." -ForegroundColor Yellow
$loginBody = (@{username="admin";password="admin123"} | ConvertTo-Json -Compress)
$loginResp = Invoke-RestMethod -Uri "http://localhost:5261/api/auth/login" -Method POST -Body $loginBody -ContentType "application/json"
$adminId = $loginResp.user.id
$headers = @{ "X-User-Id" = $adminId.ToString() }

try {
    $seedResp = Invoke-WebRequest -Uri "http://localhost:5261/api/admin/seed-classes" -Headers $headers -UseBasicParsing
    $json = $seedResp.Content | ConvertFrom-Json
    if ($json.success) { Write-Host "    כיתות נוצרו" -ForegroundColor Green }
    else { Write-Host "    $($json.message)" -ForegroundColor Red }
} catch {
    $err = $_.ErrorDetails.Message
    Write-Host "    שגיאה ב-seed" -ForegroundColor Red
    Write-Host "    פתח Supabase Dashboard > SQL Editor והרץ:" -ForegroundColor Yellow
    Write-Host "    SRC\Backend\Migrations\001_classes.sql" -ForegroundColor Cyan
}

# 4. הפעלת Frontend
Write-Host "`n[4] מפעיל Frontend..." -ForegroundColor Yellow
$frontendPath = Join-Path $scriptRoot "Frontend\WpfMaster.App"
Start-Process -FilePath "dotnet" -ArgumentList "run" -WorkingDirectory $frontendPath
Write-Host "`nConnect: admin / admin123" -ForegroundColor Cyan
