using Avalonia.Controls;
using Avalonia.Controls.Templates;

using DevGuru.Features.About;
using DevGuru.Features.Home;
using DevGuru.Features.JsonFormatter;
using DevGuru.Features.Settings;
using DevGuru.Features.UuidGenerator;
using DevGuru.Features.XmlFormatter;
using DevGuru.ViewModels;
using DevGuru.Views;

namespace DevGuru;

/// <summary>
/// Given a view model, returns the corresponding view if possible.
/// </summary>
public class ViewLocator : IDataTemplate
{
    public Control? Build(object? param) => param switch
    {
        null => null,
        MainViewModel => new MainView(),
        AboutViewModel => new AboutView(),
        HomeViewModel => new HomeView(),
        JsonFormatterViewModel => new JsonFormatterView(),
        SettingsViewModel => new SettingsView(),
        UuidGeneratorViewModel => new UuidGeneratorView(),
        XmlFormatterViewModel => new XmlFormatterView(),
        _ => new TextBlock { Text = $"No view for {param.GetType().Name}" }
    };

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}
