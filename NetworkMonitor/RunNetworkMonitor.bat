@echo off
echo Starting Network Monitor...
echo.
echo If the application appears to be frozen:
echo 1. Check if you have active network connections
echo 2. Try running as Administrator for better process detection
echo 3. Wait a few seconds for the monitoring to start
echo.
start "" ".\bin\Debug\net8.0-windows\NetworkMonitor.exe"