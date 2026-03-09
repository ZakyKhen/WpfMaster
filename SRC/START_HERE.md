# הפעלת WPF Masterclass

## שלב 1 — הפעלת השרת (חובה לפני התחברות)

לפני פתיחת אפליקציית הלומדה, הפעל את שרת ה-Backend:

**אפשרות א — לחיצה כפולה:**
```
run-server.bat
```

**אפשרות ב — PowerShell:**
```powershell
.\run-backend.ps1
```

השאר את חלון השרת פתוח. כשמופיעה ההודעה `Now listening on: http://localhost:5261` — השרת מוכן.

## שלב 2 — הפעלת האפליקציה

פתח את `WpfMaster.sln` ב-Visual Studio והרץ את **WpfMaster.App**.

או מהטרמינל:
```powershell
dotnet run --project Frontend/WpfMaster.App
```

## שים לב

- אם התחברות נכשלת עם הודעה על חיבור לשרת — ודא שהשרת פועל (שלב 1).
- `run-server.bat` ו-`run-backend.ps1` נמצאים בתיקיית `SRC`.
