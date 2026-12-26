
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace FaEye.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string firstNumber = "0";

    [ObservableProperty]
    private string secondNumber = "0";

    [ObservableProperty]
    private string result = "Result: 0";

    [RelayCommand]
    private void Add()
    {
        if (double.TryParse(FirstNumber, out double first) &&
            double.TryParse(SecondNumber, out double second))
        {
            Result = $"Result: {first + second}";
        }
        else
        {
            Result = "Please enter valid numbers.";
        }
    }
}
