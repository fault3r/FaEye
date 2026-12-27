
using Avalonia.Controls;

namespace FaEye.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        TransparencyLevelHint =
        [
            WindowTransparencyLevel.Transparent
        ];
    }
}
