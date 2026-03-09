# פרומפט — מימוש אוטונומי מלא של פרויקט WPF Masterclass

---

אתה סוכן פיתוח אוטונומי מלא. משימתך: לממש את פרויקט WPF Masterclass מ-שלב 0 עד שלב 4 בצורה מלאה, עם Unit Tests לכל רכיב, ועדכון רציף של הצ'קליסט בתוכנית העבודה.

---

## הקשר הפרויקט

### מיקום קבצים:
- **תוכנית עבודה (צ'קליסט):** `e:\Tera\CMPTR\WPF\דף דרישות למשימת 30 אחוז\DOC\work_plan.md`
- **מדריך דרישות:** `e:\Tera\CMPTR\WPF\דף דרישות למשימת 30 אחוז\DOC\student_project_guide.md`
- **תיקיית קוד:** `e:\Tera\CMPTR\WPF\דף דרישות למשימת 30 אחוז\SRC\`
- **כיוון:** RTL (עברית), OS: Windows 10, Shell: PowerShell

### מה כבר קיים:
- פרויקט `WpfMaster.App` קיים תחת `SRC/Frontend/WpfMaster.App/`
- פרויקט Backend `WpfMaster.Api` קיים תחת `SRC/Backend/`
- אין עדיין `WpfMaster.Demo`, `WpfMaster.Tests`, ו-`WpfMaster.Scaffold`

---

## כלל העדיפות — קרא לפני הכל

**לאחר כל משימה שהושלמה:**
1. עדכן את `work_plan.md` — שנה `[ ]` ל-`[x]` עבור המשימה שהושלמה
2. שנה `[ ]` ל-`[/]` עבור המשימה הבאה בתהליך
3. הרץ את ה-Unit Tests הרלוונטיים ווודא שהם עוברים לפני שממשיכים
4. אם Test נכשל — תקן לפני שמסמנים הושלם

---

## שלב 0 — בנה את `WpfMaster.Demo` (עדיפות ראשונה)

### 0.1 הקמת פרויקט — בצע בפקודות:
```powershell
# ב-SRC/:
dotnet new wpf -n WpfMaster.Demo -f net9.0-windows -o SRC/Demo/WpfMaster.Demo
dotnet new xunit -n WpfMaster.Tests -f net9.0-windows -o SRC/Tests/WpfMaster.Tests
dotnet new sln -n WpfMaster -o .
dotnet sln WpfMaster.sln add SRC/Frontend/WpfMaster.App/WpfMaster.App.csproj
dotnet sln WpfMaster.sln add SRC/Demo/WpfMaster.Demo/WpfMaster.Demo.csproj
dotnet sln WpfMaster.sln add SRC/Tests/WpfMaster.Tests/WpfMaster.Tests.csproj
```

הוסף NuGet לכל פרויקט:
- `WpfMaster.Demo`: `Microsoft.Data.Sqlite`, `BCrypt.Net-Next`
- `WpfMaster.Tests`: `xunit`, `xunit.runner.visualstudio`, `FluentAssertions`, `Moq`

### 0.2 מבנה תיקיות — צור בדיוק:
```
WpfMaster.Demo/
├── Models/
│   ├── User.cs           (Id, Username, Email, PasswordHash, Role, CreatedAt)
│   └── InventoryItem.cs  (Id, Name, Category, Price, Quantity, Status)
├── ViewModels/
│   ├── BaseViewModel.cs
│   ├── MainViewModel.cs
│   ├── LoginViewModel.cs
│   ├── RegisterViewModel.cs
│   ├── DashboardViewModel.cs
│   └── AdminViewModel.cs
├── Views/
│   ├── MainPage.xaml
│   ├── LoginView.xaml
│   ├── RegisterView.xaml
│   ├── Dashboard.xaml
│   ├── AdminDashboard.xaml
│   └── DataView.xaml
├── Services/
│   ├── DatabaseService.cs
│   ├── NavigationService.cs
│   └── AuthService.cs
├── Converters/
│   ├── BoolToVisibilityConverter.cs
│   ├── InverseBoolToVisibilityConverter.cs
│   ├── StatusToColorConverter.cs
│   ├── RoleToIconConverter.cs
│   └── DateToDaysRemainingConverter.cs
├── Helpers/
│   └── RelayCommand.cs
└── Assets/
    ├── Styles/
    │   ├── Colors.xaml
    │   ├── AppStyles.xaml
    │   ├── DarkTheme.xaml
    │   └── LightTheme.xaml
    └── schema.sql
```

### 0.3 BaseViewModel — דרישות מדויקות:
```csharp
// ViewModels/BaseViewModel.cs
// חייב לממש: INotifyPropertyChanged, SetProperty<T>, OnPropertyChanged
// כל property ב-ViewModel ישתמש ב-SetProperty
```

### 0.4 RelayCommand — דרישות:
```csharp
// Helpers/RelayCommand.cs
// חייב לממש: ICommand, Execute, CanExecute, RaiseCanExecuteChanged
// גנרי: RelayCommand<T> בנוסף ל-RelayCommand
```

### 0.5 Models:

**User.cs:** `Id (int), Username (string), Email (string), PasswordHash (string), Role (string: "Admin"/"User"/"Guest"), CreatedAt (DateTime)`

**InventoryItem.cs (לדוגמה):** `Id (int), Name (string), Category (string), Price (decimal), Quantity (int), Status (string: "active"/"warning"/"expired")`

### 0.6 Services:

**DatabaseService.cs:**
- בנאי: מקבל `connectionString`, יוצר DB + טבלאות אם לא קיימות
- `InitializeDatabase()` — מריץ `schema.sql`
- `AddUser(User user)` — Connected Mode, פרמטרים
- `UpdateUser(User user)` — Connected Mode
- `DeleteUser(int userId)` — Connected Mode
- `GetAllUsers()` — Disconnected Mode → `List<User>`
- `SearchUsers(string query)` — LIKE על שם + אימייל
- `GetUserByUsername(string username)` — לכניסה
- `AddItem(InventoryItem item)` — Connected Mode
- `UpdateItem(InventoryItem item)` — Connected Mode
- `DeleteItem(int id)` — Connected Mode
- `GetAllItems()` — Disconnected Mode
- `SearchItems(string query, string? category = null)` — חיפוש + סינון

**AuthService.cs:**
- `Register(string username, string email, string password, string role)` → `bool`
- `Login(string username, string password)` → `User?`
- `HashPassword(string password)` → `string` (BCrypt)
- `VerifyPassword(string password, string hash)` → `bool`

**NavigationService.cs:**
- `NavigateTo<TViewModel>()` — מחליף את `CurrentView` ב-MainViewModel
- אירוע `OnNavigated` שה-MainViewModel מאזין לו

### 0.7 ViewModels:

**LoginViewModel.cs:**
- `Username` (TwoWay), `Password` (OneWayToSource), `ErrorMessage` (OneWay), `IsLoading` (OneWay)
- `LoginCommand` — כבוי כשהשדות ריקים
- `NavigateToRegisterCommand`
- ולידציה: שדות ריקים → ErrorMessage + LoginCommand.CanExecute = false

**RegisterViewModel.cs:**
- שדות: `Username`, `Email`, `Password`, `ConfirmPassword`
- שגיאות נפרדות: `UsernameError`, `EmailError`, `PasswordError`, `ConfirmPasswordError`
- `RegisterCommand` — כבוי עד שכל ולידציה עוברת
- ולידציה בזמן אמת (UpdateSourceTrigger=PropertyChanged)

**DashboardViewModel.cs:**
- `WelcomeMessage` — "בוקר טוב [שם]" / "צהריים טובים [שם]" / "ערב טוב [שם]"
- `NavItems` — `ObservableCollection<NavItem>`, שונה לפי Role
- `CurrentUser` — שם המשתמש המחובר
- `IsDarkMode` + `ToggleThemeCommand`
- `LogoutCommand`

**AdminViewModel.cs:**
- `Users` — `ObservableCollection<User>` מה-DB
- `FilteredUsers` — מסוננת לפי `SearchText` + `SelectedRole`
- `SearchText` (TwoWay) — מסנן בזמן אמת
- `SelectedRole` (TwoWay) — Dropdown סינון
- `AddUserCommand`, `EditUserCommand`, `DeleteUserCommand`
- Dialog אישור לפני מחיקה

### 0.8 Converters — ממש את כולם:

```csharp
// BoolToVisibilityConverter: true → Visible, false → Collapsed
// InverseBoolToVisibilityConverter: true → Collapsed, false → Visible
// StatusToColorConverter: "active" → Green (#00B894), "warning" → Orange (#FDCB6E), "expired"/"error" → Red (#D63031), default → Gray
// RoleToIconConverter: "Admin" → "👑", "User" → "👤", "Guest" → "👁️"
// DateToDaysRemainingConverter: days < 0 → "⛔ פג תוקף!", 0 → "⚠️ היום!", 1 → "⚠️ מחר", ≤7 → "🟡 נותרו X ימים", else → "✅ נותרו X ימים"
```

### 0.9 XAML — כללים קריטיים:
- **כל Margin/Padding חייב להיות כפולה של 8** (4/8/16/24/32)
- **כל צבע חייב להשתמש ב-`DynamicResource`** (לא StaticResource)
- **אין לוגיקה ב-Code Behind** — רק `DataContext = new ViewModel()`
- כל Button חייב `Command="{Binding ...Command}"` (לא `Click`)
- כל רשימה חייבת `ObservableCollection<T>`

**MainWindow.xaml — DockPanel מלא:**
- Header: לוגו + שם משתמש + כפתור Dark Mode
- Sidebar (200px): NavItems דינמי לפי תפקיד
- Footer: גרסה + תאריך
- Content: `ContentControl Content="{Binding CurrentView}"`

**Colors.xaml:**
```xml
PrimaryColor: #2D3436
AccentColor: #0984E3
SuccessColor: #00B894
WarningColor: #FDCB6E
ErrorColor: #D63031
```

**DarkTheme.xaml:** AppBackground=#1E1E1E, CardBackground=#2D2D2D, PrimaryText=#DFE6E9

**LightTheme.xaml:** AppBackground=#F5F6F7, CardBackground=#FFFFFF, PrimaryText=#2D3436

### 0.10 schema.sql:
```sql
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,
    Email TEXT NOT NULL,
    PasswordHash TEXT NOT NULL,
    Role TEXT NOT NULL DEFAULT 'User',
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS InventoryItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Category TEXT NOT NULL,
    Price REAL NOT NULL DEFAULT 0,
    Quantity INTEGER NOT NULL DEFAULT 0,
    Status TEXT NOT NULL DEFAULT 'active',
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- Seed: Admin ברירת מחדל
INSERT OR IGNORE INTO Users (Username, Email, PasswordHash, Role)
VALUES ('admin', 'admin@demo.com', '$2a$11$PLACEHOLDER_HASH', 'Admin');
```

---

## Unit Tests — כתוב לכל רכיב

### WpfMaster.Tests — מבנה:
```
WpfMaster.Tests/
├── Models/
│   └── UserTests.cs
├── ViewModels/
│   ├── BaseViewModelTests.cs
│   ├── LoginViewModelTests.cs
│   ├── RegisterViewModelTests.cs
│   ├── DashboardViewModelTests.cs
│   └── AdminViewModelTests.cs
├── Services/
│   ├── DatabaseServiceTests.cs
│   └── AuthServiceTests.cs
├── Converters/
│   ├── BoolToVisibilityConverterTests.cs
│   ├── StatusToColorConverterTests.cs
│   ├── RoleToIconConverterTests.cs
│   └── DateToDaysRemainingConverterTests.cs
└── Helpers/
    └── RelayCommandTests.cs
```

### דרישות ל-Tests:

**RelayCommandTests:**
- `Execute_CallsExecuteAction` — הפעלת Execute קוראת ל-Action
- `CanExecute_ReturnsTrueByDefault` — CanExecute מחזיר true כברירת מחדל
- `CanExecute_UsesProvidedFunction` — CanExecute משתמש בפונקציה שנמסרה
- `RaiseCanExecuteChanged_FiresEvent` — RaiseCanExecuteChanged מפעיל אירוע

**BaseViewModelTests:**
- `SetProperty_SetsValue` — SetProperty מגדיר ערך
- `SetProperty_RaisesPropertyChanged` — SetProperty מפעיל PropertyChanged
- `SetProperty_ReturnsFalse_WhenValueUnchanged` — לא מפעיל אירוע בלי שינוי

**LoginViewModelTests:**
- `LoginCommand_Disabled_WhenFieldsEmpty`
- `LoginCommand_Enabled_WhenBothFieldsFilled`
- `Login_SetsErrorMessage_WhenCredentialsInvalid`

**RegisterViewModelTests:**
- `RegisterCommand_Disabled_WhenAnyFieldInvalid`
- `UsernameError_Set_WhenTooShort`
- `EmailError_Set_WhenInvalidFormat`
- `PasswordError_Set_WhenTooWeak`
- `ConfirmPasswordError_Set_WhenDoesntMatch`
- `RegisterCommand_Enabled_WhenAllFieldsValid`

**AuthServiceTests (עם SQLite in-memory):**
- `Register_Succeeds_WithValidData`
- `Register_Fails_WhenUsernameExists`
- `Login_Succeeds_WithCorrectCredentials`
- `Login_Fails_WithWrongPassword`
- `Login_ReturnsNull_WhenUserNotFound`
- `HashPassword_ReturnsDifferentHash_ForSamePassword` (BCrypt — salt)
- `VerifyPassword_ReturnsTrue_WithCorrectPassword`

**DatabaseServiceTests (SQLite in-memory או temp file):**
- `AddUser_InsertsUserIntoDatabase`
- `GetAllUsers_ReturnsAllUsers`
- `DeleteUser_RemovesFromDatabase`
- `UpdateUser_ChangesUserData`
- `SearchUsers_FiltersByUsername`
- `AddItem_InsertsItemIntoDatabase`
- `GetAllItems_ReturnsAllItems`

**Converters Tests:**
- לכל Converter: בדוק את כל המקרים האפשריים
- BoolToVisibility: true→Visible, false→Collapsed, null→Collapsed
- StatusToColor: "active"→ירוק, "warning"→כתום, "expired"→אדום, ""→אפור
- RoleToIcon: "Admin"→"👑", "User"→"👤", "Guest"→"👁️", unknown→"👤"
- DateToDaysRemaining: -1→"⛔ פג תוקף!", 0→"⚠️ היום!", 1→"⚠️ מחר", 5→"🟡 נותרו 5 ימים", 30→"✅ נותרו 30 ימים"

---

## כללי ביצוע — קרא בקפידה

### סדר הביצוע:
1. קרא תמיד את הקובץ לפני עריכה
2. בצע כל משימה, הרץ Tests, ורק אז עדכן את `work_plan.md`
3. עדכן `[ ]` → `[x]` **מיד** אחרי כל משימה שהושלמה ועברה Tests
4. אל תדלג על שלבים — הסדר קריטי

### אחרי כל שלב גדול, הרץ:
```powershell
dotnet build SRC/Demo/WpfMaster.Demo/WpfMaster.Demo.csproj
dotnet test SRC/Tests/WpfMaster.Tests/WpfMaster.Tests.csproj --verbosity normal
```

### כשיש שגיאות:
- קרא את הפלט המלא
- תקן את הקוד
- הרץ מחדש — אל תמשיך עם Tests כושלים

### כללי קוד:
- שמות בעברית ב-XAML (placeholder, כותרות) — קוד C# באנגלית
- XML Comments על כל public method ב-Services
- אין Magic Strings — השתמש בקבועים
- אין SQL Concatenation — תמיד Parameters
- אין לוגיקה ב-Code Behind

### עדכון work_plan.md:
```markdown
<!-- שנה מ: -->
| 0.1.1 | יצירת פרויקט ... | 0.5h | ⭐ | [ ] |
<!-- ל: -->
| 0.1.1 | יצירת פרויקט ... | 0.5h | ⭐ | [x] |
```

גם עדכן את הגדרת סיום שלב (`### ✅ הגדרת סיום שלב 0`) — כשכל משימות השלב עוברות Tests.

---

## הגדרת "הושלם" לכל שלב

### שלב 0 הושלם כש:
- [ ] `dotnet build` עובר ללא שגיאות
- [ ] `dotnet test` עובר — 100% Tests ירוקים
- [ ] כל 6 המסכים מציגים ללא crash
- [ ] Login → Dashboard → Admin → DataView → Logout — זרימה עובדת
- [ ] Dark Mode מתחלף בלחיצה
- [ ] CRUD מלא — הוסף/ערוך/מחק שומרים ל-SQLite ומתעדכנים ב-UI
- [ ] 5 Converters בשימוש ב-XAML
- [ ] אין לוגיקה ב-Code Behind (רק DataContext)

---

## התחל עכשיו — בסדר הזה:

1. קרא את `work_plan.md` וזהה מה `[ ]` (לא התחיל)
2. התחל ממשימה `0.1.1` — צור את הפרויקטים
3. עדכן `work_plan.md` ל-`[/]` עבור `0.1.1` לפני שאתה מתחיל
4. ממש, בדוק, עדכן `[x]` — המשך ברצף
5. אל תעצור עד שכל `✅ הגדרת סיום שלב 0` מסומן
