# 🎓 WPF Masterclass — פרויקט התלמיד

> **ברוך הבא!** זהו שלד הפרויקט שלך. קרא את המסמך הזה **לפני** שפותחים את Visual Studio.

---

## ⚡ צעד ראשון — הגדרת הפרויקט (חובה!)

פתח **PowerShell** בתיקייה זו והרץ:

```powershell
.\setup.ps1
```

הסקריפט ישאל אותך על שם הפרויקט וישנה את כל הקבצים בהתאם.

**פורמט שם הפרויקט:** `ShortName.Wpf`

| דוגמה לשם | סוג פרויקט |
|-----------|-----------|
| `LibraryApp.Wpf` | מערכת ניהול ספרייה |
| `StoreManager.Wpf` | מערכת ניהול חנות |
| `ClinicApp.Wpf` | מערכת ניהול קליניקה |
| `TaskManager.Wpf` | מנהל משימות |
| `HotelApp.Wpf` | מערכת ניהול מלון |
| `SchoolApp.Wpf` | מערכת ניהול בית ספר |

---

## 📋 רשימת פרויקטים אפשריים (בחר אחד)

### קטגוריה א' — עסקי/מקצועי
1. 🏪 **StoreManager.Wpf** — ניהול מלאי ומכירות בחנות
2. 📚 **LibraryApp.Wpf** — ניהול השאלת ספרים
3. 🏥 **ClinicApp.Wpf** — ניהול תורים ומטופלים
4. 🏨 **HotelApp.Wpf** — הזמנות חדרים ואורחים
5. 🚗 **GarageApp.Wpf** — ניהול תיקוני רכבים
6. 📦 **WarehouseApp.Wpf** — ניהול מחסן ומשלוחים

### קטגוריה ב' — חינוך/ידע
7. 🎓 **SchoolApp.Wpf** — ניהול תלמידים וציונים
8. 📖 **CourseApp.Wpf** — ניהול קורסים ושיעורים
9. 🧪 **LabApp.Wpf** — ניהול ניסויי מעבדה
10. 📝 **ExamApp.Wpf** — מערכת בחינות

### קטגוריה ג' — אישי/צרכני
11. ✅ **TaskManager.Wpf** — ניהול משימות ו-TODO
12. 💰 **BudgetApp.Wpf** — ניהול הוצאות ותקציב
13. 🏋️ **FitnessApp.Wpf** — מעקב אימונים ותזונה
14. 📅 **PlannerApp.Wpf** — יומן ותכנון אישי
15. 🎵 **MusicApp.Wpf** — ניהול אוסף מוסיקה

### קטגוריה ד' — קהילה/שירות
16. 🤝 **VolunteerApp.Wpf** — ניהול מתנדבים
17. ⚽ **SportsApp.Wpf** — ניהול קבוצות ספורט
18. 🏠 **PropertyApp.Wpf** — ניהול נכסים להשכרה
19. 🐾 **PetApp.Wpf** — ניהול חיות מחמד וטיפולים
20. 🍕 **RestaurantApp.Wpf** — ניהול הזמנות מסעדה

---

## 📁 מבנה התיקיות

