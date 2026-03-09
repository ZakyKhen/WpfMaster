# Supabase (Sofa) - פרטי התחברות והגדרות פרויקט

מסמך זה מרכז את כל המידע הנחוץ לניהול ה-Database ומערכת ה-Authentication ב-Supabase.

> [!WARNING]
> **אבטחה:** מסמך זה מכיל פרטים רגישים. מומלץ לא לשתף אותו ולהגדיר סיסמאות חזקות.

---

## 🔗 פרטי פרויקט (Project Details)

*   **Project URL:** `https://cgnddhiixjtryjqccota.supabase.co`
*   **Anon Key:** `eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6ImNnbmRkaGlpeGp0cnlqcWNjb3RhIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NzE4ODAwNDAsImV4cCI6MjA4NzQ1NjA0MH0.Nmi3PDwZC4Q5sH7wDx1T98Qypj8NdOEePuBgWhznR1k`
*   **Database Host:** `db.cgnddhiixjtryjqccota.supabase.co`

---

## 🔐 פרטי התחברות (Login Credentials)

*   **אימייל/שם משתמש (Dashboard):** `ort.zaky@gmail.com`
*   **סיסמת Dashboard:** `adminbzk003`
*   **סיסמת Database (Postgres):** `adminbzk003` (שימו לב: זו הסיסמה ששימשה ל-User הראשוני ב-Seed)
    *   *הערה: סיסמה זו נחוצה לחיבור חיצוני ל-DB או לביצוע Migrations.*

---

## 🛠️ הגדרות אימות (Authentication Settings)

### 📌 Google OAuth
*   **Client ID:** `[הוסף את ה-Client ID מ-Google Cloud Console]`
*   **Client Secret:** `[הוסף את ה-Client Secret מ-Google Cloud Console]`
*   **Callback URL (בגוגל):** `https://cgnddhiixjtryjqccota.supabase.co/auth/v1/callback`

### 📌 Redirect Rules
באפליקציית ה-WPF שלנו, הגדרנו ש-Supabase יחזיר את המשתמש לכתובת הבאה:
`http://localhost:5261/api/auth/callback`

---

## 📂 מבנה ה-Database (ERD)

המערכת משתמשת בטבלאות הבאות:
1.  **users:** פרטי משתמשים (כולל מזהה ספק חיצוני).
2.  **chapters:** פרקי לימוד.
3.  **lessons:** שיעורים (מקושרים לפרקים).
4.  **roles:** תפקידים (Admin, Student, Guest).

---

## ❓ איך לבצע גיבוי?
ניתן לייצא את הנתונים (Export) ישירות מה-Table Editor ב-Supabase Dashboard לקובץ CSV או SQL.
