# סילבוס לימודים: WPF Masterclass — מהדורה משולבת

סילבוס זה בנוי בצורה הדרגתית, כאשר כל יחידה מוסיפה נדבך הכרחי בדרך לבניית אפליקציית הפורטפוליו הסופית.
כל פרק כולל: מטרות למידה ברורות, הסבר מושגי, קישורים לתיעוד רשמי של Microsoft, ובמקרים המתאימים — סימולטור אינטראקטיבי.

---

## 📝 פרק 1: היסודות והשפה (The Foundations)

*המטרה: הבנת מנוע ה-WPF, הכרת שפת ה-XAML ועץ הרכיבים.*

- **1.1 מבוא ל-WPF:** למה WPF? DirectX, גרפיקה וקטורית וארכיטקטורת המערכת.
- **1.2 יסודות XAML:** מבנה XML, תגיות, קינונים ומרחבי שמות (Namespaces).
  - 📖 [XAML Overview (WPF .NET)](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/xaml/?view=netdesktop-8.0)
- **1.3 מאפיינים ואירועים (Properties & Events):** שינוי מראה וחיבור ללוגיקה ב-Code Behind.
- **1.4 ניהול עץ הרכיבים (Logical vs Visual Tree):** איך WPF "רואה" את המסך ומדוע זה קריטי לעיצוב ולביצועים.

---

## 📐 פרק 2: עיצוב ופריסת ממשק (Layout & Design)

*המטרה: שליטה מוחלטת בבניית ממשקים מורכבים ותגובתיים.*

- **2.1 פאנלים (Panels):** עבודה עם `StackPanel`, `WrapPanel` ו-`DockPanel`.
  - 📖 [Panels Overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/panels-overview?view=netdesktop-8.0)
  - 📖 [DockPanel Class](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.dockpanel?view=windowsdesktop-8.0)
- **2.2 ה-Grid האימתני:** חלוקה לשורות ועמודות, `GridSpan` ושימוש ב-`Star` vs `Auto`.
- **2.3 ריווחים ומרכוז:** שימוש מקצועי ב-`Margin`, `Padding` ו-`Alignment`.
  - 📖 [Alignment, Margin, and Padding Overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/alignment-margin-padding-overview?view=netdesktop-8.0)
- **2.4 סימולטור לייאאוט חי:** התנסות מעשית בבניית דף "ניהול מלאי".
  - 🖥️ **סימולטור:** סימולטור ה-Layout האינטראקטיבי.

---

## 🎨 פרק 3: סטיילינג ומיתוג (Resources & Styles)

*המטרה: יצירת מראה פרימיום ושמירה על קוד נקי ומסוגנן.*

- **3.1 משאבים (Resources):** שימוש ב-`StaticResource` לעומת `DynamicResource`.
  - 📖 [XAML Resources Overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/fundamentals/xaml-resources-define?view=netdesktop-8.0)
- **3.2 עיצוב גלובלי (Styles):** הורשה של סגנונות ושימוש ב-Implicit Styles.
- **3.3 ערכות נושא (Themes):** מימוש Dark Mode ושימוש ב-Resource Dictionaries.
- **3.4 פונטים ואייקונים:** שילוב פונטים חיצוניים (Google Fonts) ואייקוני FontAwesome.

---

## 🔗 פרק 4: עוצמת הנתונים (Data Binding Engine)

*המטרה: ניתוק מוחלט בין ה-UI למידע — הנושא החשוב ביותר ב-WPF.*

- **4.1 עקרונות ה-Binding:** כיווניות (OneWay, TwoWay, OneTime).
  - 📖 [Data Binding Overview (WPF .NET)](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/data/?view=netdesktop-8.0)
  - 📖 [Binding.Mode Property](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.binding.mode?view=windowsdesktop-8.0)
  - 🖥️ **סימולטור:** מודל זרימת נתונים חיה (Binding Simulator).
- **4.2 עדכון בזמן אמת:** מימוש ממשק `INotifyPropertyChanged`.
  - 📖 [INotifyPropertyChanged Interface](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.inotifypropertychanged?view=net-8.0)
