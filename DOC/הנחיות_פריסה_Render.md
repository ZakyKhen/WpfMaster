# פריסת Backend ל-Render — מדריך שלב־אחר־שלב

מדריך זה מסביר איך להעלות את שרת ה-Backend של WpfMaster ל-Render כדי שהתלמידים יוכלו לעבוד מהבית.

---

## דרישות מקדימות

- [ ] חשבון ב-[Render.com](https://render.com) (חינם)
- [ ] חשבון ב-[GitHub](https://github.com)
- [ ] הפרויקט ב-GitHub (ציבורי או פרטי — אם פרטי, חבר את חשבון Render)
- [ ] Supabase: פרויקט קיים עם Url ו-AnonKey

---

## שלב 1 — העלאת הפרויקט ל-GitHub

אם הפרויקט עדיין לא ב-GitHub:

1. צור Repository חדש ב-GitHub.
2. דחוף את הקוד (כולל תיקיית `SRC`).
3. וודא שהקבצים הבאים נמצאים ב-repo:
   - `SRC/Backend/Dockerfile`
   - `SRC/Backend/WpfMaster.Api.csproj`
   - `SRC/Backend/Program.cs`
   - `SRC/Backend/Controllers/`
   - `SRC/Backend/wwwroot/` (שיעורי HTML)

---

## שלב 2 — יצירת שירות ב-Render

1. היכנס ל-[Render Dashboard](https://dashboard.render.com).
2. לחץ **New +** → **Web Service**.
3. **חבר את ה-Repository** — בחר את המאגר של הפרויקט.
4. אם המאגר פרטי — אשר גישה ל-Render.

### הגדרות השירות

| שדה | ערך |
|-----|-----|
| **Name** | `wpfmaster-api` (או כל שם שייתן לך כתובת כמו `wpfmaster-api.onrender.com`) |
| **Region** | בחר אזור קרוב (למשל Frankfurt לאירופה) |
| **Branch** | `main` (או הענף הראשי שלך) |
| **Root Directory** | `SRC/Backend` |
| **Runtime** | **Docker** |
| **Instance Type** | **Free** |

### פקודות Build ו-Start

כש-Render מריץ Docker, הוא מפעיל את ה-Dockerfile. אין צורך להזין פקודות ידנית — השאר את השדות **Build Command** ו-**Start Command** ריקים (או ברירת המחדל).

---

## שלב 3 — משתני סביבה (Environment Variables)

ב-Render, עבור לשירות → **Environment** → **Add Environment Variable**.

הוסף את המשתנים הבאים:

| Key | Value | חובה |
|-----|-------|------|
| `Supabase__Url` | `https://xxxx.supabase.co` | ✓ |
| `Supabase__AnonKey` | `eyJhbGciOiJIUzI1...` (מפתח Anon מ-Supabase) | ✓ |
| `AppBaseUrl` | `https://wpfmaster-api.onrender.com` | ✓ (חשוב!) |

**שים לב:**
- החלף את `AppBaseUrl` בכתובת האמיתית של השירות שלך ב-Render (תקבל אותה אחרי ה-Deploy הראשון).
- ב-ASP.NET Core, `Supabase__Url` (עם שני קווים תחתונים) מגדיר את `Supabase:Url`.

### איפה למצוא את הערכים ב-Supabase

1. היכנס ל-[Supabase Dashboard](https://supabase.com/dashboard).
2. בחר את הפרויקט.
3. **Settings** → **API**:
   - **Project URL** → `Supabase__Url`
   - **anon public** (key) → `Supabase__AnonKey`

---

## שלב 4 — הוספת Redirect URL ב-Supabase (לכניסה חיצונית)

אם אתה משתמש בכניסה עם Google/GitHub:

1. ב-Supabase: **Authentication** → **URL Configuration**.
2. ב-**Redirect URLs** הוסף:
   - `https://wpfmaster-api.onrender.com/api/auth/callback`
3. החלף את הכתובת בכתובת השירות שלך ב-Render.

---

## שלב 5 — Deploy

1. לחץ **Create Web Service**.
2. Render יתחיל לבנות את ה-Docker image ויפרוס את האפליקציה.
3. המתן 3–5 דקות עד שהסטטוס יהיה **Live**.
4. העתק את הכתובת (למשל `https://wpfmaster-api.onrender.com`).
5. אם טרם הוספת — עדכן את `AppBaseUrl` ב-Environment Variables לכתובת הזו, ולחץ **Save Changes** (Render יריץ Deploy מחדש).

---

## שלב 6 — בדיקה

1. בדפדפן: `https://[הכתובת-שלך]/api/health`  
   אמור להחזיר: `{"status":"ok","time":"..."}`

2. הרץ seed-admin (פעם אחת):
   ```
   POST https://[הכתובת-שלך]/api/auth/seed-admin
   ```

3. התחברות:
   ```
   POST https://[הכתובת-שלך]/api/auth/login
   Body: {"username":"admin","password":"admin123"}
   ```

---

## שלב 7 — חבילת תלמיד

לאחר שה-Backend פועל ב-Render:

1. צור ZIP מתוך `SRC/Frontend/WpfMaster.App`.
2. ערוך `appsettings.json` בתוך ה-ZIP:

```json
{
  "ApiBaseUrl": "https://wpfmaster-api.onrender.com/api/"
}
```

3. שלח לתלמידים את ה-ZIP + הוראות:
   - התקן .NET 8 או 9
   - חלץ את ה-ZIP
   - הרץ `dotnet run` בתיקייה
   - התחבר: admin / admin123

---

## הערות חשובות

### Free Tier — שינה אחרי 15 דקות
- השרת "נרדם" אחרי ~15 דקות ללא גישה.
- בכניסה הראשונה אחרי שינה — ההתעוררות לוקחת כ-30–50 שניות.
- אם האפליקציה מציגה "השרת לא זמין" — המתין דקה ונסה שוב.

### עדכון הקוד
- כל `git push` לענף המחובר (למשל `main`) מפעיל Deploy אוטומטי ב-Render.

### מיגרציה (classes, class_id)
- אם טרם הרצת מיגרציות — הרץ אותן ב-Supabase SQL Editor:
  - `Backend/Migrations/001_classes.sql`
  - `Backend/Migrations/002_add_class_id_to_users.sql`
  - `Backend/Migrations/003_add_teacher_role.sql`

### אבטחה
- **אל תעלה מפתחות Supabase ל-repo ציבורי.**
- השתמש במשתני סביבה ב-Render; הם דורסים את `appsettings.json`.

---

## פתרון תקלות

| בעיה | פתרון |
|------|--------|
| Deploy נכשל | בדוק ב-Logs של Render — לרוב חסר משתנה סביבה או שגיאה ב-build. |
| 503 / השרת לא זמין | השרת עדיין מתעורר. המתן דקה ונסה שוב. |
| seed-admin נכשל | וודא שהטבלאות `users` ו-`roles` קיימות ב-Supabase. |
| כניסה נכשלת | וודא ש-`Supabase__Url` ו-`Supabase__AnonKey` נכונים ומתאימים לפרויקט הנכון. |
