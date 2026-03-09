# תוכנית עבודה — WPF Masterclass
### מסמך מעקב התקדמות מלא | עודכן: מרץ 2026

---

> **איך להשתמש במסמך זה:**
> - `[ ]` = לא התחיל | `[/]` = בתהליך | `[x]` = הושלם
> - כל שלב כולל: מטרה, משימות, זמן מוערך, רמת קושי, תלויות, והגדרת סיום
> - **קרא מלמעלה למטה — הסדר הוא קריטי**

---

## 🗺️ מפת השלבים — מבט-על

```
שלב 0 ──→ שלב 1 ──→ שלב 2 ──→ שלב 3 ──→ שלב 4
 Demo ✅    תיקוני    חיבור     תוכן       Scaffold ✅
 App        תשתית     הצינור    פדגוגי     תלמיד
           (Backend)  (F↔B)    (Units)    YourApp.Wpf
              ↓
           שלב 5 ──→ שלב 6 ──→ שלב 7 ──→ שלב 8
           סימולטורים Teacher   Glossary   הפצה
                      Dashboard  ContextMenu  ClickOnce
```

---

## ⚡ שלב 0 — אפליקציית ההדגמה המלאה `WpfMaster.Demo` ✅ הושלם!
### 🎯 מטרה: בניית פרויקט WPF עצמאי ועובד שהלומדה כולה מסתמכת עליו

> **למה זה ראשון ולמה זה קריטי:**
> כל שיעור HTML, כל Simulator, כל TODO בפרויקט התלמיד — מתייחסים לקוד של
> האפליקציה הזו. בלעדיה, השיעורים תלויים באוויר. זהו ה-"מודל" שממנו
> הלומדה שואבת דוגמאות חיות, והתלמיד מקבל ממנו השראה.

> **תלויות:** אין — זהו הבסיס לכל השאר.

---

### 0.1 הקמת הפרויקט
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 0.1.1 | יצירת פרויקט `WpfMaster.Demo` (WPF .NET 9) תחת `SRC/` | 0.5h | ⭐ | [x] |
| 0.1.2 | הוספה ל-Solution חדש `WpfMaster.sln` הכולל את שלושת הפרויקטים (App + Demo + Tests) | 0.5h | ⭐ | [x] |
| 0.1.3 | הגדרת מבנה תיקיות MVVM | 0.5h | ⭐ | [x] |
| 0.1.4 | הוספת NuGet: `Microsoft.Data.Sqlite`, `BCrypt.Net-Next` | 0.5h | ⭐ | [x] |

### 0.2 UI/UX — מסכים ועיצוב
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 0.2.1 | `Assets/Styles/Colors.xaml` — הגדרת פלטת צבעים (`PrimaryBrush`, `AccentBrush`, `SuccessBrush`, `ErrorBrush`) | 1h | ⭐ | [x] |
| 0.2.2 | `Assets/Styles/DarkTheme.xaml` + `LightTheme.xaml` — שני ערכות נושא | 1h | ⭐⭐ | [x] |
| 0.2.3 | `Assets/Styles/AppStyles.xaml` — `PrimaryButton`, `NavButton`, `TextBoxStyle` גלובליים | 1h | ⭐⭐ | [x] |
| 0.2.4 | `MainWindow.xaml` — שלד DockPanel (Header + Sidebar + Content + Footer) | 1h | ⭐⭐ | [x] |
| 0.2.5 | `Views/MainPage.xaml` — דף פתיחה עם לוגו + "כניסה" / "הרשמה" | 1h | ⭐ | [x] |
| 0.2.6 | `Views/LoginView.xaml` — כניסה עם ולידציה + אייקון עין | 1.5h | ⭐⭐ | [x] |
| 0.2.7 | `Views/RegisterView.xaml` — הרשמה עם ולידציה RT + אישור סיסמה כפולה | 1.5h | ⭐⭐ | [x] |
| 0.2.8 | `Views/Dashboard.xaml` — ברכה דינמית לפי שעה + Sidebar דינמי לפי תפקיד | 1.5h | ⭐⭐ | [x] |
| 0.2.9 | `Views/AdminDashboard.xaml` — DataGrid משתמשים + CRUD + חיפוש | 2h | ⭐⭐⭐ | [x] |
| 0.2.10 | `Views/DataView.xaml` — דף נתונים ייעודי לדוגמה (למשל: ניהול מלאי) עם DataGrid + CRUD | 2h | ⭐⭐⭐ | [x] |
| 0.2.11 | `Views/BindingDemoView.xaml` — דף ייעודי לדמו Data Binding עם 4 מצבים אינטראקטיביים, תיאורים דינמיים, snippet קוד, וטבלת השוואה | 2h | ⭐⭐⭐ | [x] |

