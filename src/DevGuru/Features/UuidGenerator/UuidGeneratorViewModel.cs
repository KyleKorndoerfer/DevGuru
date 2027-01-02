using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using DevGuru.ViewModels;

namespace DevGuru.Features.UuidGenerator;

public partial class UuidGeneratorViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _output = string.Empty;

    [ObservableProperty]
    private int _count = 5;

    [ObservableProperty]
    private int _format;

    [ObservableProperty]
    private bool _isUppercase = false;

    [ObservableProperty]
    private bool _isRandom = true;

    [RelayCommand]
    private void Clear()
    {
        Count = 5;
        IsRandom = true;
        IsUppercase = false;
        Output = string.Empty;
    }

    [RelayCommand]
    private void Generate()
    {
        var values = Enumerable.Range(0, Count).Select(_ => CreateId());
        Output = string.Join(Environment.NewLine, values);
    }

    private string CreateId()
    {
        Guid value = IsRandom ? Guid.NewGuid() : Guid.CreateVersion7();
        string formattedValue = Format switch
        {
            0 => value.ToString("D"),
            1 => value.ToString("N"),
            2 => value.ToString("B"),
            3 => value.ToString("P"),
            4 => value.ToString("X"),
            _ => value.ToString("D")
        };

        return IsUppercase ? formattedValue.ToUpperInvariant() : formattedValue;
    }
}
