using System.Collections.Generic;

using CommunityToolkit.Mvvm.ComponentModel;

using DevGuru.Features.About;
using DevGuru.Features.Home;
using DevGuru.Features.JsonFormatter;
using DevGuru.Features.Settings;
using DevGuru.Features.XmlFormatter;

namespace DevGuru.ViewModels;

public record NavItem(string Title, ViewModelBase Page);

public partial class MainViewModel : ViewModelBase
{
    public IReadOnlyList<NavItem> Items { get; } = [
        new ("Home", new HomeViewModel()),
        new NavItem("Json Formatter", new JsonFormatterViewModel()),
        new NavItem("XML Formatter", new XmlFormatterViewModel()),
        new NavItem("Settings", new SettingsViewModel()),
        new NavItem("About", new AboutViewModel()),
    ];

    [ObservableProperty]
    private NavItem? _selectedItem;

    public MainViewModel() => SelectedItem = Items[0];
}