### 0.3 MVVM — ViewModel לכל מסך
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 0.3.1 | `ViewModels/BaseViewModel.cs` — `INotifyPropertyChanged` + `SetProperty` | 0.5h | ⭐ | [x] |
| 0.3.2 | `Helpers/RelayCommand.cs` — `ICommand` + `CanExecute` | 0.5h | ⭐ | [x] |
| 0.3.3 | `ViewModels/LoginViewModel.cs` — לוגיקת כניסה + ולידציה + RelayCommand | 1.5h | ⭐⭐ | [x] |
| 0.3.4 | `ViewModels/RegisterViewModel.cs` — ולידציה RT לכל שדה + Disabled כפתור + PasswordStrength (0-3) + PasswordsMatch + HasXxxError properties | 1.5h | ⭐⭐ | [x] |
| 0.3.5 | `ViewModels/DashboardViewModel.cs` — ברכה לפי שעה + ObservableCollection לתפריט | 1h | ⭐⭐ | [x] |
| 0.3.6 | `ViewModels/AdminViewModel.cs` — CRUD מלא + חיפוש + סינון לפי תפקיד | 2h | ⭐⭐⭐ | [x] |
| 0.3.7 | `Services/NavigationService.cs` — ניווט בין מסכים ללא Code Behind | 1h | ⭐⭐ | [x] |
| 0.3.8 | `Services/AuthService.cs` — כניסה, הרשמה, בדיקת תפקיד | 1h | ⭐⭐ | [x] |
| 0.3.9 | `DashboardView` — קלפים פעילים: נתונים חיים מה-DB, ניווט בלחיצה, דמו TwoWay/OneWay/OneTime | 1h | ⭐⭐ | [x] |
| 0.3.10 | `ViewModels/BindingDemoViewModel.cs` — SelectedMode, ShowXxx (bool), ModeDescription, ModeCode, commands לבחירת מצב | 1h | ⭐⭐ | [x] |

### 0.4 מסד נתונים SQLite + ADO.NET
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 0.4.1 | `Assets/schema.sql` — יצירת טבלאות `Users`, `Roles` + טבלה ייעודית לדוגמה | 1h | ⭐⭐ | [x] |
| 0.4.2 | `Services/DatabaseService.cs` — Connected Mode: `AddUser`, `UpdateUser`, `DeleteUser` | 1.5h | ⭐⭐ | [x] |
| 0.4.3 | `Services/DatabaseService.cs` — Disconnected Mode: `GetAllUsers`, `SearchUsers` | 1h | ⭐⭐ | [x] |
| 0.4.4 | אתחול DB בהפעלה ראשונה + יצירת Admin ברירת מחדל | 0.5h | ⭐ | [x] |

### 0.5 IValueConverter — לפחות 5 Converters
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 0.5.1 | `BoolToVisibilityConverter` — הסתרת הודעות שגיאה | 0.5h | ⭐ | [x] |
| 0.5.2 | `StatusToColorConverter` — צבע לפי סטטוס (active/warning/error) | 0.5h | ⭐⭐ | [x] |
| 0.5.3 | `RoleToIconConverter` — אייקון לפי תפקיד (👤 / 👑 / 👁️) | 0.5h | ⭐⭐ | [x] |
| 0.5.4 | `DateToDaysRemainingConverter` — "נותרו X ימים" / "פג תוקף" | 0.5h | ⭐⭐ | [x] |
| 0.5.5 | `InverseBoolToVisibilityConverter` — הפוך | 0.25h | ⭐ | [x] |
| 0.5.6 | חיבור כל ה-Converters ל-`App.xaml` ושימוש בהם ב-XAML | 0.5h | ⭐ | [x] |

