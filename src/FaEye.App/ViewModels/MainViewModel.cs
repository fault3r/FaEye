using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace FaEye.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string message = "Hello, Fa-Eye!";

    [ObservableProperty]
    private int clickCount;

    [RelayCommand]
    private void ChangeMessage()
    {
        Message = "You clicked the button!";
        ClickCount++;
    }

    [RelayCommand]
    private void Reset()
    {
        Message = "Hello, Fa-Eye!";
        ClickCount = 0;
    }
}