using CommunityToolkit.Mvvm.ComponentModel;

using DevGuru.Features.About;
using DevGuru.Features.Home;
using DevGuru.Features.JsonFormatter;
using DevGuru.Features.Settings;
using DevGuru.Features.UuidGenerator;
using DevGuru.Features.XmlFormatter;

namespace DevGuru.ViewModels;

public abstract record NavNode(string Title);

public record NavItem(string Title, ViewModelBase Page) : NavNode(Title);

public record NavGroup(string Title, IReadOnlyList<NavItem> Items) : NavNode(Title);

public partial class MainViewModel : ViewModelBase
{
    public IReadOnlyList<NavNode> Items { get; } = [
        new NavItem("Home", new HomeViewModel()),
        new NavGroup("Formatters", [
            new NavItem("JSON Formatter", new JsonFormatterViewModel()),
            new NavItem("XML Formatter", new XmlFormatterViewModel()),
        ]),
        new NavGroup("Generators", [
            new NavItem("UUID Generator", new UuidGeneratorViewModel()),
        ]),
        new NavItem("Settings", new SettingsViewModel()),
        new NavItem("About", new AboutViewModel()),
    ];

    [ObservableProperty]
    private NavNode? _selectedItem;

    [ObservableProperty]
    private ViewModelBase? _currentPage;

    public MainViewModel() => SelectedItem = Items[0];

    partial void OnSelectedItemChanged(NavNode? value)
    {
        if (value is NavItem item)
            CurrentPage = item.Page;
    }
}
