
using Avalonia.Controls;

namespace FaEye.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        Opened += (_, _) =>
        {
            Console.WriteLine($"Topmost: {Topmost}");
            Console.WriteLine($"ShowInTaskbar: {ShowInTaskbar}");
            Console.WriteLine($"Transparency: {ActualTransparencyLevel}");
            Console.WriteLine($"WindowState: {WindowState}");
        };
    }
}
