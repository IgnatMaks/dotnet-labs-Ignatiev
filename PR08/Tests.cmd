@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>&1 || (echo Install .NET 10 SDK first. & pause & exit /b 1)
dotnet test Shop.Tests -m:1
pause
