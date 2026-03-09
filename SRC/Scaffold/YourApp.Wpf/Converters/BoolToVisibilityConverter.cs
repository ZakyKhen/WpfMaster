// ╔══════════════════════════════════════════════════════════╗
// ║  BoolToVisibilityConverter.cs — מוכן לשימוש             ║
// ║  תפקיד: true → Visible, false → Collapsed               ║
// ║  שימוש: הצגת/הסתרת הודעות שגיאה, אלמנטים תנאיים        ║
// ║  ראה שיעור 4.3 — IValueConverter                        ║
// ╚══════════════════════════════════════════════════════════╝

using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace YourApp.Wpf.Converters
{
    /// <summary>ממיר bool ל-Visibility: true → Visible, false → Collapsed</summary>
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is true ? Visibility.Visible : Visibility.Collapsed;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is Visibility.Visible;
    }

    /// <summary>הפוך: true → Collapsed, false → Visible</summary>
    public class InverseBoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is true ? Visibility.Collapsed : Visibility.Visible;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is Visibility.Collapsed;
    }
}
