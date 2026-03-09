# ╔══════════════════════════════════════════════════════════════╗
# ║  setup.ps1 — הגדרת פרויקט WPF לתלמיד                       ║
# ║  הרץ קובץ זה פעם אחת לפני פתיחת הפרויקט ב-Visual Studio    ║
# ╚══════════════════════════════════════════════════════════════╝

Write-Host ""
Write-Host "╔══════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║     הגדרת פרויקט WPF — WPF Masterclass   ║" -ForegroundColor Cyan
Write-Host "╚══════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""
Write-Host "דוגמאות לשמות פרויקט:" -ForegroundColor Yellow
Write-Host "  LibraryApp.Wpf     — מערכת ניהול ספרייה"
Write-Host "  StoreManager.Wpf   — מערכת ניהול חנות"
Write-Host "  ClinicApp.Wpf      — מערכת ניהול קליניקה"
Write-Host "  TaskManager.Wpf    — מנהל משימות"
Write-Host ""

$projectName = Read-Host "הכנס את שם הפרויקט שלך (פורמט: ShortName.Wpf)"

if (-not $projectName -or -not $projectName.Contains(".")) {
    Write-Host "❌ שם לא תקין. השתמש בפורמט: LibraryApp.Wpf" -ForegroundColor Red
    exit 1
}

$shortName = $projectName.Split('.')[0]
$scaffoldDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectDir  = Join-Path $scaffoldDir "YourApp.Wpf"

Write-Host ""
Write-Host "מגדיר פרויקט: $projectName ..." -ForegroundColor Green

# החלפת namespace בכל קבצי הטקסט
$extensions = @("*.cs", "*.xaml", "*.csproj", "*.sln", "*.sql", "*.md", "*.json")
foreach ($ext in $extensions) {
    Get-ChildItem -Path $scaffoldDir -Recurse -Filter $ext | ForEach-Object {
        $content = [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8)
        if ($content -match "YourApp\.Wpf") {
            $newContent = $content -replace "YourApp\.Wpf", $projectName
            [System.IO.File]::WriteAllText($_.FullName, $newContent, [System.Text.Encoding]::UTF8)
        }
    }
}

# שינוי שם תיקיית הפרויקט
if (Test-Path $projectDir) {
    $newProjectDir = Join-Path $scaffoldDir $shortName
    Rename-Item $projectDir $newProjectDir -ErrorAction SilentlyContinue
}

# שינוי שם קובץ .csproj
$newProjectDir2 = Join-Path $scaffoldDir $shortName
$oldCsproj = Join-Path $newProjectDir2 "YourApp.Wpf.csproj"
$newCsproj  = Join-Path $newProjectDir2 "$projectName.csproj"
if (Test-Path $oldCsproj) { Rename-Item $oldCsproj $newCsproj }

# שינוי שם קובץ .sln
$oldSln = Join-Path $scaffoldDir "YourApp.Wpf.sln"
$newSln  = Join-Path $scaffoldDir "$projectName.sln"
if (Test-Path $oldSln) { Rename-Item $oldSln $newSln }

Write-Host ""
Write-Host "╔══════════════════════════════════════════╗" -ForegroundColor Green
Write-Host "║  ✅ הפרויקט מוכן!                         ║" -ForegroundColor Green
Write-Host "╠══════════════════════════════════════════╣" -ForegroundColor Green
Write-Host "║  הצעדים הבאים:                            ║" -ForegroundColor Green
Write-Host "║  1. פתח את $projectName.sln               ║" -ForegroundColor Green
Write-Host "║  2. לחץ F5 — הפרויקט אמור להיבנות        ║" -ForegroundColor Green
Write-Host "║  3. חפש // TODO Unit 1 והתחל לממש        ║" -ForegroundColor Green
Write-Host "╚══════════════════════════════════════════╝" -ForegroundColor Green
Write-Host ""
