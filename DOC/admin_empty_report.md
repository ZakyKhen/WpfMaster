# דו"ח חקירה — לוח בקרה אדמין ריק

## סיכום מנהלים

**בעיה:** משתמש שמתחבר כאדמין ולוחץ על "לוח בקרה" רואה אזור תוכן ריק.

**סיבה שורשית:** ה־Binding ל־`AdminShellViewModel` לא מתעדכן אחרי התחברות. הפרופרטי חושבה בזמן טעינת החלון כשהמשתמש עדיין לא מחובר, ומחזירה `null`. לא מתבצעת קריאה חוזרת ל־getter אחרי `CurrentUser` משתנה.

**תיקון:** הוספת `OnPropertyChanged(nameof(AdminShellViewModel))` בשלושה מקומות:
1. `OnCurrentUserChanged` — אחרי התחברות/ניתוק
2. `ToggleAdminView` — בעת מעבר לתצוגת אדמין
3. `Logout` — אחרי איפוס `_adminShellViewModel`

---

## ארכיטקטורה — זרימת הנתונים

```
MainWindow.DataContext = MainViewModel
    │
    ├─ IsLoggedIn, IsAdminView
    │
    ├─ ContentControl (Admin)
    │   Content = {Binding AdminShellViewModel}  ◀── Binding לא התעדכן!
    │   DataTemplate → AdminShellView
    │       DataContext = AdminShellViewModel
    │
    └─ AdminShellView
        ├─ AdminNavItems
        └─ ContentControl Content = {Binding CurrentAdminView}
            ContentTemplateSelector → AdminDashboardView / AdminUsersView / TeacherProgressView
```

**נקודת הכשל:** ברגע טעינת החלון, `AdminShellViewModel` עוד לא קיים (CurrentUser=null). ה־Content binding קורא את ה־getter ומקבל null. כשהמשתמש מתחבר כאדמין, אף `PropertyChanged` לא נשלח עבור `AdminShellViewModel`, ולכן ה־Content נשאר null.

---

## בדיקות (UT)

הרצת `dotnet test` מצריכה לסגור את WpfMaster.App.exe (קובץ נעול).

| בדיקה | סטטוס |
|-------|--------|
| Frontend WpfMaster.Tests | 41 tests (סגור אפליקציה לפני הרצה) |
| ExternalLoginTests | 5 tests |
| ApiServiceTests | Passed |
| GlossaryTests | Passed |

---

## המלצות נוספות

1. **יצירת כיתות:** הרץ `SRC/Backend/Migrations/001_classes.sql` ב־Supabase לפני שימוש בלוח הבקרה.
2. **אתחול:** כאדמין, לחץ על "יצירת כיתות (seed)" כדי ליצור כיתות דוגמה.
