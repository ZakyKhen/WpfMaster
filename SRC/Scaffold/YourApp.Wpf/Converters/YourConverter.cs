// ╔══════════════════════════════════════════════════════════╗
// ║  YourConverter.cs — TODO: ממש Converter ייעודי          ║
// ║  תפקיד: המרת ערך ב-ViewModel לצגה ויזואלית ב-View       ║
// ║  ראה שיעור 4.3 — IValueConverter                        ║
// ╚══════════════════════════════════════════════════════════╝

// TODO Unit 5: שנה את שם הקובץ ואת שם המחלקה לפי מה שממירים
// דוגמאות לפי פרויקטים:
//   QuantityToColorConverter  — כמות מלאי → צבע (אדום=0, כתום=נמוך, ירוק=תקין)
//   AvailabilityToTextConverter — bool → "פנוי" / "תפוס"
//   GradeToLetterConverter    — מספר ציון → A/B/C/D/F
//   PriceToFormatConverter    — decimal → "₪ 99.90"

using System.Globalization;
using System.Windows.Data;

namespace YourApp.Wpf.Converters
{
    // TODO Unit 5: שנה שם המחלקה
    public class YourConverter : IValueConverter
    {
        public object Convert(object value, Type targetType,
                              object parameter, CultureInfo culture)
        {
            // TODO Unit 5: ממש את הלוגיקה
            // שלב א: בדוק מה סוג הקלט (int? string? bool?)
            // שלב ב: החזר את הפלט המתאים (Brush? string? Visibility?)
            //
            // דוגמה — כמות → צבע:
            // if (value is int qty)
            //     return qty == 0   ? new SolidColorBrush(Colors.Red)    :
            //            qty < 5    ? new SolidColorBrush(Colors.Orange) :
            //                         new SolidColorBrush(Colors.Green);
            // return new SolidColorBrush(Colors.Gray);

            throw new NotImplementedException("TODO Unit 5: ממש Converter זה");
        }

        public object ConvertBack(object value, Type targetType,
                                  object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }
}
