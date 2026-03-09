# שיעור 1: בניית שלד האפליקציה (DockPanel Layout)

---

## 🎯 מטרת השיעור
יצירת המבנה המרכזי (Layout) של האפליקציה כדי לספק למשתמש חוויית ניווט נוחה ועקבית בכל דפי המערכת.

### 📍 יעדי למידה
* הבנת אופן הפעולה של `DockPanel`.
* שימוש במאפיין `DockPanel.Dock` להצמדת אלמנטים.
* הכרת המאפיינים `Margin` ו-`Padding` ליצירת ריווחים.
* שימוש ב-`VerticalAlignment` ו-`HorizontalAlignment`.

### ❓ למה אנחנו צריכים את זה?
בעולם האמיתי, משתמשים מצפים לממשק מוכר: כותרת למעלה, תפריט בצד ותוכן באמצע. שימוש ב-`DockPanel` מאפשר לנו לבנות מבנה כזה שמתאים את עצמו אוטומטית לגודל החלון, מה שחוסך לנו כתיבת קוד מורכב לניהול גודל המסך.

---

## 🏗️ המושג המרכזי: DockPanel
ה-`DockPanel` הוא לייאאוט שמאפשר לנו "להצמיד" (Dock) אלמנטים לקצוות השונים של המסך (למעלה, למטה, ימין או שמאל). האלמנט האחרון שנוסיף ימלא אוטומטית את כל השטח שנותר.

### 🎮 סימולציה (באפליקציית המדריך)
באפליקציית המדריך תמצא סימולטור אינטראקטיבי. נסה לשנות את ערכי ה-`Dock` של המלבנים השונים וראה איך הם מחלקים ביניהם את שטח המסך.

> **תרגיל קצר בסימולטור:** נסה להצמיד את ה-Header ל-Top ואת ה-Sidebar ל-Left. מה קורה לשטח ה-Center?

---

## 💻 הגיע הזמן לקודד!
בצע את השלבים הבאים ב-Visual Studio שלך:

### שלב א: עדכון ה-MainWindow.xaml
העתק את הקוד הבא והדבק אותו בתוך ה-`Grid` הראשי של ה-`MainWindow`:

```xml
<DockPanel LastChildFill="True">
    <!-- כותרת עליונה - Header -->
    <Border DockPanel.Dock="Top" Height="60" Background="#2C3E50">
        <TextBlock Text="WPF Masterclass" Foreground="White" 
                   VerticalAlignment="Center" Margin="20,0" FontSize="20"/>
    </Border>

    <!-- סיידבר - Sidebar -->
    <Border DockPanel.Dock="Left" Width="200" Background="#34495E">
        <StackPanel Margin="10">
            <Button Content="דף הבית" Style="{StaticResource MenuButtonStyle}"/>
            <Button Content="כניסה" Style="{StaticResource MenuButtonStyle}"/>
            <Button Content="רישום" Style="{StaticResource MenuButtonStyle}"/>
        </StackPanel>
    </Border>

    <!-- שורת מצב - Footer -->
    <Border DockPanel.Dock="Bottom" Height="30" Background="#BDC3C7">
        <TextBlock Text="מוכן" Margin="10,0" VerticalAlignment="Center" FontSize="12"/>
    </Border>

    <!-- אזור התוכן המרכזי -->
    <Grid Background="#ECF0F1">
        <TextBlock Text="ברוכים הבאים!" HorizontalAlignment="Center" 
                   VerticalAlignment="Center" FontSize="30" Foreground="#7F8C8D"/>
    </Grid>
</DockPanel>
```

---

## 🧐 שאלת הבנה
אם נשנה את ה-`LastChildFill` ב-`DockPanel` ל-`False`, מה לדעתך יקרה לאזור ה-Center (הריבוע של "ברוכים הבאים")?

---

### ✅ המשימה שלך
1. הדבק את הקוד ב-VS.
2. שנה את צבע הרקע (`Background`) של ה-Header לצבע האהוב עליך.
3. הוסף כפתור חדש לסיידבר בשם "הגדרות".

---

## ✍️ טיפ למקצוענים: תיעוד הקוד
כמפתחים, אנחנו כותבים קוד פעם אחת, אבל קוראים אותו עשרות פעמים. 
**למה לתעד?** כדי שגם בעוד חודש תדע למה בחרת ב-`DockPanel` מסוים או מה המטרה של ה-`Border`.
*   השתמש בהערות ב-XAML כך: `<!-- הסבר כאן -->`
*   השתמש בהערות ב-C# כך: `// הסבר כאן` או הערות XML מעל פונקציות.

---

## 📚 הרחבה והעמקה (Microsoft Learn)
להלן קישורים רשמיים של מיקרוסופט להרחבת הידע על הנושאים שלמדנו היום:
*   [סקירה כללית על DockPanel](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.dockpanel) - תיעוד טכני מלא.
*   [עקרונות ה-Layout ב-WPF](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/layout) - איך המנוע של WPF מחשב מיקומים.
*   [מאגר דוגמאות WPF רשמי של מיקרוסופט](https://github.com/microsoft/WPF-Samples) - קוד מקור למאות דוגמאות ב-WPF.
*   [WPF-Sample-App (Ahmed Tarek)](https://github.com/AhmedTarekHasan/WPF-Sample-App) - פרויקט מעולה ללימוד MVVM ו-Data Binding בצורה מקצועית.
*   [Material Design in XAML Toolkit](https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit) - הדגמה חיה של המראה של אפליקציות WPF מודרניות הכי יפות שיש.

---

## 🏆 סיכום השלב
**מצוין!** סיימת את השלב הראשון. כעת יש לאפליקציה שלך "שלד" חזק ומקצועי. למדת איך להצמיד אלמנטים לקצוות ואיך לשלוט בריווחים שלהם. 
**בשלב הבא:** נתחיל "להלביש" את המסכים הפנימיים ונעצב את הכפתורים כדי שייראו מודרניים באמת.
