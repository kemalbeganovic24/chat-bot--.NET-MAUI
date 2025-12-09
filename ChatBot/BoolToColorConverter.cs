using System;
using Microsoft.Maui.Controls;

namespace ChatBot;

public class BoolToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        if (value is bool isUser)
            return isUser ? Colors.Blue : Colors.Black;
        return Colors.Black;
    }

    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        => throw new NotImplementedException();
}
