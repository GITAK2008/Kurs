using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Kurs.Models;
using Kurs.ViewModels;

namespace Kurs.Views
{
    public partial class ReaderEditWindow : Window
    {
        public ReaderEditWindow()
        {
            InitializeComponent();
        }

        public ReaderEditWindow(Reader reader) : this()
        {
            DataContext = new ReaderEditViewModel(reader, this);
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}