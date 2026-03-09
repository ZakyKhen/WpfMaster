# ארכיטקטורת המערכת - אקו-סיסטם למידה WPF

מסמך זה מתאר את התמונה המלאה של המערכת, הכוללת את שרת הלוגיקה, אפליקציית המדריך ופרויקט התלמיד.

## 🏗️ מבנה העל (High-Level Architecture)

```mermaid
graph TD
    subgraph "Server Layer (ASP.NET Core / Web API)"
        API[Logic & Validation Engine]
        DB[(SQLite Database)]
        API --> DB
    end

    subgraph "Learning Layer (WPF Tutor App)"
        Tutor[WPF Tutor Shell]
        Lessons[Lesson Content - WebView2]
        Sims[WPF Simulators]
        Glossary[Interactive Glossary]
        Dashboard[Teacher Analytics Dashboard]
        Tutor --> Lessons
        Tutor --> Sims
        Tutor --> Glossary
        Tutor --> Dashboard
        Lessons --> API
    end

    subgraph "Student Layer (WPF Project)"
        StudentApp[Student WPF App]
        StudentApp --> API
    end

    Tutor -.->|Provides Code & Guidance| StudentApp
```

### 1. השכבה הלוגית (Backend API)
השרת משמש כ"מרכז הידע" והאימות של המערכת:
- **ניהול נתונים:** שמירת משתמשים, רמות הרשאה ומידע מהטבלאות ב-SQLite.
- **מנוע אימות (Business Logic):** בדיקה של תקינות נתונים (למשל: האם סיסמה עומדת בדרישות) והחזרת תשובה ללקוח.
- **פרוטוקול:** תקשורת מבוססת REST (JSON) מעל HTTP.

### 2. שכבת הלמידה (WPF Tutor App)
מרחב העבודה של התלמיד הכולל את מנוע הלימוד:
- **תצוגת שיעור (Hybrid):** שימוש ב-`WebView2` להצגת תוכן עשיר, מעוצב ואינטראקטיבי עם כפתורי העתקה.
- **סימולטורים:** רכיבי WPF פנימיים המדגימים ביינדינג, לייאאוט ו-ADO.NET "בשידור חי".
- **ניווט חכם:** גלוסרי מקושר (Deep-Linking) המאפשר לקפוץ מהסבר לשיעור ובחירה מהירה של פרקים.

### 3. פרויקט התלמיד (Student Interface)
התוצר שהתלמיד בונה:
- **Client-Only:** התלמיד מתמקד בבניית ה-Views וה-ViewModels.
- **API Integration:** למידה של עבודה עם `HttpClient` כדי לשלוח ולקבל נתונים מהשרת.

---

## 🛠️ Stack טכנולוגי נבחר
- **שפת פיתוח:** C# (.NET 6/8 או .NET Framework 4.8 לפי בחירה).
- **Frontend:** WPF (XAML).
- **Backend:** ASP.NET Core Web API (לשרת הלוגיקה).
- **Database:** SQLite (קובץ מקומי לניידות מקסימלית).
- **Communication:** `System.Net.Http` (HttpClient) ו-`System.Text.Json`.
- **Hybrid Content:** `Microsoft.Web.WebView2` להצגת השיעורים.

## 🔄 זרימת עבודה (Workflow)
1. התלמיד קורא על מושג ב-WPF Tutor (למשל: Login).
2. השרת מסביר לו מדוע צריך אימות לוגי ב-Backend.
3. התלמיד מתנסה בסימולטור שמדגים שליחת JSON לשרת וקבלת תשובה.
4. התלמיד מעתיק את "שלד הקוד" לפרויקט ה-VS שלו ומממש את המילוי.
5. התלמיד מריץ את האפליקציה שלו ורואה אותה מתקשרת עם השרת האמיתי.
