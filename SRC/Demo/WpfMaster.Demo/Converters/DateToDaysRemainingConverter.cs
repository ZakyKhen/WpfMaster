using System.Globalization;
using System.Windows.Data;

namespace WpfMaster.Demo.Converters
{
    /// <summary>ממיר DateTime למחרוזת "נותרו X ימים" / "פג תוקף"</summary>
    public class DateToDaysRemainingConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not DateTime date) return "—";

            int days = (date - DateTime.Today).Days;
            return days switch
            {
                < 0  => "⛔ פג תוקף!",
                0    => "⚠️ היום!",
                1    => "⚠️ מחר",
                <= 7 => $"🟡 נותרו {days} ימים",
                _    => $"✅ נותרו {days} ימים"
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }
}
