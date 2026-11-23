@echo off
cd /d "%~dp0"
dotnet run --project ParkingGarage.csproj -- --self-test
echo.
echo Check completed with exit code %errorlevel%.
pause
