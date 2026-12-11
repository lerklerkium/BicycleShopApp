using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace BicycleShopApp.Converters
{
    /// <summary>
    /// Конвертер для подсветки фона строки товара в зависимости от размера скидки и наличия на складе.
    /// </summary>
    public class DiscountToBackgroundConverter : IMultiValueConverter
    {
        /// <summary>
        /// Выполняет приведение скидки и остатка товара к цветовой кисти фона.
        /// </summary>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2) return Brushes.White;

            byte discount = values[0] is byte d ? d : (byte)0;
            int stock = values[1] is int s ? s : 0;

            // Если товара нет на складе — серый цвет
            if (stock == 0) return new SolidColorBrush(Color.FromRgb(128, 128, 128));

            // Если скидка превышает 15% — цвет #483D8B
            if (discount > 15) return (SolidColorBrush)new BrushConverter().ConvertFrom("#483D8B")!;

            return Brushes.White;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}