### 0.6 תכונות מתקדמות
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 0.6.1 | Dark/Light Mode — `ToggleTheme()` עם DynamicResource | 1h | ⭐⭐ | [x] |
| 0.6.2 | ולידציה ויזואלית — גבול אדום + הודעה מתחת לשדה | 1h | ⭐⭐ | [x] |
| 0.6.3 | Dialog אישור מחיקה — "האם אתה בטוח?" לפני DELETE | 0.5h | ⭐ | [x] |
| 0.6.4 | Sidebar דינמי — Admin רואה פריטים נוספים | 0.5h | ⭐⭐ | [x] |

**⏱️ סה"כ שעות משוערות: 32 שעות | ✅ הושלם: 01/03/2026**

### ✅ הגדרת סיום שלב 0
- [x] כל 6 המסכים עובדים ומחוברים
- [x] Login → Dashboard → Admin → Data → Logout — זרימה מלאה
- [x] Dark Mode עובד בלחיצה
- [x] CRUD מלא ב-SQLite
- [x] לפחות 5 Converters בשימוש (5 ממומשים)
- [x] אין לוגיקה ב-Code Behind
- [x] **64/64 Unit Tests עוברים (RelayCommand + BaseViewModel + AuthService + DatabaseService + LoginViewModel + RegisterViewModel + Converters)** (רק ViewModel)
- [x] קלפי דשבורד פעילים: נתונים חיים מה-DB + ניווט בלחיצה + דמו TwoWay/OneWay/OneTime Binding
- [x] דף ייעודי לדמו Data Binding עם 4 מצבים אינטראקטיביים + Sidebar item
- [x] RegisterView משופר: ולידציה ויזואלית מלאה + אינדיקטור חוזק סיסמה + גבול אדום/ירוק

---

## 🔧 שלב 1 — תיקוני תשתית Backend (Production Readiness)
### 🎯 מטרה: גרום לשרת לעבוד על מחשב תלמיד — לא רק localhost

> **תלויות:** ניתן לבצע במקביל לשלב 0

---

### 1.1 הגדרות שרת
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 1.1.1 | העברת `BaseUrl` מ-hardcoded `localhost:5261` ל-`appsettings.json` | 0.5h | ⭐ | [ ] |
| 1.1.2 | הוספת קובץ `appsettings.Production.json` עם URL השרת החי | 0.5h | ⭐ | [ ] |
| 1.1.3 | יצירת `.sln` Solution File הכולל `WpfMaster.Api` + `WpfMaster.App` + `WpfMaster.Demo` + `WpfMaster.Tests` | 0.5h | ⭐ | [ ] |
| 1.1.4 | מחיקת `WeatherForecastController.cs` + `WeatherForecast.cs` (scaffold מיותר) | 0.25h | ⭐ | [ ] |
| 1.1.5 | הוספת `[Authorize]` attribute למסלולים הרגישים ב-LearningController | 0.5h | ⭐⭐ | [ ] |

