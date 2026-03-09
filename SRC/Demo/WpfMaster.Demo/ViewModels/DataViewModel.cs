using System.Collections.ObjectModel;
using System.Windows;
using WpfMaster.Demo.Helpers;
using WpfMaster.Demo.Models;
using WpfMaster.Demo.Services;

namespace WpfMaster.Demo.ViewModels
{
    public class DataViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;

        private string _searchText = string.Empty;
        private string _selectedCategory = "הכל";
        private InventoryItem? _selectedItem;

        private string _formName     = string.Empty;
        private string _formCategory = string.Empty;
        private string _formPrice    = "0";
        private string _formQuantity = "0";
        private string _formStatus   = "active";
        private bool _isEditMode;

        private ObservableCollection<InventoryItem> _items         = new();
        private ObservableCollection<InventoryItem> _filteredItems = new();
        private ObservableCollection<string>        _categories    = new() { "הכל" };

        public ObservableCollection<InventoryItem> Items
        {
            get => _items;
            private set => SetProperty(ref _items, value);
        }

        public ObservableCollection<InventoryItem> FilteredItems
        {
            get => _filteredItems;
            private set => SetProperty(ref _filteredItems, value);
        }

        public ObservableCollection<string> Categories
        {
            get => _categories;
            private set => SetProperty(ref _categories, value);
        }

        public ObservableCollection<string> StatusOptions { get; } = new() { "active", "warning", "expired" };

        public string SearchText
        {
            get => _searchText;
            set { SetProperty(ref _searchText, value); ApplyFilter(); }
        }

        public string SelectedCategory
        {
            get => _selectedCategory;
            set { SetProperty(ref _selectedCategory, value); ApplyFilter(); }
        }

        public InventoryItem? SelectedItem
        {
            get => _selectedItem;
            set { SetProperty(ref _selectedItem, value); EditItemCommand.RaiseCanExecuteChanged(); DeleteItemCommand.RaiseCanExecuteChanged(); }
        }

        public string FormName     { get => _formName;     set { SetProperty(ref _formName, value);     SaveCommand.RaiseCanExecuteChanged(); } }
        public string FormCategory { get => _formCategory; set => SetProperty(ref _formCategory, value); }
        public string FormPrice    { get => _formPrice;    set => SetProperty(ref _formPrice, value); }
        public string FormQuantity { get => _formQuantity; set => SetProperty(ref _formQuantity, value); }
        public string FormStatus   { get => _formStatus;   set => SetProperty(ref _formStatus, value); }
        public bool    IsEditMode   { get => _isEditMode;   set { SetProperty(ref _isEditMode, value); OnPropertyChanged(nameof(FormTitle)); } }

        public string FormTitle => IsEditMode ? "עריכת פריט" : "הוספת פריט";

        public RelayCommand AddItemCommand    { get; }
        public RelayCommand EditItemCommand   { get; }
        public RelayCommand DeleteItemCommand { get; }
        public RelayCommand SaveCommand       { get; }
        public RelayCommand CancelCommand     { get; }

        public DataViewModel(DatabaseService db)
        {
            _db = db;

            AddItemCommand    = new RelayCommand(execute: StartAdd);
            EditItemCommand   = new RelayCommand(execute: StartEdit, canExecute: () => SelectedItem != null);
            DeleteItemCommand = new RelayCommand(execute: ConfirmDelete, canExecute: () => SelectedItem != null);
            SaveCommand       = new RelayCommand(execute: Save, canExecute: () => !string.IsNullOrWhiteSpace(FormName));
            CancelCommand     = new RelayCommand(execute: ClearForm);

            SeedDemoData();
            LoadItems();
        }

        /// <summary>נקרא בכל חזרה לעמוד — מרענן מה-DB</summary>
        public void Refresh() => LoadItems();

        private void LoadItems()
        {
            var allItems = _db.GetAllItems();

            // החלפת ה-Collection כולה — מאלצת את ה-DataGrid להתעדכן
            Items = new ObservableCollection<InventoryItem>(allItems);

            var cats = new ObservableCollection<string> { "הכל" };
            foreach (var cat in allItems.Select(i => i.Category).Distinct())
                cats.Add(cat);
            Categories = cats;

            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var filtered = Items.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
                filtered = filtered.Where(i =>
                    i.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    i.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

            if (SelectedCategory != "הכל")
                filtered = filtered.Where(i => i.Category == SelectedCategory);

            // החלפת ה-Collection — מאלצת את ה-DataGrid להתרענן מיד
            FilteredItems = new ObservableCollection<InventoryItem>(filtered);
        }

        private void StartAdd()
        {
            IsEditMode   = false;
            SelectedItem = null;
            ClearForm();
        }

        private void StartEdit()
        {
            if (SelectedItem == null) return;
            IsEditMode   = true;
            FormName     = SelectedItem.Name;
            FormCategory = SelectedItem.Category;
            FormPrice    = SelectedItem.Price.ToString();
            FormQuantity = SelectedItem.Quantity.ToString();
            FormStatus   = SelectedItem.Status;
        }

        private void ConfirmDelete()
        {
            if (SelectedItem == null) return;
            var res = MessageBox.Show($"למחוק את \"{SelectedItem.Name}\"?", "אישור מחיקה",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (res == MessageBoxResult.Yes)
            {
                _db.DeleteItem(SelectedItem.Id);
                LoadItems();
                ClearForm();
            }
        }

        private void Save()
        {
            decimal price    = decimal.TryParse(FormPrice,    out var p) ? p : 0;
            int     quantity = int.TryParse(FormQuantity,     out var q) ? q : 0;

            if (IsEditMode && SelectedItem != null)
            {
                SelectedItem.Name     = FormName;
                SelectedItem.Category = FormCategory;
                SelectedItem.Price    = price;
                SelectedItem.Quantity = quantity;
                SelectedItem.Status   = FormStatus;
                _db.UpdateItem(SelectedItem);
            }
            else
            {
                _db.AddItem(new InventoryItem
                {
                    Name     = FormName,
                    Category = string.IsNullOrWhiteSpace(FormCategory) ? "כללי" : FormCategory,
                    Price    = price,
                    Quantity = quantity,
                    Status   = FormStatus
                });
            }
            LoadItems();
            ClearForm();
        }

        private void ClearForm()
        {
            IsEditMode   = false;
            FormName     = string.Empty;
            FormCategory = string.Empty;
            FormPrice    = "0";
            FormQuantity = "0";
            FormStatus   = "active";
            SelectedItem = null;
        }

        private void SeedDemoData()
        {
            if (_db.GetAllItems().Count > 0) return;
            _db.AddItem(new InventoryItem { Name = "מחשב נייד", Category = "אלקטרוניקה", Price = 3500, Quantity = 15, Status = "active" });
            _db.AddItem(new InventoryItem { Name = "כיסא משרדי", Category = "ריהוט", Price = 850, Quantity = 3, Status = "warning" });
            _db.AddItem(new InventoryItem { Name = "מקלדת", Category = "אלקטרוניקה", Price = 220, Quantity = 0, Status = "expired" });
            _db.AddItem(new InventoryItem { Name = "שולחן עבודה", Category = "ריהוט", Price = 1200, Quantity = 8, Status = "active" });
            _db.AddItem(new InventoryItem { Name = "עכבר אלחוטי", Category = "אלקטרוניקה", Price = 150, Quantity = 25, Status = "active" });
        }
    }
}