```
YourApp.Wpf/
│
├── Models/              ← מחלקות הנתונים (User, YourModel...)
├── ViewModels/          ← לוגיקת המסכים (MVVM)
│   ├── BaseViewModel.cs ← תשתית — אל תשנה!
│   ├── MainViewModel.cs ← ניהול ניווט
│   ├── LoginViewModel.cs
│   ├── RegisterViewModel.cs
│   ├── DashboardViewModel.cs
│   ├── DataViewModel.cs ← ViewModel לנתונים שלך
│   └── AdminViewModel.cs
│
├── Views/               ← מסכי XAML
│   ├── MainWindow.xaml
│   ├── LoginView.xaml
│   ├── RegisterView.xaml
│   ├── DashboardView.xaml
│   ├── DataView.xaml    ← מסך הנתונים שלך
│   └── AdminDashboardView.xaml
│
├── Services/            ← שירותים (DB, Auth, Navigation)
│   ├── DatabaseService.cs  ← חיבור ל-SQLite
│   ├── AuthService.cs      ← כניסה והרשמה
│   └── NavigationService.cs
│
├── Helpers/
│   └── RelayCommand.cs  ← ICommand — אל תשנה!
│
├── Converters/          ← IValueConverter
│   ├── BoolToVisibilityConverter.cs   ← מוכן
│   ├── InverseBoolToVisibilityConverter.cs ← מוכן
│   ├── StatusToColorConverter.cs      ← מוכן
│   └── YourConverter.cs               ← TODO: ממש!
│
├── Assets/
│   └── Styles/
│       ├── Colors.xaml      ← פלטת צבעים — מוכן
│       ├── DarkTheme.xaml   ← Dark Mode — מוכן
│       ├── LightTheme.xaml  ← Light Mode — מוכן
│       └── AppStyles.xaml   ← סגנונות גלובליים — מוכן
│
├── Assets/schema.sql    ← הגדרת מסד הנתונים — TODO!
├── App.xaml             ← הגדרות גלובליות — כמעט מוכן
└── MainWindow.xaml      ← חלון ראשי — כמעט מוכן
```

---

## 🗺️ TODO לפי Units — סדר המימוש

### Unit 1 — Layout (פרק 2)
- [ ] `MainWindow.xaml` — השלם את שלד ה-DockPanel
- [ ] `DashboardView.xaml` — בנה את קלפי הסיכום
- [ ] `DataView.xaml` — הגדר עמודות DataGrid לפי המודל שלך

### Unit 2 — Data Binding (פרק 4)
- [ ] `LoginView.xaml` — חבר TextBox לUsername ב-ViewModel
- [ ] `RegisterView.xaml` — גבול אדום על שגיאות, hint text
- [ ] `DataView.xaml` — חבר טופס הוספה ל-ViewModel

### Unit 3 — MVVM (פרק 5)
- [ ] `LoginViewModel.cs` — RelayCommand עם CanExecute
- [ ] `RegisterViewModel.cs` — ולידציה + Disabled כפתור
- [ ] `DataViewModel.cs` — CRUD Commands

### Unit 4 — SQLite (פרק 6)
- [ ] `schema.sql` — הגדר טבלה ראשית
- [ ] `DatabaseService.cs` — ממש GetAllItems, AddItem, UpdateItem, DeleteItem
- [ ] `DataViewModel.cs` — חבר ל-DatabaseService

### Unit 5 — IValueConverter (פרק 4)
- [ ] `YourConverter.cs` — ממש Converter ייעודי לפרויקט
- [ ] חבר ב-XAML ל-DataGrid

---

## 💡 כללי זהב

| ✅ עשה | ❌ אל תעשה |
|--------|-----------|
| קרא TODO לפני שאתה מממש | מחק TODO לפני שמימשת |
| לוגיקה **תמיד** ב-ViewModel | לוגיקה ב-Code Behind |
| `ObservableCollection<T>` | `List<T>` לרשימות ב-UI |
| `DynamicResource` לצבעים | `StaticResource` לצבעי Theme |
| `using` לחיבורי DB | חיבור פתוח בלי סגירה |

---

## ❓ איך לבקש עזרה נכון

כשאתה שואל מורה או AI, כלול תמיד:
1. **מה רצית לעשות** — "ניסיתי לגרום לכפתור להיות Disabled"
2. **מה קרה בפועל** — "הכפתור תמיד פעיל"
3. **הקוד הרלוונטי** — ה-ViewModel + ה-XAML
4. **הודעת השגיאה** — מה-Output Window ב-Visual Studio

---

*WPF Masterclass — פרויקט סיום | מרץ 2026*