- **4.3 המרת נתונים (Converters):** יצירת `IValueConverter` להצגה חכמה של נתונים.
  - 📖 [IValueConverter Interface](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.ivalueconverter?view=windowsdesktop-8.0)
- **4.4 ניהול אוספים:** עבודה עם `ObservableCollection<T>` לרשימות דינמיות.
  - 📖 [ObservableCollection<T> Class](https://learn.microsoft.com/en-us/dotnet/api/system.collections.objectmodel.observablecollection-1?view=net-8.0)

---

## 🏛️ פרק 5: ארכיטקטורת MVVM

*המטרה: בניית קוד ניתן לתחזוקה, לבדיקה ולהרחבה — עם הפרדה נקייה בין שכבות.*

- **5.1 מבוא ל-MVVM:** היכרות עם Model-View-ViewModel — למה ואיך.
  - 📖 [Patterns - WPF Apps with MVVM](https://learn.microsoft.com/en-us/archive/msdn-magazine/2009/february/patterns-wpf-apps-with-the-model-view-viewmodel-design-pattern)
- **5.2 פקודות (Commands):** הוצאת הלוגיקה מה-Code Behind ל-ViewModel בעזרת `ICommand`.
  - 📖 [Commanding Overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/commanding-overview?view=netdesktop-8.0)
- **5.3 ניווט בין דפים:** ניהול מסכים ומעברים בתוך האפליקציה.
  - 📖 [Navigation Overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/app-development/navigation-overview?view=netdesktop-8.0)
- **5.4 ולידציה מתקדמת:** בדיקת נתונים בטפסים והצגת שגיאות ויזואליות.

---

## 💾 פרק 6: עבודה עם נתונים ושרת (Data & API)

*המטרה: בניית המערכת העסקית השלמה עם נתונים מקומיים ומרוחקים.*

- **6.1 חיבור ל-SQLite:** הקמה ועבודה עם ADO.NET (Connected & Disconnected).
  - 📖 [Microsoft.Data.Sqlite Overview](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/?tabs=netcore-cli)
- **6.2 מסכי CRUD:** בניית ה-Admin Dashboard – הוספה, עריכה ומחיקת רשומות.
  - 📖 [Entity Framework Core — אופציונלי](https://learn.microsoft.com/en-us/ef/core/)
- **6.3 תקשורת Client-Server:** קריאות API מתוך WPF באמצעות `HttpClient`.
  - 📖 [Make HTTP requests with HttpClient](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient)
- **6.4 אינטגרציה מלאה:** חיבור כל חלקי האפליקציה למוצר סופי שניתן להפיץ.

---

## 🛠️ פרק 7: נושאים מתקדמים ואיכות קוד

*המטרה: כתיבת קוד מקצועי, בר-תחזוקה, ניתן לבדיקה — כמו בעולם האמיתי.*

- **7.1 טיפול בשגיאות:** Exception Handling נכון — try/catch, חריגים מותאמים אישית, Middleware.
  - 📖 [Exceptions and Exception Handling](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/exceptions/exception-handling)
- **7.2 בדיקות יחידה (Unit Tests):** כתיבת בדיקות ל-ViewModel ו-Services.
  - 📖 [Unit testing C# in .NET](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-with-dotnet-test)
- **7.3 דיבגינג ורישום (Debugging & Logging):** כלי WPF לאיתור בעיות ב-Binding וב-Layout.
  - 📖 [WPF Debugging Tools](https://learn.microsoft.com/en-us/visualstudio/debugger/accessibility-and-ui-tips-and-tricks?view=vs-2022#wpf-debugging-tools)

---

## 🏆 פרויקט סיום: WPF.FinalProject.App

יישום מלא של כל הנלמד — אפליקציה אחת הכוללת:

1. ממשק מודרני מבוסס MVVM עם Dark Mode.
2. Admin Dashboard עם מסכי CRUD מלאים וולידציה.
3. תקשורת מול שרת API (HttpClient).
4. ניהול היסטוריית בדיקות ב-DB מקומי (SQLite).
5. בדיקות יחידה לשכבת ה-Services וה-ViewModel.
6. מערכת התראות (WhatsApp/Email) על זיהוי סיכונים.
