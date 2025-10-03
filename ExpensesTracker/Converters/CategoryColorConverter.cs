using System.Globalization;
using Microsoft.Maui.Controls;

namespace ExpensesTracker.Converters
{
    public class CategoryColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value switch
            {
                "Comida" => Colors.LightGreen,
                "Transporte" => Colors.LightBlue,
                "Servicios" => Colors.LightYellow,
                _ => Colors.White
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}
