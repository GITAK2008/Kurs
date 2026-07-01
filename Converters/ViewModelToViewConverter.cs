using Avalonia.Data.Converters;
using Kurs.ViewModels;
using Kurs.Views;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Kurs.Converters
{
    internal class ViewModelToViewConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value switch
            {
                HomePageViewModel => new HomePageView { DataContext = value },
                PublishersViewModel => new PublishersView { DataContext = value },
                ReadersViewModel => new ReadersView { DataContext = value },
                BooksViewModel => new BooksView { DataContext = value },
                LoansViewModel => new LoansView { DataContext = value },
                ReportsViewModel => new ReportsView { DataContext = value },
                GrafsViewModel => new GrafsView { DataContext = value },
                ImportsViewModel => new ImportsView { DataContext = value },
                _ => null
            };
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}