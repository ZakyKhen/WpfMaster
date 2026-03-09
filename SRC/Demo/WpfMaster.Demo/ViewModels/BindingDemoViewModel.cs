using WpfMaster.Demo.Helpers;
using WpfMaster.Demo.Services;

namespace WpfMaster.Demo.ViewModels
{
    /// <summary>ViewModel לדף הדגמת Data Binding — כל 4 סוגי Binding בדף ייעודי</summary>
    public class BindingDemoViewModel : BaseViewModel
    {
        // ===== בחירת סוג Binding פעיל =====
        private string _selectedMode = "TwoWay";
        public string SelectedMode
        {
            get => _selectedMode;
            set
            {
                SetProperty(ref _selectedMode, value);
                OnPropertyChanged(nameof(ShowTwoWay));
                OnPropertyChanged(nameof(ShowOneWay));
                OnPropertyChanged(nameof(ShowOneTime));
                OnPropertyChanged(nameof(ShowOneWayToSource));
                OnPropertyChanged(nameof(ModeDescription));
                OnPropertyChanged(nameof(ModeCode));
            }
        }

        public bool ShowTwoWay         => SelectedMode == "TwoWay";
        public bool ShowOneWay         => SelectedMode == "OneWay";
        public bool ShowOneTime        => SelectedMode == "OneTime";
        public bool ShowOneWayToSource => SelectedMode == "OneWayToSource";

        // ===== תיאור ודוגמת קוד לפי מצב נבחר =====
        public string ModeDescription => SelectedMode switch
        {
            "TwoWay" =>
                "שני שדות טקסט כתובים לאותו Property ב-ViewModel.\n" +
                "שינוי בכל אחד — מיד מתעדכן השני.\n" +
                "כיוון: UI ↔ ViewModel ↔ UI",
            "OneWay" =>
                "רק ה-ViewModel יכול לשנות את הערך.\n" +
                "ה-UI מציג אבל לא כותב חזרה.\n" +
                "כיוון: ViewModel → UI",
            "OneTime" =>
                "הערך נקרא פעם אחת בלבד — בטעינה.\n" +
                "גם אם ה-ViewModel ישתנה, ה-UI לא יתעדכן.\n" +
                "כיוון: ViewModel → UI × 1",
            "OneWayToSource" =>
                "ה-UI שולח ל-ViewModel אבל לא מקבל חזרה.\n" +
                "ה-ViewModel לא יכול לאפס את תוכן השדה.\n" +
                "כיוון: UI → ViewModel",
            _ => string.Empty
        };

        public string ModeCode => SelectedMode switch
        {
            "TwoWay" =>
                "Text=\"{Binding MyText,\n  Mode=TwoWay,\n  UpdateSourceTrigger=PropertyChanged}\"",
            "OneWay" =>
                "Text=\"{Binding MyText,\n  Mode=OneWay}\"",
            "OneTime" =>
                "Text=\"{Binding MyText,\n  Mode=OneTime}\"",
            "OneWayToSource" =>
                "Text=\"{Binding MyText,\n  Mode=OneWayToSource,\n  UpdateSourceTrigger=PropertyChanged}\"",
            _ => string.Empty
        };

        // ===== TwoWay Demo =====
        private string _twoWayText = "ערוך אותי!";
        public string TwoWayText
        {
            get => _twoWayText;
            set => SetProperty(ref _twoWayText, value);
        }

        // ===== OneWay Demo =====
        private string _oneWayText;
        public string OneWayText
        {
            get => _oneWayText;
            private set => SetProperty(ref _oneWayText, value);
        }
        public RelayCommand UpdateOneWayCommand { get; }

        // ===== OneTime Demo =====
        public string OneTimeValue { get; } = DateTime.Now.ToString("HH:mm:ss — dd/MM/yyyy");

        // ===== OneWayToSource Demo =====
        private string _sourceText = string.Empty;
        public string SourceText
        {
            get => _sourceText;
            set => SetProperty(ref _sourceText, value);
        }

        // ===== Commands =====
        public RelayCommand<string> SelectModeCommand { get; }

        public BindingDemoViewModel()
        {
            _oneWayText = $"נטען ב- {DateTime.Now:HH:mm:ss}";

            SelectModeCommand = new RelayCommand<string>(mode =>
            {
                if (mode != null) SelectedMode = mode;
            });

            UpdateOneWayCommand = new RelayCommand(() =>
                OneWayText = $"עודכן ב- {DateTime.Now:HH:mm:ss}");
        }
    }
}
