using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Kurs;

public partial class PublishersView : UserControl
{
    public PublishersView()
    {
        InitializeComponent();
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}