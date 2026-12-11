using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;

namespace BicycleShopApp.Converters
{
    /// <summary>
    /// Конвертер для вывода картинки-заглушки picture.png при отсутствии фото товара.
    /// </summary>
    public class NullImageFallbackConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string? fileName = value as string;
            if (string.IsNullOrEmpty(fileName)) return "/images/picture.png";

            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", fileName);
            return File.Exists(path) ? path : "/images/picture.png";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}