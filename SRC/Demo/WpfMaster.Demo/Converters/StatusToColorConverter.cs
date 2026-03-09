using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace WpfMaster.Demo.Converters
{
    /// <summary>ממיר מחרוזת סטטוס לצבע: active=ירוק, warning=כתום, expired/error=אדום</summary>
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value?.ToString() switch
            {
                "active"  => new SolidColorBrush(Color.FromRgb(0, 184, 148)),
                "warning" => new SolidColorBrush(Color.FromRgb(253, 203, 110)),
                "expired" => new SolidColorBrush(Color.FromRgb(214, 48, 49)),
                "error"   => new SolidColorBrush(Color.FromRgb(214, 48, 49)),
                _         => new SolidColorBrush(Colors.Gray)
            };

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }
}
