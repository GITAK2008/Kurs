using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Kurs.Models;
using Kurs.ViewModels;

namespace Kurs.Views
{
    public partial class PublisherEditWindow : Window
    {
        public PublisherEditWindow()
        {
            InitializeComponent();
        }

        public PublisherEditWindow(Publisher publisher) : this()
        {
            DataContext = new PublisherEditViewModel(publisher, this);
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}