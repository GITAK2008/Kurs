// Views/GrafsView.axaml.cs
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Kurs.Views
{
    public partial class GrafsView : UserControl
    {
        public GrafsView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}