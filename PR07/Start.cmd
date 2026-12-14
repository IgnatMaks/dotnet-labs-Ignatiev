@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>&1 || (echo Install .NET 10 SDK first. & pause & exit /b 1)
dotnet user-secrets list --project Shop.Api | findstr /i /c:"Jwt:Key = " >nul
if errorlevel 1 (
  powershell.exe -NoProfile -Command "$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create(); $bytes = New-Object byte[] 48; $rng.GetBytes($bytes); $key = [Convert]::ToBase64String($bytes); dotnet user-secrets set 'Jwt:Key' $key --project Shop.Api; $rng.Dispose(); exit $LASTEXITCODE"
  if errorlevel 1 (echo Failed to set a local JWT key. & pause & exit /b 1)
)
echo Restoring packages and building Shop.Api ...
dotnet build Shop.Api -m:1
if errorlevel 1 (pause & exit /b 1)
echo Scalar - http://localhost:5107/scalar/
start "" /b powershell.exe -NoProfile -Command "for ($i=0; $i -lt 60; $i++) { try { $null = Invoke-WebRequest -UseBasicParsing -Uri 'http://localhost:5107/openapi/v1.json' -TimeoutSec 2; Start-Process 'http://localhost:5107/scalar/'; break } catch { Start-Sleep -Seconds 1 } }"
dotnet run --project Shop.Api --no-build --launch-profile Shop.Api
pause
