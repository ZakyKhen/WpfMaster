@echo off
chcp 65001 >nul
echo מפעיל מיגרציה (class_id ב-users)...
powershell -NoProfile -Command "try { $r = Invoke-RestMethod -Uri 'http://localhost:5261/api/migrate/run' -Method Get; Write-Host $r } catch { Write-Host $_.Exception.Message }"
echo.
echo אם קיבלת שגיאת DatabaseUrl - הרץ את הקובץ Backend\Migrations\002_add_class_id_to_users.sql ב-Supabase SQL Editor.
pause
