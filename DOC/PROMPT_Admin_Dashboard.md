# פרומפט ליצירת Admin Dashboard מקצועי — לומדת WPF

## הקשר הפרויקט

פרויקט **לומדת WPF** הכולל:
- **WpfMaster.App** — אפליקציית WPF עם WebView2 לטעינת שיעורי HTML
- **Backend API** (ASP.NET) — סילבוס, התקדמות, Auth (Supabase/SQLite)
- **שיעורים** — קבצי HTML ב-`wwwroot/lessons/UnitX/`
- **סימולטורים** — קבצי HTML ב-`wwwroot/simulators/`
- **מודלים:** Chapters, Lessons, Users, StudentProgress, Roles

---

## מטרה

צור **Admin Dashboard מקצועי, מקיף ומרשים** לטיפול מלא בכל חלקי אפליקציית הלומדה. הממשק יהיה **מהיקיפות, עשיר מקצועית** ועם **UX/UI מעולים** ברמת מוצר מוגמר.

---

## דרישות פונקציונליות

### 1. מבנה כללי (Shell)

- **ניווט צד (Sidebar)** קבוע — אייקון + טקסט לכל סעיף
- סעיפים: דשבורד ראשי, משתמשים, יחידות/שיעורים, סימולטורים, התקדמות, הגדרות
- סמן ויזואלי לסעיף הפעיל
- **Header עליון** — לוגו, שם משתמש, תפריט פרופיל
- **Content מרכזי** שמשתנה לפי בחירה
- **Footer** — גרסה / סטטוס חיבור (אופציונלי)

### 2. דשבורד ראשי (Overview)

- **קלפים סטטיסטיים:** משתמשים, משתמשים פעילים, שיעורים, שיעורים שהושלמו, תלמידים תקועים
- **פעילות אחרונה** — 5–10 פעולות אחרונות
- גרף התקדמות (אופציונלי)

### 3. ניהול משתמשים

- **DataGrid** — שם, אימייל, תפקיד, תאריך הצטרפות
- **חיפוש** בזמן אמת, **סינון** לפי תפקיד
- **CRUD מלא** — הוספה, עריכה, מחיקה (עם אישור)
- פאנל צד / Dialog לטופס
- שינוי סיסמה בהוספה/עריכה

### 4. ניהול יחידות ושיעורים (Syllabus)

- **היררכיה:** Chapters → Lessons
- רשימת יחידות, לחיצה מציגה שיעורים
- טבלת שיעורים: כותרת, ContentPath, SortOrder, תיאור
- גרירה לשינוי סדר (Drag & Drop)
- CRUD יחידה ושיעור
- תצוגה מקדימה

### 5. ניהול סימולטורים

- רשימת קבצי HTML ב-`simulators/`
- מיפוי ליחידה/שיעור
- תצוגה מקדימה

### 6. מעקב התקדמות

- טבלה: משתמש, שיעור, סטטוס, תאריכים
- סינון לפי משתמש / יחידה / תאריך
- ייצוא CSV (אופציונלי)

### 7. הגדרות

- Base URL, Dark/Light Mode
- אימות חיבור ל-DB

### 8. גלוסרי (אם קיים)

- טבלה + CRUD למונחים והגדרות

---

## דרישות UX/UI

### עיצוב

- פלטת צבעים עקבית (Primary, Accent, Success, Error)
- Typography קריא, כותרות ברורות
- ריווחים עקביים (8, 16, 24)
- כרטיסים עם צל ופינות מעוגלות
- כפתורים: Primary, Secondary, Danger

### חוויית משתמש

- **Feedback** — Loading, Toast להצלחה/שגיאה
- **אישורים** — Dialog לפני מחיקה
- **ולידציה** — שדות חובה, הודעות ברורות
- **RTL** — תמיכה מלאה בעברית
- Hover effects, מעברים חלקים

---

## דרישות טכניות

- **MVVM** — ללא לוגיקה ב-Code Behind
- **DockPanel/Grid** ל-Layout
- **DataGrid + DataTemplate** לטבלאות
- **Styles** גלובליים (AppStyles, Colors, Theme)
- **הגבלת גישה** — Admin בלבד

---

## מבנה קבצים

```
Views/AdminShellView.xaml
Views/AdminDashboardOverview.xaml
Views/AdminUsersView.xaml
Views/AdminSyllabusView.xaml
Views/AdminSimulatorsView.xaml
Views/AdminProgressView.xaml
Views/AdminSettingsView.xaml

ViewModels/AdminShellViewModel.cs
ViewModels/AdminUsersViewModel.cs
...
```

---

## סדר מימוש מומלץ

1. AdminShellView — Sidebar + Content
2. AdminDashboardOverview — קלפי סטטיסטיקות
3. AdminUsersView — CRUD + חיפוש + סינון
4. AdminSyllabusView — Chapters + Lessons
5. AdminSimulatorsView
6. AdminProgressView
7. AdminSettingsView
8. פיינל-טאץ' — אנימציות, Toast, ולידציות
