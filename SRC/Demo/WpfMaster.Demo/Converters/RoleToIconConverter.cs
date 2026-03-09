using System.Globalization;
using System.Windows.Data;

namespace WpfMaster.Demo.Converters
{
    /// <summary>ממיר תפקיד לאייקון: Admin=👑, User=👤, Guest=👁️</summary>
    public class RoleToIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value?.ToString() switch
            {
                "Admin" => "👑",
                "Guest" => "👁️",
                _       => "👤"
            };

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }
}
