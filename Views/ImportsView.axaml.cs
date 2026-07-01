// Views/ImportsView.axaml.cs
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Kurs.Views
{
    public partial class ImportsView : UserControl
    {
        public ImportsView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}