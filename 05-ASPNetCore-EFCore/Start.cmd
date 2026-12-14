@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>&1 || (echo Install .NET 10 SDK first. & pause & exit /b 1)
echo Restoring packages and building Shop.Api ...
dotnet build Shop.Api -m:1
if errorlevel 1 (pause & exit /b 1)
echo Scalar - http://localhost:5105/scalar/
start "" /b powershell.exe -NoProfile -Command "for ($i=0; $i -lt 60; $i++) { try { $null = Invoke-WebRequest -UseBasicParsing -Uri 'http://localhost:5105/openapi/v1.json' -TimeoutSec 2; Start-Process 'http://localhost:5105/scalar/'; break } catch { Start-Sleep -Seconds 1 } }"
dotnet run --project Shop.Api --no-build --launch-profile Shop.Api
pause
