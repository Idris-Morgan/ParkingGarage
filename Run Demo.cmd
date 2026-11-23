@echo off
cd /d "%~dp0"
dotnet run --project ParkingGarage.csproj
if errorlevel 1 pause
