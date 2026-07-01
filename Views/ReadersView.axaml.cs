using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Kurs;

public partial class ReadersView : UserControl
{
    public ReadersView()
    {
        InitializeComponent();
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}