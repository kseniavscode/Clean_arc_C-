using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Yaroshevich.FileAccess.Abstractions;
using Yaroshevich_453504.UI.ViewModels;

namespace Yaroshevich_453504.UI.ValueConverters
{
    public class IdToImageConverter : IMultiValueConverter
    {
        private object? _lastImage = "dotnet_bot.png";
        public object? Convert(object?[] values, Type targetType, object? parameter, CultureInfo culture)
        {

            Book? book = null;
            if (values == null || values.Length < 1 || values[0] == null)
                return _lastImage;

            if (values[0] is Book b) book = b;
            else if (values[0] is BookItemViewModel vm) book = vm.Book;
            
            if (book == null) return _lastImage;

            var fileService = Application.Current.Handler.MauiContext.Services.GetService<IFileService>();
            string fileName = $"{book.Id}.jpg";

            if (fileService.ImageExists(fileName))
            {
                var path = fileService.GetImagePath(fileName);
                _lastImage = ImageSource.FromStream(() => new MemoryStream(File.ReadAllBytes(path)));
                return _lastImage;
            }

            return "dotnet_bot.png";
        }


        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }


}
