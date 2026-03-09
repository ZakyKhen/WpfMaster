using CommunityToolkit.Mvvm.ComponentModel;
using WpfMaster.App.Helpers;
using CommunityToolkit.Mvvm.Input;
using WpfMaster.App.Services;
using WpfMaster.App.Models;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;

namespace WpfMaster.App.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly ApiService _apiService;
        public event Action<string>? RequestExternalLogin;

        [ObservableProperty]
        private string _statusMessage = "נא להתחבר למערכת";

        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private string _email = string.Empty;

        [ObservableProperty]
        private string _classCode = string.Empty;

        [ObservableProperty]
        private bool _isBusy = false;

        [ObservableProperty]
        private bool _isLoggedIn = false;

        [ObservableProperty]
        private bool _isRegisterMode = false;

        [ObservableProperty]
        private bool _isPasswordVisible = false;

        [ObservableProperty]
        private bool _isExternalAuthOpen = false;

        [ObservableProperty]
        private ObservableCollection<Chapter> _chapters = new ObservableCollection<Chapter>();

        [ObservableProperty]
        private Lesson? _currentLesson;

        [ObservableProperty]
        private User? _currentUser;

        [ObservableProperty]
        private bool _isAdminView = false;

        public bool IsAdminMode => CurrentUser?.RoleId == 1;

        private ViewModels.Admin.AdminShellViewModel? _adminShellViewModel;

        public ViewModels.Admin.AdminShellViewModel? AdminShellViewModel
        {
            get
            {
                if (_adminShellViewModel != null) return _adminShellViewModel;
                if (!IsAdminMode) return null;
                _adminShellViewModel = new ViewModels.Admin.AdminShellViewModel(_apiService);
                return _adminShellViewModel;
            }
        }

        [RelayCommand]
        private void ToggleAdminView()
        {
            if (!IsAdminMode) return;
            IsAdminView = !IsAdminView;
            if (IsAdminView)
                OnPropertyChanged(nameof(AdminShellViewModel));
        }

        [RelayCommand]
        private void ReturnToLearning()
        {
            IsAdminView = false;
        }

        [ObservableProperty]
        private bool _isGlossaryOpen = false;

        [ObservableProperty]
        private bool _isDarkMode = true;

        [ObservableProperty]
        private ObservableCollection<GlossaryItem> _glossaryItems = new ObservableCollection<GlossaryItem>();

        [ObservableProperty]
        private ObservableCollection<GlossaryItem> _filteredGlossaryItems = new ObservableCollection<GlossaryItem>();

        [ObservableProperty]
        private GlossaryItem? _selectedGlossaryItem;

        [ObservableProperty]
        private bool _isGlossaryExpanded = false;

        [ObservableProperty]
        private string _glossarySearchText = string.Empty;

        [ObservableProperty]
        private string _activeUnitFilter = "הכל";

        public string? LastGlossaryTerm { get; private set; }

        private HashSet<int> _completedLessonIds = new HashSet<int>();
        private static string ProgressFilePath =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WpfMaster", "progress.json");

        public MainViewModel()
        {
            _apiService = new ApiService();
            LoadCompletedLessons();
            InitializeGlossary();
            ApplyGlossaryFilter();
        }

        private void LoadCompletedLessons()
        {
            try
            {
                if (!File.Exists(ProgressFilePath)) return;
                var json = File.ReadAllText(ProgressFilePath);
                var ids = JsonSerializer.Deserialize<List<int>>(json);
                if (ids != null) _completedLessonIds = new HashSet<int>(ids);
            }
            catch { /* ignore */ }
        }

        private void SaveCompletedLessons()
        {
            try
            {
                var dir = Path.GetDirectoryName(ProgressFilePath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                var json = JsonSerializer.Serialize(_completedLessonIds.ToList());
                File.WriteAllText(ProgressFilePath, json);
            }
            catch { /* ignore */ }
        }

        public void MarkLessonComplete(int lessonId)
        {
            _completedLessonIds.Add(lessonId);
            SaveCompletedLessons();
            if (CurrentUser != null)
                _ = _apiService.UpdateProgressAsync(CurrentUser.Id, lessonId, "Completed");
        }

        public string GetProgressJson()
        {
            var all = GetAllLessons();
            var total = all.Count;
            var completed = all.Count(l => _completedLessonIds.Contains(l.Id));
            var totalPercent = total > 0 ? (int)Math.Round(100.0 * completed / total) : 0;

            var byUnit = new List<object>();
            int unitsCompleted = 0;
            foreach (var ch in Chapters)
            {
                var unitLessons = ch.Lessons.Count;
                var unitCompleted = ch.Lessons.Count(l => _completedLessonIds.Contains(l.Id));
                var pct = unitLessons > 0 ? (int)Math.Round(100.0 * unitCompleted / unitLessons) : 0;
                if (pct == 100) unitsCompleted++;
                byUnit.Add(new { id = ch.Id, name = ch.Name, percent = pct });
            }

            var obj = new { unitsCompleted, totalPercent, unitProgress = byUnit };
            return JsonSerializer.Serialize(obj);
        }

        partial void OnGlossarySearchTextChanged(string value) => ApplyGlossaryFilter();
        partial void OnActiveUnitFilterChanged(string value)   => ApplyGlossaryFilter();
        partial void OnCurrentUserChanged(User? value)
        {
            OnPropertyChanged(nameof(IsAdminMode));
            OnPropertyChanged(nameof(AdminShellViewModel));
        }

        private void ApplyGlossaryFilter()
        {
            FilteredGlossaryItems.Clear();
            var q = GlossarySearchText?.ToLower() ?? "";
            foreach (var item in GlossaryItems)
            {
                bool unitMatch = ActiveUnitFilter == "הכל" || item.UnitTag == ActiveUnitFilter;
                bool textMatch = string.IsNullOrEmpty(q) ||
                                 item.Term.ToLower().Contains(q) ||
                                 item.Definition.ToLower().Contains(q);
                if (unitMatch && textMatch)
                    FilteredGlossaryItems.Add(item);
            }
            // אם הפריט שנבחר כבר לא ברשימה המסוננת — WPF זורק ArgumentException
            if (SelectedGlossaryItem != null && !FilteredGlossaryItems.Contains(SelectedGlossaryItem))
                SelectedGlossaryItem = null;
        }

        [RelayCommand]
        private void ToggleGlossary()
        {
            IsGlossaryOpen = !IsGlossaryOpen;
            if (!IsGlossaryOpen) IsGlossaryExpanded = false;
        }

        [RelayCommand]
        private void SetUnitFilter(string unit)
        {
            ActiveUnitFilter = unit;
        }

        [RelayCommand]
        private void OpenGlossaryItem(GlossaryItem item)
        {
            LastGlossaryTerm   = item.Term;
            SelectedGlossaryItem = item;
            IsGlossaryExpanded = true;
        }

        [RelayCommand]
        private void BackToGlossaryList()
        {
            IsGlossaryExpanded   = false;
            SelectedGlossaryItem = null;
            IsGlossaryOpen       = true;
        }

        [RelayCommand]
        private void NavigateToGlossaryLesson(GlossaryItem item)
        {
            LastGlossaryTerm   = item.Term;
            IsGlossaryOpen     = false;
            IsGlossaryExpanded = false;
            var lesson = GetAllLessons().FirstOrDefault(l => l.Id == item.LessonId);
            if (lesson != null) SelectLesson(lesson);
        }

        private void InitializeGlossary()
        {
            // ════════════════════════════════════════
            // Unit 1 — יסודות WPF
            // ════════════════════════════════════════
            GlossaryItems.Add(new GlossaryItem {
                Term = "WPF",
                Definition = "Windows Presentation Foundation — מסגרת עבודה של Microsoft לבניית ממשקי משתמש עשירים ב-Windows.",
                Extended = "WPF הושק ב-2006 כחלק מ-.NET Framework 3.0. הוא מבוסס על DirectX לרינדור, מה שמאפשר גרפיקה עשירה, אנימציות ועיצובים מורכבים. בניגוד ל-WinForms, WPF משתמש ב-XAML לתיאור ה-UI ותומך ב-Data Binding עשיר, Styles ו-Templates.",
                CodeExample = "<Window xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"\n        Title=\"My App\" Height=\"450\" Width=\"800\">\n    <Grid/>\n</Window>",
                LessonId = 101, LessonTitle = "1.1 מבוא וארכיטקטורה", LessonPath = "lessons/Unit1/lesson1_1.html", UnitTag = "Unit 1"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "XAML",
                Definition = "שפת סימון מבוססת XML לתיאור ממשקי WPF באופן דקלרטיבי.",
                Extended = "XAML (eXtensible Application Markup Language) מאפשר להגדיר רכיבי UI בצורה קריאה ומובנית, בנפרד מהלוגיקה. כל אלמנט XAML מתאים לקלאס C#. XAML תומך ב-Data Binding, Resources, Styles ו-Triggers.",
                CodeExample = "<StackPanel>\n    <TextBlock Text=\"שלום עולם!\" FontSize=\"24\"/>\n    <Button Content=\"לחץ כאן\" Width=\"150\"/>\n</StackPanel>",
                LessonId = 103, LessonTitle = "1.3 מושגי יסוד ב-XAML", LessonPath = "lessons/Unit1/lesson1_3.html", UnitTag = "Unit 1"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Code-Behind",
                Definition = "קובץ C# המצורף לקובץ XAML ומכיל את הלוגיקה של ה-View.",
                Extended = "כל קובץ XAML מגיע עם קובץ .xaml.cs תואם (Code-Behind). ב-MVVM, Code-Behind מכיל בדרך כלל מינימום קוד — בעיקר אתחול רכיבים ועיגון PasswordBox. כל הלוגיקה העסקית עוברת ל-ViewModel.",
                CodeExample = "public partial class LoginView : UserControl\n{\n    public LoginView()\n    {\n        InitializeComponent();\n    }\n}",
                LessonId = 102, LessonTitle = "1.2 עבודה עם Visual Studio", LessonPath = "lessons/Unit1/lesson1_2.html", UnitTag = "Unit 1"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Dependency Property",
                Definition = "מאפיין מיוחד ב-WPF התומך ב-Binding, Animation ו-Styles.",
                Extended = "Dependency Properties הם תשתית ה-WPF. הם שונים ממאפיינים רגילים של C# כי הם נרשמים במערכת המאפיינים של WPF ותומכים ב: Data Binding, Style Setters, Animation, Triggers ו-Property Inheritance. רוב מאפייני ה-UI הם DependencyProperty.",
                CodeExample = "// הגדרת Dependency Property\npublic static readonly DependencyProperty IsActiveProperty =\n    DependencyProperty.Register(\n        \"IsActive\", typeof(bool), typeof(MyControl),\n        new PropertyMetadata(false));",
                LessonId = 103, LessonTitle = "1.3 מושגי יסוד ב-XAML", LessonPath = "lessons/Unit1/lesson1_3.html", UnitTag = "Unit 1"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Attached Property",
                Definition = "מאפיין המוגדר בקלאס אחד אך מוחל על קלאס אחר — כמו Grid.Row.",
                Extended = "Attached Properties מאפשרים לרכיב הורה להגדיר מאפיינים על ילדיו. הדוגמה הקלאסית היא Grid.Row ו-Grid.Column — הם מוגדרים בקלאס Grid אבל מוחלים על כל רכיב בתוכו. DockPanel.Dock הוא דוגמה נוספת.",
                CodeExample = "<Grid>\n    <!-- Attached Properties: Grid.Row, Grid.Column -->\n    <TextBlock Grid.Row=\"0\" Grid.Column=\"1\"\n               Text=\"שורה 0, עמודה 1\"/>\n</Grid>",
                LessonId = 103, LessonTitle = "1.3 מושגי יסוד ב-XAML", LessonPath = "lessons/Unit1/lesson1_3.html", UnitTag = "Unit 1"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "INotifyPropertyChanged",
                Definition = "ממשק המאפשר ל-ViewModel להודיע ל-UI על שינויים במאפיינים.",
                Extended = "כאשר מאפיין ב-ViewModel משתנה, ה-UI לא יודע על כך אוטומטית. INotifyPropertyChanged מגדיר אירוע PropertyChanged שה-Binding מאזין לו. ב-CommunityToolkit.Mvvm, `[ObservableProperty]` מייצר את כל הקוד הזה אוטומטית.",
                CodeExample = "// בלי Toolkit (ידני):\nprivate string _name;\npublic string Name {\n    get => _name;\n    set { _name = value;\n          OnPropertyChanged(nameof(Name)); }\n}\n\n// עם Toolkit:\n[ObservableProperty]\nprivate string _name;",
                LessonId = 101, LessonTitle = "1.1 מבוא וארכיטקטורה", LessonPath = "lessons/Unit1/lesson1_1.html", UnitTag = "Unit 1"
            });

            // ════════════════════════════════════════
            // Unit 2 — Layout & Design
            // ════════════════════════════════════════
            GlossaryItems.Add(new GlossaryItem {
                Term = "Grid",
                Definition = "קונטיינר WPF המחלק את המסך לשורות ועמודות — הגמיש ביותר.",
                Extended = "Grid הוא הכלי המרכזי ל-Layout ב-WPF. הוא מגדיר ColumnDefinitions ו-RowDefinitions עם שלושה סוגי גדלים: Auto (לפי תוכן), * (Star — יחסי), ו-Pixel (קבוע). רכיבים ממוקמים עם Grid.Row/Column ויכולים להשתרע על מספר תאים עם ColumnSpan/RowSpan.",
                CodeExample = "<Grid>\n    <Grid.ColumnDefinitions>\n        <ColumnDefinition Width=\"Auto\"/>\n        <ColumnDefinition Width=\"1*\"/>\n    </Grid.ColumnDefinitions>\n    <TextBlock Grid.Column=\"0\" Text=\"תווית:\"/>\n    <TextBox    Grid.Column=\"1\" Text=\"{Binding Name}\"/>\n</Grid>",
                LessonId = 201, LessonTitle = "2.1 Grid Panel — שורות ועמודות", LessonPath = "lessons/Unit2/lesson2_1.html", UnitTag = "Unit 2"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "ColumnSpan / RowSpan",
                Definition = "מאפיין המאפשר לרכיב לתפוס מספר עמודות או שורות ב-Grid.",
                Extended = "Grid.ColumnSpan מגדיר כמה עמודות רכיב יתפוס. זה שימושי לכפתורי שמירה שנמצאים על כל רוחב הטופס, או לכותרות. Grid.RowSpan עובד אנכית. שים לב: ה-Grid.Column מגדיר את נקודת ההתחלה.",
                CodeExample = "<Button Content=\"שמור\" \n        Grid.Row=\"3\" Grid.Column=\"0\"\n        Grid.ColumnSpan=\"2\"\n        HorizontalAlignment=\"Stretch\"/>",
                LessonId = 201, LessonTitle = "2.1 Grid Panel — שורות ועמודות", LessonPath = "lessons/Unit2/lesson2_1.html", UnitTag = "Unit 2"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "DockPanel",
                Definition = "קונטיינר המצמיד רכיבים לצדדים — Top, Bottom, Left, Right.",
                Extended = "DockPanel מיועד לבניית שלד האפליקציה. כל ילד מוצמד לאחד מארבעת הצדדים עם DockPanel.Dock. הילד האחרון (LastChildFill=True) ממלא את כל השטח הנותר. הסדר קריטי: Top → Bottom → Left/Right → Content.",
                CodeExample = "<DockPanel LastChildFill=\"True\">\n    <Border DockPanel.Dock=\"Top\"    Height=\"50\"/> <!-- Header -->\n    <Border DockPanel.Dock=\"Bottom\" Height=\"30\"/> <!-- Footer -->\n    <Border DockPanel.Dock=\"Left\"   Width=\"210\"/> <!-- Sidebar -->\n    <ContentControl Content=\"{Binding CurrentView}\"/> <!-- Content -->\n</DockPanel>",
                LessonId = 202, LessonTitle = "2.2 DockPanel — שלד האפליקציה", LessonPath = "lessons/Unit2/lesson2_2.html", UnitTag = "Unit 2"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "StackPanel",
                Definition = "קונטיינר המסדר רכיבים בשורה אחת — אנכית או אופקית.",
                Extended = "StackPanel הוא הפשוט ביותר — הוא סודר רכיבים אחד אחרי השני. Orientation=Vertical (ברירת מחדל) — מלמעלה למטה. Orientation=Horizontal — מהצד. אין לו Grid.Row/Column, ולכן לא מתאים לפריסות מורכבות. משמש בעיקר לפסי כלים וקבוצות כפתורים.",
                CodeExample = "<StackPanel Orientation=\"Horizontal\" Margin=\"0,8\">\n    <Button Content=\"שמור\"  Margin=\"0,0,8,0\"/>\n    <Button Content=\"בטל\"  />\n    <Button Content=\"מחק\" Margin=\"16,0,0,0\"/>\n</StackPanel>",
                LessonId = 202, LessonTitle = "2.2 DockPanel — שלד האפליקציה", LessonPath = "lessons/Unit2/lesson2_2.html", UnitTag = "Unit 2"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "WrapPanel",
                Definition = "קונטיינר שעוטף רכיבים לשורה הבאה כאשר אין מקום.",
                Extended = "WrapPanel דומה ל-StackPanel אבל כאשר אין מקום בשורה הנוכחית, הרכיבים עוברים לשורה הבאה (כמו Flexbox ב-CSS עם wrap). שימושי לגלריות תמונות, תגיות (Tags) וכפתורים גמישים.",
                CodeExample = "<WrapPanel Orientation=\"Horizontal\">\n    <Button Content=\"Tag 1\" Margin=\"4\" Width=\"80\" Height=\"32\"/>\n    <Button Content=\"Tag 2\" Margin=\"4\" Width=\"80\" Height=\"32\"/>\n    <Button Content=\"Tag 3\" Margin=\"4\" Width=\"80\" Height=\"32\"/>\n</WrapPanel>",
                LessonId = 202, LessonTitle = "2.2 DockPanel — שלד האפליקציה", LessonPath = "lessons/Unit2/lesson2_2.html", UnitTag = "Unit 2"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "ResourceDictionary",
                Definition = "מאגר משאבים משותפים — צבעים, ברשים, סגנונות — הנגישים מכל מקום.",
                Extended = "ResourceDictionary הוא קובץ XAML המכיל הגדרות משאבים הניתנות לשימוש חוזר. הוא נרשם ב-App.xaml ומאפשר שימוש ב-StaticResource ו-DynamicResource מכל חלון או UserControl. בפרויקט שלנו: Colors.xaml, AppStyles.xaml, DarkTheme.xaml, LightTheme.xaml.",
                CodeExample = "<!-- App.xaml -->\n<Application.Resources>\n    <ResourceDictionary>\n        <ResourceDictionary.MergedDictionaries>\n            <ResourceDictionary Source=\"Assets/Styles/Colors.xaml\"/>\n            <ResourceDictionary Source=\"Assets/Styles/AppStyles.xaml\"/>\n        </ResourceDictionary.MergedDictionaries>\n    </ResourceDictionary>\n</Application.Resources>",
                LessonId = 203, LessonTitle = "2.3 Styles & Resources", LessonPath = "lessons/Unit2/lesson2_3.html", UnitTag = "Unit 2"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "StaticResource",
                Definition = "הפניה למשאב שנקבע פעם אחת בזמן טעינה ולא משתנה.",
                Extended = "StaticResource נקבע פעם אחת כשה-XAML נטען — הוא מהיר יותר אך לא מגיב לשינויים בזמן ריצה. משמש עבור צבעים וסגנונות שאינם תלויים ב-Theme. אם המשאב לא קיים — שגיאה בזמן קומפילציה.",
                CodeExample = "<!-- הגדרה בColors.xaml -->\n<Color x:Key=\"AccentColor\">#3B82F6</Color>\n<SolidColorBrush x:Key=\"AccentBrush\"\n    Color=\"{StaticResource AccentColor}\"/>\n\n<!-- שימוש -->\n<Button Background=\"{StaticResource AccentBrush}\"/>",
                LessonId = 203, LessonTitle = "2.3 Styles & Resources", LessonPath = "lessons/Unit2/lesson2_3.html", UnitTag = "Unit 2"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "DynamicResource",
                Definition = "הפניה למשאב שמתעדכנת אוטומטית כאשר המשאב משתנה בזמן ריצה.",
                Extended = "DynamicResource מאזין לשינויים ב-ResourceDictionary ומעדכן את ה-UI אוטומטית. איטי מעט יותר מ-StaticResource, אך הכרחי ל-Theme switching (Light/Dark mode). כל מה שמשתנה בין ערכות נושא — חייב DynamicResource.",
                CodeExample = "<!-- שימוש ב-DynamicResource -->\n<Border Background=\"{DynamicResource CardBackground}\">\n    <TextBlock Foreground=\"{DynamicResource TextPrimary}\"\n               Text=\"טקסט שמשתנה עם ה-Theme\"/>\n</Border>",
                LessonId = 203, LessonTitle = "2.3 Styles & Resources", LessonPath = "lessons/Unit2/lesson2_3.html", UnitTag = "Unit 2"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Style",
                Definition = "אוסף Setter המגדיר מראה אחיד לסוג רכיב מסוים.",
                Extended = "Style מאפשר להגדיר פעם אחת את המראה של כל הכפתורים, TextBox-ים וכו'. Style.TargetType מגדיר על איזה סוג רכיב הוא חל. אפשר להגדיר x:Key לסגנון ספציפי, או Style ללא Key שחל על כל הרכיבים מאותו סוג. Style תומך ב-Triggers לשינוי מאפיינים במצבים שונים.",
                CodeExample = "<!-- AppStyles.xaml -->\n<Style x:Key=\"PrimaryButton\" TargetType=\"Button\">\n    <Setter Property=\"Background\" Value=\"{StaticResource AccentBrush}\"/>\n    <Setter Property=\"Foreground\" Value=\"White\"/>\n    <Setter Property=\"Padding\"    Value=\"16,10\"/>\n    <Setter Property=\"FontWeight\" Value=\"SemiBold\"/>\n</Style>\n\n<!-- שימוש -->\n<Button Style=\"{StaticResource PrimaryButton}\" Content=\"שמור\"/>",
                LessonId = 203, LessonTitle = "2.3 Styles & Resources", LessonPath = "lessons/Unit2/lesson2_3.html", UnitTag = "Unit 2"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Margin",
                Definition = "רווח חיצוני בין הרכיב לרכיבים סביבו.",
                Extended = "Margin מגדיר את המרחק מחוץ לרכיב. פורמטים: ערך יחיד (מכל הצדדים), שני ערכים (שמאל/ימין, למעלה/למטה), ארבעה ערכים (שמאל, למעלה, ימין, למטה). כלל ה-8: תמיד השתמש בכפולות של 8 (8, 16, 24, 32) לעקביות ויזואלית.",
                CodeExample = "<!-- ארבעה ערכים: שמאל, למעלה, ימין, למטה -->\n<TextBox Margin=\"0,0,0,16\"/>   <!-- 16px למטה -->\n<Button  Margin=\"8\"/>           <!-- 8px מכל צד -->\n<TextBlock Margin=\"16,8,0,4\"/> <!-- מלא -->",
                LessonId = 204, LessonTitle = "2.4 Margin, Padding & כלל ה-8", LessonPath = "lessons/Unit2/lesson2_4.html", UnitTag = "Unit 2"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "HorizontalAlignment",
                Definition = "מאפיין שקובע את מיקום הרכיב אופקית בתוך ה-Container שלו",
                Extended = "ערכים: Left, Center, Right, Stretch (ברירת מחדל). Stretch גורם לרכיב לתפוס את כל הרוחב הזמין. שונה מ-TextAlignment שקובע את יישור הטקסט בתוך הרכיב.",
                CodeExample = "<Button Content=\"שמור\"\n        HorizontalAlignment=\"Stretch\"\n        Margin=\"0,8\"/>",
                LessonId = 205, LessonTitle = "2.5 Alignment — יישור רכיבים", LessonPath = "lessons/Unit2/lesson2_5.html", UnitTag = "Unit 2"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "VerticalAlignment",
                Definition = "מאפיין שקובע את מיקום הרכיב אנכית בתוך ה-Container שלו",
                Extended = "ערכים: Top, Center, Bottom, Stretch. נפוץ במיוחד לתאים ב-Grid ולרכיבים בתוך DockPanel. VerticalAlignment=Center בשורה שגובהה Auto — לא יעשה הבדל.",
                CodeExample = "<TextBlock Text=\"שם:\"\n           VerticalAlignment=\"Center\"\n           Margin=\"0,0,8,0\"/>",
                LessonId = 205, LessonTitle = "2.5 Alignment — יישור רכיבים", LessonPath = "lessons/Unit2/lesson2_5.html", UnitTag = "Unit 2"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "TextAlignment",
                Definition = "מאפיין שקובע את יישור הטקסט בתוך TextBlock או TextBox",
                Extended = "ערכים: Right, Center, Left. שונה מ-HorizontalAlignment: TextAlignment משפיע על הטקסט בתוך הרכיב, בעוד HorizontalAlignment משפיע על מיקום הרכיב עצמו בתוך ה-Container.",
                CodeExample = "<TextBlock Text=\"כותרת\"\n           HorizontalAlignment=\"Stretch\"\n           TextAlignment=\"Center\"\n           FontSize=\"20\"/>",
                LessonId = 205, LessonTitle = "2.5 Alignment — יישור רכיבים", LessonPath = "lessons/Unit2/lesson2_5.html", UnitTag = "Unit 2"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Padding",
                Definition = "ריפוד פנימי בין גבול הרכיב לתוכן שבתוכו.",
                Extended = "Padding מגדיר את המרחק מבפנים — בין גבול הרכיב לתוכן שלו. בניגוד ל-Margin, Padding משפיע על גובה ורוחב הרכיב עצמו. שימוש נפוץ: Padding בכפתורים ו-TextBox-ים לגובה נוח ללחיצה. פורמט זהה ל-Margin.",
                CodeExample = "<!-- Padding לנוחות לחיצה -->\n<Button Content=\"שמור\"\n        Padding=\"24,12\"/>  <!-- 24 אופקי, 12 אנכי -->\n\n<!-- TextBox עם ריפוד פנימי -->\n<TextBox Padding=\"10,8\"\n         Text=\"{Binding Username}\"/>",
                LessonId = 204, LessonTitle = "2.4 Margin, Padding & כלל ה-8", LessonPath = "lessons/Unit2/lesson2_4.html", UnitTag = "Unit 2"
            });

            // ════════════════════════════════════════
            // Unit 3 — Data Binding & MVVM
            // ════════════════════════════════════════
            GlossaryItems.Add(new GlossaryItem {
                Term = "MVVM",
                Definition = "Model-View-ViewModel — תבנית ארכיטקטורה המפרידה UI מלוגיקה.",
                Extended = "MVVM מחלק את האפליקציה לשלוש שכבות: Model (נתונים), View (XAML), ViewModel (לוגיקה + מאפיינים). ה-View מתחבר ל-ViewModel אך-ורק דרך Binding — אין קוד ב-Code-Behind. היתרון: כל שכבה ניתנת לבדיקה (Unit Test) בנפרד, וה-View ניתן להחלפה ללא שינוי הלוגיקה.",
                CodeExample = "// ViewModel\npublic partial class LoginViewModel : BaseViewModel\n{\n    [ObservableProperty]\n    private string _username = string.Empty;\n\n    [RelayCommand]\n    private void DoLogin() { /* לוגיקה */ }\n}\n\n// View (XAML)\n// <TextBox Text=\"{Binding Username, Mode=TwoWay}\"/>",
                LessonId = 101, LessonTitle = "1.1 מבוא וארכיטקטורה", LessonPath = "lessons/Unit1/lesson1_1.html", UnitTag = "Unit 1"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Data Binding",
                Definition = "חיבור אוטומטי בין מאפיין ב-UI לנתון ב-ViewModel.",
                Extended = "Data Binding ב-WPF מאפשר לרכיב UI להציג ולעדכן נתונים אוטומטית. מצבי Binding: TwoWay (UI↔ViewModel), OneWay (ViewModel→UI), OneTime (פעם אחת בלבד), OneWayToSource (UI→ViewModel בלבד). UpdateSourceTrigger קובע מתי ה-ViewModel מתעדכן.",
                CodeExample = "<!-- TwoWay: שינוי בUI ושינוי ב-ViewModel -->\n<TextBox Text=\"{Binding Username, Mode=TwoWay,\n         UpdateSourceTrigger=PropertyChanged}\"/>\n\n<!-- OneWay: רק הצגה -->\n<TextBlock Text=\"{Binding StatusMessage}\"/>\n\n<!-- OneTime: טעינה פעם אחת -->\n<TextBlock Text=\"{Binding AppVersion, Mode=OneTime}\"/>",
                LessonId = 101, LessonTitle = "1.1 מבוא וארכיטקטורה", LessonPath = "lessons/Unit1/lesson1_1.html", UnitTag = "Unit 1"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "RelayCommand",
                Definition = "מימוש של ICommand המחבר לחיצה על כפתור לפעולה ב-ViewModel.",
                Extended = "RelayCommand מממש את ממשק ICommand הדרוש לחיבור Button.Command ל-ViewModel. הוא מכיל Execute (הפעולה) ו-CanExecute (האם הכפתור פעיל). ב-CommunityToolkit, `[RelayCommand]` יוצר אוטומטית את הCommand מהמתודה. שינוי ב-CanExecute מעדכן את IsEnabled של הכפתור.",
                CodeExample = "// ב-ViewModel:\n[RelayCommand(CanExecute = nameof(CanSave))]\nprivate void Save()\n{\n    // שמירה\n}\n\nprivate bool CanSave() =>\n    !string.IsNullOrEmpty(Name);\n\n// ב-XAML:\n// <Button Command=\"{Binding SaveCommand}\"/>",
                LessonId = 101, LessonTitle = "1.1 מבוא וארכיטקטורה", LessonPath = "lessons/Unit1/lesson1_1.html", UnitTag = "Unit 1"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "ObservableCollection",
                Definition = "רשימה שמודיעה ל-UI על הוספה/הסרת פריטים אוטומטית.",
                Extended = "ObservableCollection<T> מממש INotifyCollectionChanged. כאשר פריט נוסף או מוסר, ה-ItemsControl/DataGrid מתעדכן אוטומטית. טעות נפוצה: אם משנים נתונים בתוך פריט קיים, הרשימה לא מתעדכנת — יש לממש גם INotifyPropertyChanged בפריט עצמו. לרענון מלא — צור instance חדש.",
                CodeExample = "// ב-ViewModel:\n[ObservableProperty]\nprivate ObservableCollection<User> _users = new();\n\n// הוספה — UI מתעדכן:\nUsers.Add(new User { Name = \"יוסי\" });\n\n// הסרה — UI מתעדכן:\nUsers.Remove(selectedUser);\n\n// רענון מלא:\nUsers = new ObservableCollection<User>(dbList);",
                LessonId = 101, LessonTitle = "1.1 מבוא וארכיטקטורה", LessonPath = "lessons/Unit1/lesson1_1.html", UnitTag = "Unit 1"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "DataContext",
                Definition = "הנתון (לרוב ViewModel) אליו ה-View מחובר דרך Binding.",
                Extended = "DataContext הוא המקור של כל ה-Binding בחלון/UserControl. כאשר כותבים {Binding Username}, WPF מחפש מאפיין בשם Username בDataContext. אפשר להגדיר DataContext ב-XAML (פשוט אך מגביל), ב-Code-Behind, או דרך Dependency Injection.",
                CodeExample = "<!-- הגדרה ב-XAML -->\n<Window.DataContext>\n    <vm:MainViewModel/>\n</Window.DataContext>\n\n<!-- או ב-Code-Behind -->\npublic MainWindow()\n{\n    InitializeComponent();\n    DataContext = new MainViewModel();\n}",
                LessonId = 101, LessonTitle = "1.1 מבוא וארכיטקטורה", LessonPath = "lessons/Unit1/lesson1_1.html", UnitTag = "Unit 1"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Converter",
                Definition = "קלאס המתרגם ערך ממקור Binding לפורמט אחר עבור ה-UI.",
                Extended = "IValueConverter מממש שתי מתודות: Convert (ViewModel→UI) ו-ConvertBack (UI→ViewModel). דוגמאות: bool→Visibility (BoolToVisibilityConverter), DateTime→String, Enum→Color. הConverter נרשם ב-ResourceDictionary ומשמש עם {Binding ..., Converter={StaticResource MyConverter}}.",
                CodeExample = "public class BoolToVisibilityConverter : IValueConverter\n{\n    public object Convert(object value, ...)\n    {\n        return (bool)value\n            ? Visibility.Visible\n            : Visibility.Collapsed;\n    }\n    public object ConvertBack(object value, ...)\n        => throw new NotImplementedException();\n}",
                LessonId = 101, LessonTitle = "1.1 מבוא וארכיטקטורה", LessonPath = "lessons/Unit1/lesson1_1.html", UnitTag = "Unit 1"
            });

            // ════════════════════════════════════════
            // Unit 4 — Database & CRUD
            // ════════════════════════════════════════
            GlossaryItems.Add(new GlossaryItem {
                Term = "SQLite",
                Definition = "מסד נתונים קל-משקל המאוחסן בקובץ יחיד — אידיאלי לאפליקציות Desktop.",
                Extended = "SQLite הוא מסד נתונים relational מלא שנשמר בקובץ .db יחיד. אינו דורש שרת נפרד. ב-WPF Desktop משתמשים בו דרך ADO.NET עם SQLiteConnection מחבילת Microsoft.Data.Sqlite. האפליקציה יוצרת את הטבלאות בהרצה ראשונה עם CREATE TABLE IF NOT EXISTS.",
                CodeExample = "// חיבור ל-SQLite:\nusing var conn = new SqliteConnection($\"Data Source={_dbPath}\");\nconn.Open();\n\n// יצירת טבלה:\nvar cmd = conn.CreateCommand();\ncmd.CommandText = \"\"\"\n    CREATE TABLE IF NOT EXISTS Users (\n        Id       INTEGER PRIMARY KEY AUTOINCREMENT,\n        Username TEXT NOT NULL UNIQUE,\n        Password TEXT NOT NULL\n    );\n\"\"\";\ncmd.ExecuteNonQuery();",
                LessonId = 101, LessonTitle = "1.1 מבוא וארכיטקטורה", LessonPath = "lessons/Unit1/lesson1_1.html", UnitTag = "Unit 1"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "DataGrid",
                Definition = "רכיב WPF להצגת נתונים בטבלה עם מיון, עריכה וסינון.",
                Extended = "DataGrid מציג אוסף נתונים בטבלה. תומך ב-AutoGenerateColumns (עמודות אוטומטיות) ו-DataGridTextColumn/DataGridComboBoxColumn מוגדרים ידנית. IsReadOnly שולט על עריכה. SelectedItem מחובר ל-ViewModel. לרענון אחרי הוספה — צור ObservableCollection חדשה.",
                CodeExample = "<DataGrid ItemsSource=\"{Binding Items}\"\n          SelectedItem=\"{Binding SelectedItem}\"\n          AutoGenerateColumns=\"False\"\n          IsReadOnly=\"True\">\n    <DataGrid.Columns>\n        <DataGridTextColumn Header=\"שם\"\n            Binding=\"{Binding Name}\" Width=\"*\"/>\n        <DataGridTextColumn Header=\"מחיר\"\n            Binding=\"{Binding Price}\" Width=\"100\"/>\n    </DataGrid.Columns>\n</DataGrid>",
                LessonId = 101, LessonTitle = "1.1 מבוא וארכיטקטורה", LessonPath = "lessons/Unit1/lesson1_1.html", UnitTag = "Unit 1"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "BCrypt",
                Definition = "אלגוריתם hashing לסיסמאות — מאובטח נגד התקפות brute force.",
                Extended = "BCrypt.Net-Next היא ספריית .NET לgashing סיסמאות. בניגוד ל-MD5/SHA256, BCrypt מכיל salt אקראי ומאט את החישוב בכוונה (cost factor). לעולם אל תשמור סיסמאות בטקסט פשוט. BCrypt.HashPassword מייצר hash, BCrypt.Verify משווה בין סיסמה לhash.",
                CodeExample = "// שמירה (הרשמה):\nstring hash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);\n\n// אימות (כניסה):\nbool isValid = BCrypt.Net.BCrypt.Verify(inputPassword, storedHash);\n\n// ✅ NEVER:\n// if (inputPassword == storedPassword) // ❌ WRONG!",
                LessonId = 101, LessonTitle = "1.1 מבוא וארכיטקטורה", LessonPath = "lessons/Unit1/lesson1_1.html", UnitTag = "Unit 1"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Trigger",
                Definition = "מנגנון XAML שמשנה מאפיין או Style בהתאם לתנאי.",
                Extended = "Triggers מאפשרים לשנות מראה בלי קוד C#. סוגים: Trigger (על Dependency Property), DataTrigger (על Binding), EventTrigger (אירוע). דוגמה: גבול אדום כאשר HasError=true, רקע כחול בhover. Style.Triggers מכיל אוסף של Triggers.",
                CodeExample = "<Border>\n    <Border.Style>\n        <Style TargetType=\"Border\">\n            <Setter Property=\"BorderBrush\" Value=\"Gray\"/>\n            <Style.Triggers>\n                <!-- אדום כשיש שגיאה -->\n                <DataTrigger Binding=\"{Binding HasError}\"\n                             Value=\"True\">\n                    <Setter Property=\"BorderBrush\" Value=\"Red\"/>\n                </DataTrigger>\n            </Style.Triggers>\n        </Style>\n    </Border.Style>\n</Border>",
                LessonId = 203, LessonTitle = "2.3 Styles & Resources", LessonPath = "lessons/Unit2/lesson2_3.html", UnitTag = "Unit 2"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "NavigationService",
                Definition = "שירות ניווט בין מסכים ב-MVVM — מחליף את CurrentView.",
                Extended = "NavigationService הוא Singleton המנהל את המסך הנוכחי. ה-MainViewModel מאזין לאירוע NavigationRequested, ומחליף את CurrentView לפי שם ה-ViewModel המבוקש. ContentControl ב-MainWindow.xaml מציג את CurrentView דרך DataTemplate.",
                CodeExample = "// MainViewModel:\nprivate void OnNavigationRequested(string destination)\n{\n    CurrentView = destination switch {\n        \"Dashboard\" => new DashboardViewModel(),\n        \"Data\"      => new DataViewModel(),\n        \"Admin\"     => new AdminViewModel(),\n        _           => CurrentView\n    };\n}\n\n// MainWindow.xaml:\n// <ContentControl Content=\"{Binding CurrentView}\"/>",
                LessonId = 503, LessonTitle = "5.3 NavigationService", LessonPath = "lessons/Unit5/lesson5_3.html", UnitTag = "Unit 5"
            });

            // ════════════════════════════════════════
            // Unit 3 — Styles & Resources
            // ════════════════════════════════════════
            GlossaryItems.Add(new GlossaryItem {
                Term = "ControlTemplate",
                Definition = "מבנה ויזואלי מלא של רכיב — מאפשר לשנות לחלוטין את מראה Button, CheckBox וכו'.",
                Extended = "ControlTemplate מגדיר את הויזואל הפנימי. Button רגיל = מלבן; עם ControlTemplate אפשר כפתור עגול. TemplateBinding מחבר למאפייני הרכיב.",
                CodeExample = "<ControlTemplate TargetType=\"Button\">\n  <Border CornerRadius=\"8\" Background=\"{TemplateBinding Background}\">\n    <ContentPresenter HorizontalAlignment=\"Center\" VerticalAlignment=\"Center\"/>\n  </Border>\n</ControlTemplate>",
                LessonId = 302, LessonTitle = "3.2 Styles גלובליים + ControlTemplate", LessonPath = "lessons/Unit3/lesson3_2.html", UnitTag = "Unit 3"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Theme",
                Definition = "ערכת צבעים ומשאבים — DarkTheme, LightTheme. מוחלפת ב-Runtime.",
                Extended = "Theme = ResourceDictionary נפרד. DarkTheme.xaml ו-LightTheme.xaml — אותן Keys, ערכים שונים. DynamicResource מאפשר החלפה ללא ריענון.",
                LessonId = 303, LessonTitle = "3.3 Dark/Light Mode", LessonPath = "lessons/Unit3/lesson3_3.html", UnitTag = "Unit 3"
            });

            // ════════════════════════════════════════
            // Unit 4 — Data Binding
            // ════════════════════════════════════════
            GlossaryItems.Add(new GlossaryItem {
                Term = "TwoWay",
                Definition = "מצב Binding — UI↔ViewModel. שינוי בשני הכיוונים מתעדכן אוטומטית.",
                Extended = "Mode=TwoWay משמש ל-TextBox, CheckBox — המשתמש משנה והנתון ב-ViewModel מתעדכן. UpdateSourceTrigger=PropertyChanged מעדכן בכל הקשה.",
                LessonId = 401, LessonTitle = "4.1 כיווני Binding", LessonPath = "lessons/Unit4/lesson4_1.html", UnitTag = "Unit 4"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "OneWay",
                Definition = "מצב Binding — ViewModel→UI בלבד. שינוי ב-ViewModel מעדכן את ה-UI.",
                Extended = "OneWay משמש ל-TextBlock הצגה בלבד. השינוי רק מכיוון הנתון.",
                LessonId = 401, LessonTitle = "4.1 כיווני Binding", LessonPath = "lessons/Unit4/lesson4_1.html", UnitTag = "Unit 4"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "UpdateSourceTrigger",
                Definition = "מתי ה-ViewModel מתעדכן — LostFocus (ברירת מחדל), PropertyChanged, Explicit.",
                Extended = "PropertyChanged = עדכון בכל הקשה. LostFocus = עדכון כשיוצאים מהשדה.",
                LessonId = 401, LessonTitle = "4.1 כיווני Binding", LessonPath = "lessons/Unit4/lesson4_1.html", UnitTag = "Unit 4"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "IValueConverter",
                Definition = "ממשק להמרת ערך מ-Binding — Convert (ViewModel→UI) ו-ConvertBack (UI→ViewModel).",
                Extended = "BoolToVisibilityConverter, InverseBooleanConverter. נרשם ב-Resources ומשמש ב-Binding.",
                LessonId = 403, LessonTitle = "4.3 IValueConverter", LessonPath = "lessons/Unit4/lesson4_3.html", UnitTag = "Unit 4"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Validation",
                Definition = "אימות נתונים — שגיאות מוצגות ב-UI, כפתור כבוי עד שהכל תקין.",
                Extended = "ValidationRules או Properties כמו HasError. CanExecute של Command מחזיר false כשהנתונים לא תקינים.",
                LessonId = 504, LessonTitle = "5.4 ולידציה", LessonPath = "lessons/Unit5/lesson5_4.html", UnitTag = "Unit 4"
            });

            // ════════════════════════════════════════
            // Unit 5 — MVVM
            // ════════════════════════════════════════
            GlossaryItems.Add(new GlossaryItem {
                Term = "Model",
                Definition = "שכבת הנתונים — מחלקות כמו User, Product. אין לוגיקת UI.",
                Extended = "Model מכיל רק Properties ו-Data. לא מכיר ב-UI. מועדף לבדיקות יחידה.",
                LessonId = 501, LessonTitle = "5.1 מבנה MVVM", LessonPath = "lessons/Unit5/lesson5_1.html", UnitTag = "Unit 5"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "View",
                Definition = "קבצי XAML — הממשק הגרפי. מחובר ל-ViewModel דרך DataContext.",
                Extended = "View מציג נתונים דרך Binding. Code-Behind מינימלי — רק InitializeComponent.",
                LessonId = 501, LessonTitle = "5.1 מבנה MVVM", LessonPath = "lessons/Unit5/lesson5_1.html", UnitTag = "Unit 5"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "ViewModel",
                Definition = "מחבר View ל-Model — Properties, Commands, לוגיקה עסקית.",
                Extended = "ViewModel מכיל Properties שמחוברים ל-UI, RelayCommand לכפתורים, ולוגיקה עסקית.",
                LessonId = 501, LessonTitle = "5.1 מבנה MVVM", LessonPath = "lessons/Unit5/lesson5_1.html", UnitTag = "Unit 5"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "CanExecute",
                Definition = "תנאי הפעלה של Command — כשמחזיר false הכפתור מושבת.",
                Extended = "RaiseCanExecuteChanged מעדכן את WPF כשהCanExecute השתנה.",
                LessonId = 502, LessonTitle = "5.2 ICommand + RelayCommand", LessonPath = "lessons/Unit5/lesson5_2.html", UnitTag = "Unit 5"
            });

            // ════════════════════════════════════════
            // Unit 6 — SQLite & Data
            // ════════════════════════════════════════
            GlossaryItems.Add(new GlossaryItem {
                Term = "schema.sql",
                Definition = "קובץ SQL שמגדיר מבנה טבלאות — CREATE TABLE. רצים בהפעלה ראשונה.",
                Extended = "מכיל CREATE TABLE IF NOT EXISTS. DatabaseService טוען ורץ את הקובץ ב-InitializeDb.",
                LessonId = 601, LessonTitle = "6.1 SQLite מבוא", LessonPath = "lessons/Unit6/lesson6_1.html", UnitTag = "Unit 6"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Connected Mode",
                Definition = "חיבור פתוח ל-DB — Open, ExecuteNonQuery, סגירה. מתאים ל-Insert/Update/Delete.",
                Extended = "using var connection; connection.Open(); cmd.ExecuteNonQuery(); — החיבור נסגר אוטומטית.",
                LessonId = 602, LessonTitle = "6.2 Connected Mode", LessonPath = "lessons/Unit6/lesson6_2.html", UnitTag = "Unit 6"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Disconnected Mode",
                Definition = "טעינת נתונים לרשימה, סגירת החיבור. ExecuteReader + Map לאובייקטים.",
                Extended = "טוענים ל-List/ObservableCollection וסוגרים. נתונים זמינים בלי חיבור פעיל.",
                LessonId = 603, LessonTitle = "6.3 Disconnected Mode", LessonPath = "lessons/Unit6/lesson6_3.html", UnitTag = "Unit 6"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "ExecuteReader",
                Definition = "מריץ SELECT ומחזיר DataReader — קריאת שורות עם Read().",
                Extended = "while (reader.Read()) { list.Add(MapRow(reader)); } — קורא שורה-שורה.",
                LessonId = 603, LessonTitle = "6.3 Disconnected Mode", LessonPath = "lessons/Unit6/lesson6_3.html", UnitTag = "Unit 6"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "ExecuteNonQuery",
                Definition = "מריץ INSERT/UPDATE/DELETE. מחזיר מספר שורות שהושפעו.",
                Extended = "לא מחזיר תוצאות — רק מספר שורות. מתאים לפקודות שינוי נתונים.",
                LessonId = 602, LessonTitle = "6.2 Connected Mode", LessonPath = "lessons/Unit6/lesson6_2.html", UnitTag = "Unit 6"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Parameters",
                Definition = "משתנים מקוממים ב-SQL ($id, $name) — מונע SQL Injection.",
                Extended = "cmd.Parameters.AddWithValue(\"$id\", value) — הערכים מטופלים בבטחה.",
                LessonId = 602, LessonTitle = "6.2 Connected Mode", LessonPath = "lessons/Unit6/lesson6_2.html", UnitTag = "Unit 6"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "CRUD",
                Definition = "Create, Read, Update, Delete — ארבע הפעולות הבסיסיות על נתונים.",
                Extended = "AddItem, GetAllItems, UpdateItem, DeleteItem — מממשים CRUD ב-DatabaseService.",
                LessonId = 604, LessonTitle = "6.4 CRUD מלא", LessonPath = "lessons/Unit6/lesson6_4.html", UnitTag = "Unit 6"
            });

            // ════════════════════════════════════════
            // Unit 7 — הרשאות ואבטחה
            // ════════════════════════════════════════
            GlossaryItems.Add(new GlossaryItem {
                Term = "Role",
                Definition = "תפקיד המשתמש — Guest, User, Admin. תפריט דינמי לפי Role.",
                Extended = "CurrentUser.Role קובע אילו פריטי תפריט מוצגים. Admin רואה ניהול משתמשים.",
                LessonId = 701, LessonTitle = "7.1 תפקידים והרשאות", LessonPath = "lessons/Unit7/lesson7_1.html", UnitTag = "Unit 7"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Hash",
                Definition = "ערך מקודד מהסיסמה — לא ניתן להפוך חזרה. BCrypt מייצר Hash.",
                Extended = "Hash חד-כיווני. BCrypt.HashPassword מייצר; BCrypt.Verify משווה סיסמה לHash.",
                LessonId = 702, LessonTitle = "7.2 BCrypt", LessonPath = "lessons/Unit7/lesson7_2.html", UnitTag = "Unit 7"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Salt",
                Definition = "ערך אקראי שמוסיפים לפני Hashing — מונע Rainbow Tables. BCrypt כולל Salt.",
                Extended = "BCrypt מטפל ב-Salt אוטומטית. אותה סיסמה נותנת Hash שונה בכל הרצה.",
                LessonId = 702, LessonTitle = "7.2 BCrypt", LessonPath = "lessons/Unit7/lesson7_2.html", UnitTag = "Unit 7"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Clean Code",
                Definition = "קוד קריא, מתועד — XML Comments, שמות ברורים, פונקציות קצרות.",
                Extended = "/// summary לתיעוד, פונקציות קטנות, ללא דליפת מידע טכני למשתמש.",
                LessonId = 703, LessonTitle = "7.3 קוד נקי ואבטחה", LessonPath = "lessons/Unit7/lesson7_3.html", UnitTag = "Unit 7"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "Exception Handling",
                Definition = "try-catch — תפיסת שגיאות. לא להציג Stack Trace למשתמש.",
                Extended = "מחזירים null או הודעה כללית. לא חושפים פרטי DB או נתיבים.",
                LessonId = 703, LessonTitle = "7.3 קוד נקי ואבטחה", LessonPath = "lessons/Unit7/lesson7_3.html", UnitTag = "Unit 7"
            });

            // ════════════════════════════════════════
            // Unit 8 — הקמת פרויקט
            // ════════════════════════════════════════
            GlossaryItems.Add(new GlossaryItem {
                Term = "Scaffold",
                Definition = "שלד פרויקט מוכן — מבנה תיקיות, קבצי .csproj, XAML בסיסי.",
                Extended = "YourApp.Wpf הוא scaffold. setup.ps1 משנה שמות. לא להתחיל מאפס.",
                LessonId = 801, LessonTitle = "8.1 פתיחת הסקפולד", LessonPath = "lessons/Unit8/lesson8_1.html", UnitTag = "Unit 8"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "setup.ps1",
                Definition = "סקריפט PowerShell שמשנה את שם הפרויקט — YourApp.Wpf → שם החדש.",
                Extended = "מריצים בתיקיית Scaffold. בוחרים שם — TaskManager.Wpf, LibraryApp.Wpf וכו'.",
                LessonId = 801, LessonTitle = "8.1 פתיחת הסקפולד", LessonPath = "lessons/Unit8/lesson8_1.html", UnitTag = "Unit 8"
            });
            GlossaryItems.Add(new GlossaryItem {
                Term = "End-to-End",
                Definition = "זרימה מלאה — כניסה → Dashboard → מסך נתונים → שמירה/טעינה מה-DB.",
                Extended = "בדיקה שכל הזרימה עובדת: Login, Navigation, DataGrid, Add/Update/Delete.",
                LessonId = 804, LessonTitle = "8.4 חיבור DB מלא", LessonPath = "lessons/Unit8/lesson8_4.html", UnitTag = "Unit 8"
            });
        }

        [RelayCommand]
        private async Task Login()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                StatusMessage = "נא להזין שם משתמש וסיסמה";
                return;
            }

            if (IsRegisterMode && string.IsNullOrEmpty(Email))
            {
                StatusMessage = "נא להזין כתובת אימייל להרשמה";
                return;
            }

            IsBusy = true;
            StatusMessage = IsRegisterMode ? "יוצר חשבון..." : "מתחבר לשרת...";

            try
            {
                if (!await _apiService.IsServerAvailableAsync())
                {
                    StatusMessage = ApiService.ServerUnavailableMessage;
                    return;
                }

                AuthResponse? response = IsRegisterMode
                    ? await _apiService.RegisterAsync(Username, Password, Email, classCode: string.IsNullOrWhiteSpace(ClassCode) ? null : ClassCode.Trim())
                    : await _apiService.LoginAsync(Username, Password);

                if (response != null && response.Success)
                {
                    CurrentUser = response.User;
                    _apiService.CurrentUserId = response.User?.Id;
                    IsLoggedIn = true;
                    IsRegisterMode = false;
                    OnPropertyChanged(nameof(IsAdminMode));
                    await OnLoginSuccess(IsRegisterMode ? "הרשמה הצליחה!" : "התחברת בהצלחה!");
                }
                else
                {
                    StatusMessage = response?.Message ?? "שגיאת מערכת";
                }
            }
            catch (System.Exception)
            {
                StatusMessage = ApiService.ServerUnavailableMessage;
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void Logout()
        {
            IsLoggedIn = false;
            IsAdminView = false;
            IsExternalAuthOpen = false;
            CurrentUser = null;
            _apiService.CurrentUserId = null;
            _adminShellViewModel = null;
            OnPropertyChanged(nameof(AdminShellViewModel));
            Username = string.Empty;
            Password = string.Empty;
            Email = string.Empty;
            StatusMessage = "נא להתחבר למערכת";
        }

        [RelayCommand]
        private void ToggleRegisterMode()
        {
            IsRegisterMode = !IsRegisterMode;
            StatusMessage = IsRegisterMode ? "צור חשבון חדש" : "נא להתחבר למערכת";
        }

        [RelayCommand]
        private void TogglePasswordVisibility()
        {
            IsPasswordVisible = !IsPasswordVisible;
        }

        [RelayCommand]
        private async Task GoogleLogin()
        {
            await InitiateExternalLogin("google");
        }

        [RelayCommand]
        private async Task GitHubLogin()
        {
            await InitiateExternalLogin("github");
        }

        [RelayCommand]
        private async Task MicrosoftLogin()
        {
            await InitiateExternalLogin("azure");
        }

        private async Task InitiateExternalLogin(string provider)
        {
            StatusMessage = $"מתחבר באמצעות {provider}...";
            IsBusy = true;
            try
            {
                var url = await _apiService.GetSocialLoginUrlAsync(provider);
                if (!string.IsNullOrEmpty(url))
                {
                    IsExternalAuthOpen = true;
                    RequestExternalLogin?.Invoke(url);
                }
                else
                {
                    StatusMessage = "שגיאה בקבלת כתובת התחברות";
                    IsBusy = false;
                }
            }
            catch (System.Exception)
            {
                StatusMessage = "שגיאה בתקשורת עם השרת";
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void CloseExternalAuth()
        {
            IsExternalAuthOpen = false;
            IsBusy = false;
            StatusMessage = "התחברות בוטלה";
        }

        [RelayCommand]
        private async Task LoadSyllabus()
        {
            try
            {
                var syllabus = await _apiService.GetSyllabusAsync();
                if (syllabus != null && syllabus.Count > 0)
                {
                    Chapters.Clear();
                    foreach (var chapter in syllabus)
                    {
                        Chapters.Add(chapter);
                    }
                    return;
                }
            }
            catch (System.Exception)
            {
                // API failed, falling back to local data
            }

            LoadFallbackSyllabus();
            StatusMessage = "הסילבוס נטען מהזכרון (שרת לא זמין)";
        }

        private void LoadFallbackSyllabus()
        {
            Chapters.Clear();

            // Unit 1 — יסודות WPF
            var unit1 = new Chapter { Id = 1, Name = "יחידה 1: יסודות ה-WPF" };
            unit1.Lessons.Add(new Lesson { Id = 101, Title = "1.1 מבוא וארכיטקטורה", ContentPath = "lessons/Unit1/lesson1_1.html" });
            unit1.Lessons.Add(new Lesson { Id = 102, Title = "1.2 עבודה עם Visual Studio", ContentPath = "lessons/Unit1/lesson1_2.html" });
            unit1.Lessons.Add(new Lesson { Id = 103, Title = "1.3 מושגי יסוד ב-XAML", ContentPath = "lessons/Unit1/lesson1_3.html" });

            // Unit 2 — Layout & Design
            var unit2 = new Chapter { Id = 2, Name = "יחידה 2: פריסה ועיצוב (Layout)" };
            unit2.Lessons.Add(new Lesson { Id = 200, Title = "2.0 Layout — מבוא", ContentPath = "lessons/Unit2/lesson2_0.html" });
            unit2.Lessons.Add(new Lesson { Id = 201, Title = "2.1 Grid Panel — שורות ועמודות", ContentPath = "lessons/Unit2/lesson2_1.html" });
            unit2.Lessons.Add(new Lesson { Id = 202, Title = "2.2 DockPanel — שלד האפליקציה", ContentPath = "lessons/Unit2/lesson2_2.html" });
            unit2.Lessons.Add(new Lesson { Id = 203, Title = "2.3 Styles & Resources — עיצוב אחיד", ContentPath = "lessons/Unit2/lesson2_3.html" });
            unit2.Lessons.Add(new Lesson { Id = 204, Title = "2.4 Margin, Padding & כלל ה-8", ContentPath = "lessons/Unit2/lesson2_4.html" });
            unit2.Lessons.Add(new Lesson { Id = 205, Title = "2.5 Alignment — יישור רכיבים", ContentPath = "lessons/Unit2/lesson2_5.html" });
            unit2.Lessons.Add(new Lesson { Id = 206, Title = "🎮 סימולטור Layout", ContentPath = "simulators/layout_sandbox.html" });

            // Unit 3 — Styles & Resources
            var unit3 = new Chapter { Id = 3, Name = "יחידה 3: Styles & Resources" };
            unit3.Lessons.Add(new Lesson { Id = 301, Title = "3.1 StaticResource לעומת DynamicResource", ContentPath = "lessons/Unit3/lesson3_1.html" });
            unit3.Lessons.Add(new Lesson { Id = 302, Title = "3.2 Styles גלובליים + ControlTemplate", ContentPath = "lessons/Unit3/lesson3_2.html" });
            unit3.Lessons.Add(new Lesson { Id = 303, Title = "3.3 Dark/Light Mode + ResourceDictionary", ContentPath = "lessons/Unit3/lesson3_3.html" });
            unit3.Lessons.Add(new Lesson { Id = 304, Title = "3.4 פונטים + אייקונים", ContentPath = "lessons/Unit3/lesson3_4.html" });
            unit3.Lessons.Add(new Lesson { Id = 306, Title = "🎮 סימולטור Styles & Resources", ContentPath = "simulators/styles_resources_simulator.html" });

            // Unit 4 — Data Binding
            var unit4 = new Chapter { Id = 4, Name = "יחידה 4: Data Binding" };
            unit4.Lessons.Add(new Lesson { Id = 401, Title = "4.1 כיווני Binding (TwoWay/OneWay)", ContentPath = "lessons/Unit4/lesson4_1.html" });
            unit4.Lessons.Add(new Lesson { Id = 402, Title = "4.2 INotifyPropertyChanged + BaseViewModel", ContentPath = "lessons/Unit4/lesson4_2.html" });
            unit4.Lessons.Add(new Lesson { Id = 403, Title = "4.3 IValueConverter", ContentPath = "lessons/Unit4/lesson4_3.html" });
            unit4.Lessons.Add(new Lesson { Id = 404, Title = "4.4 ObservableCollection + DataGrid", ContentPath = "lessons/Unit4/lesson4_4.html" });
            unit4.Lessons.Add(new Lesson { Id = 405, Title = "🎮 סימולטור Binding", ContentPath = "simulators/binding_simulator.html" });
            unit4.Lessons.Add(new Lesson { Id = 406, Title = "🎮 סימולטור Converter", ContentPath = "simulators/converter_simulator.html" });
            unit4.Lessons.Add(new Lesson { Id = 407, Title = "🎮 סימולטור Validation", ContentPath = "simulators/validation_simulator.html" });
            unit4.Lessons.Add(new Lesson { Id = 408, Title = "🎮 סימולטור סיכום Data Binding", ContentPath = "simulators/data_binding_summary_simulator.html" });

            // Unit 5 — MVVM
            var unit5 = new Chapter { Id = 5, Name = "יחידה 5: MVVM" };
            unit5.Lessons.Add(new Lesson { Id = 501, Title = "5.1 מבנה MVVM", ContentPath = "lessons/Unit5/lesson5_1.html" });
            unit5.Lessons.Add(new Lesson { Id = 502, Title = "5.2 ICommand + RelayCommand", ContentPath = "lessons/Unit5/lesson5_2.html" });
            unit5.Lessons.Add(new Lesson { Id = 503, Title = "5.3 NavigationService", ContentPath = "lessons/Unit5/lesson5_3.html" });
            unit5.Lessons.Add(new Lesson { Id = 504, Title = "5.4 ולידציה + כפתור Disabled", ContentPath = "lessons/Unit5/lesson5_4.html" });
            unit5.Lessons.Add(new Lesson { Id = 506, Title = "🎮 סימולטור MVVM", ContentPath = "simulators/mvvm_simulator.html" });

            // Unit 6 — Data & SQLite
            var unit6 = new Chapter { Id = 6, Name = "יחידה 6: Data & SQLite" };
            unit6.Lessons.Add(new Lesson { Id = 601, Title = "6.1 SQLite מבוא", ContentPath = "lessons/Unit6/lesson6_1.html" });
            unit6.Lessons.Add(new Lesson { Id = 602, Title = "6.2 Connected Mode", ContentPath = "lessons/Unit6/lesson6_2.html" });
            unit6.Lessons.Add(new Lesson { Id = 603, Title = "6.3 Disconnected Mode", ContentPath = "lessons/Unit6/lesson6_3.html" });
            unit6.Lessons.Add(new Lesson { Id = 604, Title = "6.4 CRUD מלא ב-AdminDashboard", ContentPath = "lessons/Unit6/lesson6_4.html" });

            // Unit 7 — Auth & Security
            var unit7 = new Chapter { Id = 7, Name = "יחידה 7: הרשאות ואבטחה" };
            unit7.Lessons.Add(new Lesson { Id = 701, Title = "7.1 תפקידים והרשאות", ContentPath = "lessons/Unit7/lesson7_1.html" });
            unit7.Lessons.Add(new Lesson { Id = 702, Title = "7.2 BCrypt והצפנת סיסמאות", ContentPath = "lessons/Unit7/lesson7_2.html" });
            unit7.Lessons.Add(new Lesson { Id = 703, Title = "7.3 קוד נקי ואבטחה", ContentPath = "lessons/Unit7/lesson7_3.html" });

            // Unit 8 — הקמת פרויקט התלמיד
            var unit8 = new Chapter { Id = 8, Name = "יחידה 8: הקמת פרויקט התלמיד" };
            unit8.Lessons.Add(new Lesson { Id = 801, Title = "8.1 פתיחת הסקפולד והכנת הסביבה", ContentPath = "lessons/Unit8/lesson8_1.html" });
            unit8.Lessons.Add(new Lesson { Id = 802, Title = "8.2 מיפוי תיקיות ושלד מסכים", ContentPath = "lessons/Unit8/lesson8_2.html" });
            unit8.Lessons.Add(new Lesson { Id = 803, Title = "8.3 העתקה חכמה מה-Demo", ContentPath = "lessons/Unit8/lesson8_3.html" });
            unit8.Lessons.Add(new Lesson { Id = 804, Title = "8.4 חיבור DB והרצת פרויקט מלא", ContentPath = "lessons/Unit8/lesson8_4.html" });

            Chapters.Add(unit1);
            Chapters.Add(unit2);
            Chapters.Add(unit3);
            Chapters.Add(unit4);
            Chapters.Add(unit5);
            Chapters.Add(unit6);
            Chapters.Add(unit7);
            Chapters.Add(unit8);
        }

        [RelayCommand]
        private void SelectLesson(Lesson lesson)
        {
            CurrentLesson = lesson;
            StatusMessage = $"שיעור נוכחי: {lesson.Title}";
        }

        [RelayCommand]
        private void NavigateNext()
        {
            var allLessons = GetAllLessons();
            if (allLessons.Count == 0) return;

            if (CurrentLesson == null)
            {
                // From Dashboard, go to first lesson
                SelectLesson(allLessons[0]);
                return;
            }
            
            var index = allLessons.FindIndex(l => l.Id == CurrentLesson.Id);
            if (index >= 0 && index < allLessons.Count - 1)
            {
                SelectLesson(allLessons[index + 1]);
            }
            else if (index >= 0 && index == allLessons.Count - 1)
            {
                StatusMessage = "🎉 אין עוד שיעורים בשלב זה — סיימת את כל התוכן הזמין!";
            }
        }

        [RelayCommand]
        private void NavigatePrevious()
        {
            var allLessons = GetAllLessons();
            if (allLessons.Count == 0) return;

            if (CurrentLesson == null) return;

            var index = allLessons.FindIndex(l => l.Id == CurrentLesson.Id);
            if (index > 0)
            {
                SelectLesson(allLessons[index - 1]);
            }
            else if (index == 0)
            {
                // From first lesson, go back to dashboard
                NavigateToDashboardCommand.Execute(null);
            }
        }

        [RelayCommand]
        private async Task NavigateToDashboard()
        {
            CurrentLesson = null;
            await LoadDashboard();
        }

        [RelayCommand]
        public async Task OnLoginSuccess(string message)
        {
            StatusMessage = message;
            await LoadSyllabus();
            await LoadDashboard();
        }

        /// <summary>מטפל בחזרת כניסה חיצונית — מפענח את ה-URL, קורא לשרת, ומעדכן CurrentUser.</summary>
        public async Task OnExternalLoginCallback(string url)
        {
            var token = UrlTokenExtractor.ExtractAccessToken(url);
            if (string.IsNullOrEmpty(token))
            {
                StatusMessage = "לא נמצא טוקן באישור";
                return;
            }
            try
            {
                var response = await _apiService.ExternalCallbackWithTokenAsync(token);
                if (response != null && response.Success && response.User != null)
                {
                    CurrentUser = response.User;
                    _apiService.CurrentUserId = response.User.Id;
                    IsLoggedIn = true;
                    StatusMessage = "התחברת בהצלחה";
                    await OnLoginSuccess("התחברת בהצלחה באמצעות ספק חיצוני!");
                }
                else
                    StatusMessage = response?.Message ?? "שגיאה באימות";
            }
            catch { StatusMessage = "שגיאת תקשורת"; }
        }

        [RelayCommand]
        private void ResetProgress()
        {
            _completedLessonIds.Clear();
            SaveCompletedLessons();
            StatusMessage = "התקדמות אופסה";
        }

        [RelayCommand]
        private void ToggleTheme()
        {
            IsDarkMode = !IsDarkMode;
            var resources = System.Windows.Application.Current.Resources;

            string bgColor, panelColor, borderColor, mainTextColor, dimTextColor;

            if (IsDarkMode)
            {
                bgColor = "#020617";
                panelColor = "#0F172A";
                borderColor = "#1E293B";
                mainTextColor = "#F8FAFC";
                dimTextColor = "#CBD5E1";
            }
            else
            {
                bgColor = "#F1F5F9";
                panelColor = "#FFFFFF";
                borderColor = "#CBD5E1";
                mainTextColor = "#0F172A";
                dimTextColor = "#475569";
            }

            // Update Colors
            resources["BgColor"] = System.Windows.Media.ColorConverter.ConvertFromString(bgColor);
            resources["PanelBgColor"] = System.Windows.Media.ColorConverter.ConvertFromString(panelColor);
            resources["BorderColor"] = System.Windows.Media.ColorConverter.ConvertFromString(borderColor);
            resources["TextMainColor"] = System.Windows.Media.ColorConverter.ConvertFromString(mainTextColor);
            resources["TextDimColor"] = System.Windows.Media.ColorConverter.ConvertFromString(dimTextColor);

            // CRITICAL: Update Brushes directly to force UI refresh
            resources["BgBrush"] = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)resources["BgColor"]);
            resources["PanelBgBrush"] = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)resources["PanelBgColor"]);
            resources["BorderBrush"] = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)resources["BorderColor"]);
            resources["TextMainBrush"] = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)resources["TextMainColor"]);
            resources["TextDimBrush"] = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)resources["TextDimColor"]);
        }

        private List<Lesson> GetAllLessons()
        {
            var list = new List<Lesson>();
            foreach (var chapter in Chapters)
            {
                foreach (var lesson in chapter.Lessons)
                {
                    list.Add(lesson);
                }
            }
            return list;
        }

        private async Task LoadDashboard()
        {
            // Trigger navigation to dashboard in the view
            RequestDashboardNavigation?.Invoke();
            await Task.CompletedTask;
        }

        public event Action? RequestDashboardNavigation;
    }
}