### 1.2 העלאה ל-Production
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 1.2.1 | יצירת חשבון ב-[Render.com](https://render.com) + הגדרת שירות Web Service חדש מ-GitHub | 1h | ⭐⭐ | [ ] |
| 1.2.2 | הגדרת Environment Variables ב-Render: `SUPABASE_URL`, `SUPABASE_KEY`, `JWT_SECRET` | 0.5h | ⭐ | [ ] |
| 1.2.3 | הוספת `health check` endpoint (`GET /api/health`) לאתחול השרת הרדום | 0.5h | ⭐ | [ ] |
| 1.2.4 | בדיקת כל ה-Endpoints ב-Production דרך Swagger (`/swagger`) | 1h | ⭐⭐ | [ ] |
| 1.2.5 | עדכון `ApiService.cs` ב-WpfMaster.App + WpfMaster.Demo ל-URL הייצור | 0.5h | ⭐ | [ ] |

**⏱️ סה"כ שעות משוערות: 6 שעות**

### ✅ הגדרת סיום שלב 1
- [ ] `POST https://wpfmaster.onrender.com/api/auth/login` מחזיר תשובה
- [ ] אפליקציה על מחשב תלמיד מתחברת לשרת
- [ ] `.sln` נפתח ומקמפל ללא שגיאות

---

## 🔗 שלב 2 — חיבור הצינור `Frontend ↔ Backend`
### 🎯 מטרה: מה שבנינו ב-Demo ובלומדה — יתחבר לשרת האמיתי

> **תלויות:** שלב 1 חייב להיות שלם

---

### 2.1 חיבור WpfMaster.Tutor (הלומדה) לשרת
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 2.1.1 | עדכון `ApiService.cs` — קריאה ל-`UpdateProgressAsync(userId, lessonId, status)` בכל מעבר שיעור | 1h | ⭐⭐ | [ ] |
| 2.1.2 | שמירת `UserId` ב-`CurrentUser` אחרי Login מוצלח | 0.5h | ⭐ | [ ] |
| 2.1.3 | חיבור `dashboard.html` כדף הבית שנטען ב-WebView2 לאחר Login | 0.5h | ⭐ | [ ] |
| 2.1.4 | `bridge.js` — וידוא שפונקציות `window.postMessage` עובדות (שיעור → WPF) | 1h | ⭐⭐⭐ | [ ] |
| 2.1.5 | הוספת `UpdateProgressCommand` ב-MainViewModel — נקרא בכל `SelectLesson` | 1h | ⭐⭐ | [ ] |

### 2.2 Seed נתונים לסופרבייס
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 2.2.1 | הרצת `GET /api/learning/seed-unit1` + `seed-unit2` ב-Production | 0.5h | ⭐ | [ ] |
| 2.2.2 | כתיבת `seed-unit3` עד `seed-unit7` ב-LearningController | 1h | ⭐⭐ | [ ] |
| 2.2.3 | וידוא שטבלת `Lessons` ב-Supabase מכילה את כל ה-Paths הנכונים | 0.5h | ⭐ | [ ] |

**⏱️ סה"כ שעות משוערות: 6 שעות**

### ✅ הגדרת סיום שלב 2
- [ ] Login → שיעורים נטענים מ-Supabase (לא Fallback)
- [ ] מעבר שיעור → נשמר ב-`StudentProgress` בסופרבייס
- [ ] `dashboard.html` נטען כדף הבית אחרי Login

---

## 📚 שלב 3 — תוכן פדגוגי: שיעורי Units 2–7
### 🎯 מטרה: כל פרק בסילבוס הופך לשיעורי HTML מלאים בלומדה

> **תלויות:** שלב 0 חייב להיות שלם (כי השיעורים מציגים קוד מ-Demo)
> **מבנה כל שיעור HTML (חובה):** מטרה → למה → הסבר → קוד מה-Demo → תרגיל → קישורי MS Docs

---

### 3.1 פרק 2 — Layout & Design
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 3.1.1 | `lesson2_2.html` — StackPanel + WrapPanel עם קוד מה-Demo | 2h | ⭐⭐ | [ ] |
| 3.1.2 | `lesson2_3.html` — DockPanel עם קוד ה-`MainWindow.xaml` מה-Demo | 2h | ⭐⭐ | [ ] |
| 3.1.3 | `lesson2_4.html` — Margin/Padding/Alignment עם כלל ה-8 | 1.5h | ⭐ | [ ] |
| 3.1.4 | הוספת כל השיעורים לסופרבייס דרך `seed-unit2` מעודכן | 0.5h | ⭐ | [ ] |

### 3.2 פרק 3 — Styles & Resources
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 3.2.1 | `lesson3_1.html` — StaticResource לעומת DynamicResource עם דוגמה מה-Demo | 2h | ⭐⭐ | [ ] |
| 3.2.2 | `lesson3_2.html` — Styles גלובליים + ControlTemplate | 2h | ⭐⭐ | [ ] |
| 3.2.3 | `lesson3_3.html` — Dark/Light Mode + ResourceDictionary | 2h | ⭐⭐ | [ ] |
| 3.2.4 | `lesson3_4.html` — פונטים + אייקונים (Google Fonts + FontAwesome) | 1.5h | ⭐ | [ ] |

### 3.3 פרק 4 — Data Binding
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 3.3.1 | `lesson4_1.html` — כיווני Binding (TwoWay/OneWay/OneTime/OneWayToSource) | 2h | ⭐⭐ | [ ] |
| 3.3.2 | `lesson4_2.html` — INotifyPropertyChanged + BaseViewModel מה-Demo | 2h | ⭐⭐⭐ | [ ] |
| 3.3.3 | `lesson4_3.html` — IValueConverter — 3 דוגמאות מה-Demo | 2h | ⭐⭐⭐ | [ ] |
| 3.3.4 | `lesson4_4.html` — ObservableCollection + DataGrid | 1.5h | ⭐⭐ | [ ] |

### 3.4 פרק 5 — MVVM
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 3.4.1 | `lesson5_1.html` — מבנה MVVM: Model/View/ViewModel — הסבר ויזואלי | 2h | ⭐⭐ | [ ] |
| 3.4.2 | `lesson5_2.html` — ICommand + RelayCommand מה-Demo | 2h | ⭐⭐⭐ | [ ] |
| 3.4.3 | `lesson5_3.html` — NavigationService — קוד מה-Demo | 2h | ⭐⭐⭐ | [ ] |
| 3.4.4 | `lesson5_4.html` — ולידציה מתקדמת + כפתור Disabled | 1.5h | ⭐⭐ | [ ] |

### 3.5 פרק 6 — Data & SQLite
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 3.5.1 | `lesson6_1.html` — SQLite: מה זה, למה, schema.sql מה-Demo | 2h | ⭐⭐ | [ ] |
| 3.5.2 | `lesson6_2.html` — Connected Mode: AddUser, DeleteUser מה-Demo | 2h | ⭐⭐⭐ | [ ] |
| 3.5.3 | `lesson6_3.html` — Disconnected Mode: GetAllUsers, חיפוש | 2h | ⭐⭐⭐ | [ ] |
| 3.5.4 | `lesson6_4.html` — CRUD מלא ב-AdminDashboard | 2h | ⭐⭐⭐ | [ ] |

### 3.6 פרק 7 — הרשאות, Auth ואבטחה
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 3.6.1 | `lesson7_1.html` — 3 רמות הרשאה: Guest/User/Admin | 1.5h | ⭐⭐ | [ ] |
| 3.6.2 | `lesson7_2.html` — BCrypt + Hashing — למה לא לשמור סיסמה בטקסט | 1.5h | ⭐⭐ | [ ] |
| 3.6.3 | `lesson7_3.html` — קוד נקי: Clean Code + XML Comments + Exception Handling | 1.5h | ⭐⭐ | [ ] |

**⏱️ סה"כ שעות משוערות: 45 שעות**

### ✅ הגדרת סיום שלב 3
- [ ] כל 22 קבצי HTML קיימים ב-`wwwroot/lessons/`
- [ ] כל שיעור מכיל: מטרה, קוד, תרגיל, קישורי MS Docs
- [ ] כל השיעורים נטענים ב-WebView2 ללא שגיאות
- [ ] כל הקוד בשיעורים לקוח ממה שקיים ב-`WpfMaster.Demo`

---

## 🎓 שלב 4 — Scaffold לתלמיד `YourApp.Wpf` ✅ הושלם!
### 🎯 מטרה: פרויקט WPF מוכן שהתלמיד מקבל כנקודת פתיחה — עם TODO בכל מקום

> **תלויות:** שלב 0 חייב להיות שלם (Scaffold = Demo עם TODO במקום קוד)
> **הושלם:** 01/03/2026 — נוצר ב-SRC/Scaffold/YourApp.Wpf עם setup.ps1 לשינוי שם דינמי

---

### 4.1 בניית ה-Scaffold
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 4.1.1 | יצירת `YourApp.Wpf` — פרויקט Scaffold חדש (לא העתקה — נבנה מאפס) | 0.5h | ⭐ | [x] |
| 4.1.2 | ViewModels עם לוגיקה חלקית + `// TODO Unit X` מפורטים בכל מתודה (Login/Register/Data/Admin) | 2h | ⭐⭐ | [x] |
| 4.1.3 | Views עם שלד XAML + TODO comments לכל Binding וסגנון חסר | 1.5h | ⭐⭐ | [x] |
| 4.1.4 | `README.md` — 20 רעיונות לפרויקט + סדר TODOs לפי Units + כללי זהב | 1h | ⭐ | [x] |
| 4.1.5 | `schema.sql` + `DatabaseService.cs` — Users מוכן, YourTable → TODO | 0.5h | ⭐ | [x] |
| 4.1.6 | `setup.ps1` — סקריפט שינוי שם namespace + csproj + sln דינמי לפי שם פרויקט התלמיד | 0.5h | ⭐ | [x] |

### 4.2 תרגילי Unit (בתוך הקוד)
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 4.2.1 | TODO Unit 1 — MainWindow DockPanel, כותרת, Footer, DashboardView קלפים | 1h | ⭐⭐ | [x] |
| 4.2.2 | TODO Unit 2 — Binding לכל שדות Login/Register/Data + placeholder + DataTrigger ולידציה | 1h | ⭐⭐ | [x] |
| 4.2.3 | TODO Unit 3 — אתחול Commands עם CanExecute, DataTemplate ב-MainWindow | 1h | ⭐⭐ | [x] |
| 4.2.4 | TODO Unit 4 — AddItem/UpdateItem/DeleteItem/GetAllItems/SearchItems + DoLogin/DoRegister | 1h | ⭐⭐ | [x] |
| 4.2.5 | TODO Unit 5 — YourConverter.cs ריק עם דוגמאות מוכנות בהערות, רישום ב-App.xaml | 0.5h | ⭐⭐ | [x] |

**⏱️ סה"כ שעות: ~8 שעות | ✅ הושלם: 01/03/2026**

### ✅ הגדרת סיום שלב 4
- [x] תלמיד יכול לפתוח את `YourApp.Wpf` ב-Visual Studio ולקמפל ללא שגיאות (Build succeeded)
- [x] כל TODO ברור ומקושר לשיעור המתאים (Unit 1-5 + ראה שיעור X.Y)
- [x] `README.md` מסביר מה לעשות + 20 רעיונות לפרויקט + סדר TODO לפי Units
- [ ] הפרויקט יועלה כ-GitHub Template Repository (ממתין להעלאה)

---

## 🎮 שלב 5 — סימולטורים אינטראקטיביים
### 🎯 מטרה: הדגמות חיות בתוך הלומדה — המשתמש משנה פרמטר ורואה תוצאה מיד

> **תלויות:** שלב 0 + שלב 3

---

| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 5.1 | שיפור `layout_sandbox.html` — DockPanel/Grid/StackPanel אינטראקטיבי (כבר קיים, צריך שיפור) | 3h | ⭐⭐⭐ | [/] |
| 5.2 | `binding_simulator.html` — ויזואליזציה של זרימת נתונים TwoWay/OneWay | 4h | ⭐⭐⭐ | [ ] |
| 5.3 | `converter_simulator.html` — הכנסת ערך → רואים מה ה-Converter מחזיר | 3h | ⭐⭐⭐ | [ ] |
| 5.4 | `validation_simulator.html` — שדות עם ולידציה + כפתור Disabled | 2h | ⭐⭐ | [ ] |
| 5.5 | חיבור כל הסימולטורים לניווט הלומדה (הוספה ל-Seed) | 1h | ⭐ | [ ] |

**⏱️ סה"כ שעות משוערות: 13 שעות**

### ✅ הגדרת סיום שלב 5
- [ ] 4 סימולטורים פעילים ומנגישים מהלומדה
- [ ] כל סימולטור קשור לשיעור המתאים

---

## 👩‍🏫 שלב 6 — Teacher Dashboard
### 🎯 מטרה: מורה רואה מי התקדם, מי תקוע, מי צריך עזרה

> **תלויות:** שלב 2 (מעקב התקדמות חייב לעבוד)

---

| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 6.1 | `GET /api/teacher/class-progress` — Endpoint המחזיר התקדמות כיתה | 2h | ⭐⭐⭐ | [ ] |
| 6.2 | `GET /api/teacher/struggling-students` — תלמידים שתקועים על אותו שיעור > 30 דקות | 2h | ⭐⭐⭐ | [ ] |
| 6.3 | `teacher_dashboard.html` — ממשק מורה עם DataTable + Progress Bars | 4h | ⭐⭐⭐ | [ ] |
| 6.4 | הוספת כניסת "מורה" ב-Tutor App — גישה לדשבורד המורה | 1h | ⭐⭐ | [ ] |
| 6.5 | `POST /api/teacher/send-message` — שליחת הערה לתלמיד (ב-DB) | 1h | ⭐⭐ | [ ] |

**⏱️ סה"כ שעות משוערות: 10 שעות**

### ✅ הגדרת סיום שלב 6
- [ ] מורה נכנס → רואה רשימת כיתה עם אחוזי השלמה
- [ ] מזוהים תלמידים שלא פתחו את הלומדה 3 ימים
- [ ] מורה יכול לשלוח הערה לתלמיד

---

## 📖 שלב 7 — Glossary מורחב + Context Menu
### 🎯 מטרה: לחיצה ימנית על מילת מפתח פותחת הסבר מהיר

> **תלויות:** שלב 3

---

| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 7.1 | הרחבת `GlossaryItems` מ-5 ל-40+ ערכים (כל מושגי הסילבוס) | 2h | ⭐ | [ ] |
| 7.2 | `bridge.js` — זיהוי לחיצה ימנית על `<span class="term">` ב-HTML | 2h | ⭐⭐⭐ | [ ] |
| 7.3 | Mini-Popup ב-WPF — חלונית קטנה עם הגדרה + כפתור "עבור לשיעור" | 3h | ⭐⭐⭐ | [ ] |
| 7.4 | Deep Linking — כל מונח בגלוסרי מקשר לשיעור + סימולטור | 1h | ⭐⭐ | [ ] |
| 7.5 | סימון כל המונחים הרלוונטיים בשיעורי HTML עם `<span class="term">` | 3h | ⭐⭐ | [ ] |

**⏱️ סה"כ שעות משוערות: 11 שעות**

---

## 🚀 שלב 8 — הפצה (Deployment & Distribution)
### 🎯 מטרה: תלמיד מקבל קישור → מוריד → מתקין → נרשם → מתחיל ללמוד

> **תלויות:** כל שלבי הקריטיים (0, 1, 2, 3, 4) חייבים להיות שלמים

---

### 8.1 ClickOnce
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 8.1.1 | הגדרת Publish Profile ב-Visual Studio עבור ClickOnce | 1h | ⭐⭐ | [ ] |
| 8.1.2 | הגדרת Update URL — `https://[github-pages-url]/publish/` | 0.5h | ⭐ | [ ] |
| 8.1.3 | יצירת Certificate עצמאי (Self-Signed) לחתימת האפליקציה | 1h | ⭐⭐ | [ ] |
| 8.1.4 | בדיקת התקנה על מחשב נקי (ללא Visual Studio) | 1h | ⭐⭐ | [ ] |
| 8.1.5 | בדיקת עדכון אוטומטי — שנה גרסה, פרסם מחדש, בדוק שהלקוח מתעדכן | 1h | ⭐⭐ | [ ] |

### 8.2 דף נחיתה
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 8.2.1 | יצירת `gh-pages` branch עם `index.html` פשוט | 1h | ⭐⭐ | [ ] |
| 8.2.2 | כפתור "הורד את סביבת הלמידה" → קישור ל-ClickOnce | 0.5h | ⭐ | [ ] |
| 8.2.3 | הוראות התקנה בעברית (3 שלבים) + צילום מסך | 1h | ⭐ | [ ] |
| 8.2.4 | קישור נפרד ל-GitHub Template Repository של הסקפולד | 0.5h | ⭐ | [ ] |

### 8.3 אבטחה ופרטיות
| # | משימה | זמן | קושי | סטטוס |
|---|--------|-----|------|--------|
| 8.3.1 | וידוא שקוד Backend + Demo ב-Private Repository | 0.5h | ⭐ | [ ] |
| 8.3.2 | וידוא שאין credentials בקוד (`.gitignore`, `appsettings.json` לא ב-git) | 0.5h | ⭐ | [ ] |
| 8.3.3 | רק Scaffold ב-Public Repository | 0.25h | ⭐ | [ ] |

**⏱️ סה"כ שעות משוערות: 9 שעות**

### ✅ הגדרת סיום שלב 8 — המוצר מוכן להפצה
- [ ] תלמיד לוחץ על קישור → מתקין ב-2 דקות
- [ ] נרשם ומחובר לשרת Production
- [ ] שיעורי Unit 1–3 נגישים ועובדים
- [ ] עדכון אוטומטי עובד (גרסה חדשה → מתעדכן בפתיחה)

---

## 📊 טבלת סיכום — כל השלבים

| שלב | שם | תלויות | שעות | השפעה על תלמיד | עדיפות |
|-----|----|--------|------|----------------|--------|
| **0** | 🆕 אפליקציית Demo מלאה | אין | 32h | 🔴 קריטי — בסיס הכל | 1 |
| **1** | 🔧 Production Backend | אין | 6h | 🔴 קריטי — שרת חי | 2 |
| **2** | 🔗 חיבור Frontend↔Backend | 0+1 | 6h | 🔴 קריטי — מעקב עובד | 3 |
| **3** | 📚 תוכן פדגוגי Units 2–7 | 0 | 45h | 🟠 גבוה — הלמידה עצמה | 4 |
| **4** | 🎓 Scaffold לתלמיד ✅ | 0 | 8h | 🔴 קריטי — נקודת התחלה | 5 |
| **5** | 🎮 סימולטורים | 0+3 | 13h | 🟡 בינוני — חווית למידה | 6 |
| **6** | 👩‍🏫 Teacher Dashboard | 2 | 10h | 🟡 בינוני — שליטת מורה | 7 |
| **7** | 📖 Glossary + Context | 3 | 11h | 🟢 נמוך — שיפור UX | 8 |
| **8** | 🚀 הפצה ClickOnce | 0+1+2+3+4 | 9h | 🔴 קריטי — הגעה לתלמיד | 9 |
| | **סה"כ** | | **~143 שעות** | | |

---

## ⚡ מה לעשות ראשון — היום (2–3 שעות)

אלו הם 5 הפעולות שנותנות את המינוף הכי גדול **עכשיו**:

```
פעולה 1 (~30 דקות):
  יצירת Solution File:
  > dotnet new sln -n WpfMaster
  > dotnet sln add SRC/Frontend/WpfMaster.App/WpfMaster.App.csproj
  > dotnet sln add SRC/Backend/WpfMaster.Api.csproj
  → פותח את הכל בלחיצה אחת

פעולה 2 (~15 דקות):
  יצירת פרויקט WpfMaster.Demo:
  > dotnet new wpf -n WpfMaster.Demo -o SRC/Demo/WpfMaster.Demo
  > dotnet sln add SRC/Demo/WpfMaster.Demo/WpfMaster.Demo.csproj
  → הפרויקט קיים, אפשר להתחיל לבנות

פעולה 3 (~20 דקות):
  העברת BaseUrl לקונפיגורציה:
  → פתח ApiService.cs
  → שנה const string BaseUrl = "http://localhost:5261/api/"
  → ל: string BaseUrl = config["ApiSettings:BaseUrl"]
  → הוסף ל-appsettings.json
  → ל-appsettings.Production.json: URL הייצור
  → אפליקציה מוכנה לכל סביבה

פעולה 4 (~30 דקות):
  מחיקת scaffold מיותר:
  → מחק WeatherForecastController.cs
  → מחק WeatherForecast.cs
  → קוד נקי

פעולה 5 (~60 דקות):
  בניית Assets/Styles/Colors.xaml ב-Demo:
  → הגדר PrimaryBrush, AccentBrush, ErrorBrush, SuccessBrush
  → הגדר DarkTheme.xaml + LightTheme.xaml
  → זה הבסיס שממנו כל שאר ה-Demo יבנה
```

---

## 📈 מדדי הצלחה — הפרויקט הושלם כש:

- [ ] תלמיד מוריד, מתקין ומתחיל ללמוד תוך 5 דקות
- [ ] תלמיד פותח את ה-Scaffold ב-VS ומצליח לסיים Unit 1 בלי לשאול שאלות
- [ ] מורה נכנס ל-Dashboard ורואה מי השלים Unit 1 ומי תקוע
- [ ] אפליקציית Demo מציגה את כל הדרישות הטכניות של הפרויקט
- [ ] עדכון שיעור חדש בשרת → תלמיד רואה אותו בלי לעשות כלום

---

*תוכנית עבודה זו עודכנה לאחר ניתוח מלא של הקוד הקיים — מרץ 2026*  `r`n*עדכון אחרון: 01/03/2026 — שלב 0 ✅ + שלב 4 ✅ (Scaffold `YourApp.Wpf` + `setup.ps1`)*
