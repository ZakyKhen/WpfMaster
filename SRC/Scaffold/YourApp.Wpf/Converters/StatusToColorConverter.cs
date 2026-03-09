// ╔══════════════════════════════════════════════════════════╗
// ║  StatusToColorConverter.cs — מוכן לשימוש                ║
// ║  תפקיד: מחרוזת סטטוס → צבע ויזואלי                     ║
// ║  "active"→ירוק  "warning"→כתום  "expired/error"→אדום    ║
// ║  ראה שיעור 4.3 — IValueConverter                        ║
// ╚══════════════════════════════════════════════════════════╝

using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace YourApp.Wpf.Converters
{
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value?.ToString() switch
            {
                "active"  => new SolidColorBrush(Color.FromRgb(0,   184, 148)),  // ירוק
                "warning" => new SolidColorBrush(Color.FromRgb(253, 203, 110)),  // כתום
                "expired" => new SolidColorBrush(Color.FromRgb(214, 48,  49)),   // אדום
                "error"   => new SolidColorBrush(Color.FromRgb(214, 48,  49)),   // אדום
                _         => new SolidColorBrush(Colors.Gray)
            };

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }
}
