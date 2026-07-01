using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Kurs;

public partial class LoansView : UserControl
{
    public LoansView()
    {
        InitializeComponent();
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}