using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Kurs.Models;
using Kurs.ViewModels;

namespace Kurs.Views
{
    public partial class LoanEditWindow : Window
    {
        public LoanEditWindow()
        {
            InitializeComponent();
        }

        public LoanEditWindow(Loan loan) : this()
        {
            DataContext = new LoanEditViewModel(loan, this);
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}