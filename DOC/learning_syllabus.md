# סילבוס לימודי מלא - מאסטר WPF (Full Curriculum Syllabus)

מסמך זה מפרט את המבנה הפדגוגי המלא של המערכת, מחולק לפרקים (Chapters) ויחידות לימוד (Lessons).

---

## 🏗️ פרק 1: יסודות וסידור ממשק (The Foundation & Layout)
- **1.1 הכרת ה-XAML:** [XAML overview (WPF .NET)](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/xaml/?view=netdesktop-8.0)
- **1.2 מערכת ה-Layout:** [Panels Overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/panels-overview?view=netdesktop-8.0)
- **1.3 סידור מתקדם:** [DockPanel Class](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.dockpanel?view=windowsdesktop-8.0)
  - 🖥️ **סימולטור:** סימולטור ה-Layout האינטראקטיבי.
- **1.4 שוליים ויישור:** [Alignment, Margin, and Padding Overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/alignment-margin-padding-overview?view=netdesktop-8.0)

---

## 🔗 פרק 2: זרימת נתונים (Data Binding Engine)
- **2.1 עקרונות ה-Binding:** [Data Binding Overview (WPF .NET)](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/data/?view=netdesktop-8.0)
- **2.2 מודלים של קישור (Modes):** [Binding.Mode Property](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.binding.mode?view=windowsdesktop-8.0)
  - 🖥️ **סימולטור:** מודל זרימת נתונים חיה (Binding Simulator).
- **2.3 עדכון נתונים:** [INotifyPropertyChanged Interface](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.inotifypropertychanged?view=net-8.0)
- **2.4 המרת נתונים:** [IValueConverter Interface](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.ivalueconverter?view=windowsdesktop-8.0)

---

## 🏛️ פרק 3: ארכיטקטורת MVVM
- **3.1 מבוא ל-MVVM:** [Patterns - WPF Apps with MVVM](https://learn.microsoft.com/en-us/archive/msdn-magazine/2009/february/patterns-wpf-apps-with-the-model-view-viewmodel-design-pattern)
- **3.2 פקודות (Commands):** [Commanding Overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/commanding-overview?view=netdesktop-8.0)
- **3.3 ניהול אוספים:** [ObservableCollection<T> Class](https://learn.microsoft.com/en-us/dotnet/api/system.collections.objectmodel.observablecollection-1?view=net-8.0)
- **3.4 ניווט בין דפים:** [Navigation Overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/app-development/navigation-overview?view=netdesktop-8.0)

---

## 💾 פרק 4: עבודה עם נתונים ושרת (Data & API)
- **4.1 עבודה עם SQLite:** [Microsoft.Data.Sqlite Overview](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/?tabs=netcore-cli)
- **4.2 תקשורת Client-Server:** [Make HTTP requests with HttpClient](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient)
- **4.3 CRUD Lab:** [Entity Framework Core (Optional for Lab)](https://learn.microsoft.com/en-us/ef/core/)

---

## 🛠️ פרק 5: נושאים מתקדמים ודידקטיקה
- **5.1 טיפול בשגיאות:** [Exceptions and Exception Handling](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/exceptions/exception-handling)
- **5.2 בדיקות יחידה:** [Unit testing C# in .NET](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-with-dotnet-test)
- **5.3 משאבים וסגנונות:** [XAML Resources Overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/fundamentals/xaml-resources-define?view=netdesktop-8.0)
- **5.4 דיבגינג ורישום:** [WPF Debugging Tools](https://learn.microsoft.com/en-us/visualstudio/debugger/accessibility-and-ui-tips-and-tricks?view=vs-2022#wpf-debugging-tools)

---

## 🏆 פרויקט סיום: WPF.FinalProject.App
יישום של כל הנלמד באפליקציה אחת הכוללת:
1. ממשק מודרני מבוסס MVVM.
2. תקשורת מול שרת API לבדיקת הודעות.
3. ניהול היסטוריית בדיקות ב-DB מקומי/מרוחק.
4. מערכת התראות בוואצאפ/מייל על זיהוי סיכונים.
