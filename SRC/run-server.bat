@echo off
chcp 65001 >nul
title WpfMaster Backend Server
cd /d "%~dp0Backend"
taskkill /F /IM WpfMaster.Api.exe 2>nul
timeout /t 2 /nobreak >nul
echo הפעלת שרת Backend...
dotnet run
pause
