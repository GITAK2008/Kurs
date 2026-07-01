using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Kurs;

public partial class BooksView : UserControl
{
    public BooksView()
    {
        InitializeComponent();
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}