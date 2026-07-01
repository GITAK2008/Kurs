using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Kurs.Models;
using Kurs.ViewModels;

namespace Kurs.Views
{
    public partial class QuickLoanWindow : Window
    {
        public QuickLoanWindow()
        {
            InitializeComponent();
        }

        public QuickLoanWindow(Loan loan, Reader reader) : this()
        {
            DataContext = new QuickLoanViewModel(loan, this, reader);
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}