@echo off
cd /d "%~dp0"
dotnet run --project ParkingGarage.csproj -- --demo
if errorlevel 1 (
  echo.
  echo Startup did not finish. Check the message above and README.md.
  pause
)
