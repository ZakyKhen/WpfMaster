// ╔══════════════════════════════════════════════════════════╗
// ║  BaseViewModel.cs — מוכן לשימוש                         ║
// ║  תפקיד: תשתית INotifyPropertyChanged לכל ViewModel      ║
// ║  הערה: אל תשנה קובץ זה — כל ViewModel יורש ממנו        ║
// ║  ראה שיעור 4.2 — INotifyPropertyChanged + BaseViewModel ║
// ╚══════════════════════════════════════════════════════════╝

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace YourApp.Wpf.ViewModels
{
    /// <summary>מחלקת בסיס לכל ViewModel — מממשת INotifyPropertyChanged פעם אחת</summary>
    public class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>הפעל PropertyChanged — המסך יתעדכן אוטומטית</summary>
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        /// <summary>מגדיר ערך ומפעיל PropertyChanged רק אם הערך השתנה</summary>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(name);
            return true;
        }
    }
}
