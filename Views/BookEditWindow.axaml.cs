using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Kurs.Models;
using Kurs.ViewModels;

namespace Kurs.Views
{
    public partial class BookEditWindow : Window
    {
        public BookEditWindow()
        {
            InitializeComponent();
            DataContext = new BookEditViewModel(this);
        }

        public BookEditWindow(Publisher publisher) : this()
        {
            DataContext = new BookEditViewModel(this, publisher);
        }

        public BookEditWindow(Book book) : this()
        {
            DataContext = new BookEditViewModel(this, book);
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}