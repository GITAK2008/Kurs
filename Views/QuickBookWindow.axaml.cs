// Views/QuickBookWindow.axaml.cs
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Kurs.Models;
using Kurs.ViewModels;

namespace Kurs.Views
{
    public partial class QuickBookWindow : Window
    {
        public QuickBookWindow()
        {
            InitializeComponent();
        }

        public QuickBookWindow(Book book, Publisher publisher) : this()
        {
            DataContext = new QuickBookViewModel(book, this, publisher);
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}