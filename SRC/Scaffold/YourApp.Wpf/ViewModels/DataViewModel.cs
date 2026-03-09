// ╔══════════════════════════════════════════════════════════╗
// ║  DataViewModel.cs                                        ║
// ║  תפקיד: ניהול המסך הראשי של הנתונים — CRUD + חיפוש     ║
// ╚══════════════════════════════════════════════════════════╝

// ═══ מה יש לממש בקובץ זה ═══
// [1] ObservableCollection<YourModel> לרשימה
// [2] Properties לטופס הוספה/עריכה (FormName, FormStatus...)
// [3] SearchText — מפעיל ApplyFilter() בכל שינוי
// [4] LoadItems() — טוען מה-DB ל-Items
// [5] ApplyFilter() — מסנן לפי SearchText
// [6] Save() — הוספה או עריכה לפי IsEditMode
// [7] Delete() — מחיקה עם אישור
// [8] StartEdit() — מילוי הטופס לעריכה
// [9] CancelEdit() — ניקוי הטופס
// ראה שיעורים: 4.4 (ObservableCollection), 6.2+6.3 (CRUD), 5.4 (ולידציה)

using System.Collections.ObjectModel;
using YourApp.Wpf.Helpers;
using YourApp.Wpf.Models;
using YourApp.Wpf.Services;

namespace YourApp.Wpf.ViewModels
{
    public class DataViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;

        // ─── [1] ObservableCollection ──────────────────────────
        // ⚠️ חשוב: להחלפת instance כדי לרענן DataGrid
        // אל תשתמש ב-Items.Clear() + Items.Add()
        // במקום: Items = new ObservableCollection<YourModel>(data)
        private ObservableCollection<YourModel> _items = new();
        public ObservableCollection<YourModel> Items
        {
            get => _items;
            set => SetProperty(ref _items, value);
        }

        private ObservableCollection<YourModel> _filteredItems = new();
        public ObservableCollection<YourModel> FilteredItems
        {
            get => _filteredItems;
            set => SetProperty(ref _filteredItems, value);
        }

        // ─── [3] חיפוש ────────────────────────────────────────
        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set { SetProperty(ref _searchText, value); ApplyFilter(); }
        }

        // ─── [2] שדות טופס ────────────────────────────────────
        // TODO Unit 2: הוסף Properties לכל שדה בטופס
        // דפוס:
        //   private string _formName = string.Empty;
        //   public string FormName
        //   { get => _formName; set => SetProperty(ref _formName, value); }
        public string FormName   { get; set; } = string.Empty; // ← החלף בדפוס
        public string FormStatus { get; set; } = "active";     // ← הוסף שדות לפי המודל

        // TODO: הוסף שדות נוספים לפי YourModel שלך

        // מצב עריכה
        private bool _isEditMode;
        public bool IsEditMode
        {
            get => _isEditMode;
            set { SetProperty(ref _isEditMode, value); OnPropertyChanged(nameof(FormTitle)); }
        }
        public string FormTitle => IsEditMode ? "עריכת רשומה" : "הוספת רשומה חדשה";

        private YourModel? _selectedItem;
        public YourModel? SelectedItem
        {
            get => _selectedItem;
            set => SetProperty(ref _selectedItem, value);
        }

        // ─── Commands ──────────────────────────────────────────
        public RelayCommand SaveCommand   { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand EditCommand   { get; }
        public RelayCommand CancelCommand { get; }

        public DataViewModel(DatabaseService db)
        {
            _db = db;

            // TODO Unit 3: אתחל כל Command עם execute ו-canExecute
            // SaveCommand   = new RelayCommand(Save,       CanSave);
            // DeleteCommand = new RelayCommand(Delete,     () => SelectedItem != null);
            // EditCommand   = new RelayCommand(StartEdit,  () => SelectedItem != null);
            // CancelCommand = new RelayCommand(CancelEdit);
            SaveCommand   = null!;
            DeleteCommand = null!;
            EditCommand   = null!;
            CancelCommand = null!;

            LoadItems();
        }

        public void Refresh() => LoadItems();

        // ─── [4] טעינת נתונים ─────────────────────────────────
        private void LoadItems()
        {
            // TODO Unit 4:
            // var allItems = _db.GetAllItems();
            // Items        = new ObservableCollection<YourModel>(allItems);
            // FilteredItems = new ObservableCollection<YourModel>(allItems);
            // ראה שיעור 6.3 — Disconnected Mode
        }

        // ─── [5] סינון ────────────────────────────────────────
        private void ApplyFilter()
        {
            // TODO Unit 4:
            // var filtered = string.IsNullOrWhiteSpace(SearchText)
            //     ? _db.GetAllItems()
            //     : _db.SearchItems(SearchText);
            // FilteredItems = new ObservableCollection<YourModel>(filtered);
        }

        // ─── [6] שמירה ────────────────────────────────────────
        private bool CanSave() =>
            !string.IsNullOrWhiteSpace(FormName); // TODO: הוסף תנאים לפי הפרויקט

        private void Save()
        {
            // TODO Unit 4:
            // if (IsEditMode && SelectedItem != null)
            // {
            //     SelectedItem.Name   = FormName;
            //     SelectedItem.Status = FormStatus;
            //     _db.UpdateItem(SelectedItem);
            // }
            // else
            // {
            //     var newItem = new YourModel { Name = FormName, Status = FormStatus };
            //     _db.AddItem(newItem);
            // }
            // CancelEdit();
            // LoadItems();  ← רענן את הרשימה!
            throw new NotImplementedException("TODO Unit 4: ממש Save");
        }

        // ─── [7] מחיקה ────────────────────────────────────────
        private void Delete()
        {
            // TODO:
            // if (SelectedItem == null) return;
            // var result = MessageBox.Show("האם למחוק?", "אישור", MessageBoxButton.YesNo);
            // if (result == MessageBoxResult.Yes)
            // {
            //     _db.DeleteItem(SelectedItem.Id);
            //     LoadItems();
            // }
            throw new NotImplementedException("TODO: ממש Delete");
        }

        // ─── [8+9] עריכה וביטול ───────────────────────────────
        private void StartEdit()
        {
            // TODO: מלא את שדות הטופס מה-SelectedItem
            // FormName   = SelectedItem!.Name;
            // FormStatus = SelectedItem.Status;
            // IsEditMode = true;
        }

        private void CancelEdit()
        {
            // TODO: נקה את שדות הטופס
            // FormName   = string.Empty;
            // FormStatus = "active";
            // IsEditMode = false;
            // SelectedItem = null;
        }
    }
}
