using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace Mdk0201_SRS1_Var2.Converters
{
    /// <summary>
    /// Конвертер для преобразования пути к файлу в ImageSource
    /// </summary>
    public class PathToImageSourceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string path && !string.IsNullOrEmpty(path) && System.IO.File.Exists(path))
            {
                try
                {
                    return new BitmapImage(new Uri(path));
                }
                catch
                {
                    return null;
                }
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
