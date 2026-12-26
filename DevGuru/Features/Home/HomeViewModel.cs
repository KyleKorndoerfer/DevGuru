using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using DevGuru.ViewModels;

namespace DevGuru.Features.Home;

public partial class HomeViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    [ObservableProperty]
    private string _name = "";

    [RelayCommand]
    private void Greet() => Greeting = $"Hello, {Name}!";

    [RelayCommand]
    private void Clear()
    {
        Name = string.Empty;
        Greeting = string.Empty;
    }
}
