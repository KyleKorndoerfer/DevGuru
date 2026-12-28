using DevGuru.ViewModels;

namespace DevGuru.UnitTests.ViewModels;

public class MainViewModelTests
{
    private readonly MainViewModel _vm;

    public MainViewModelTests()
    {
        _vm = new();
    }

    [Fact]
    public void DefaultViewModelIsHome()
    {
        _vm.SelectedItem.ShouldBeOfType<NavItem>();
        _vm.SelectedItem.ShouldNotBeNull();
        _vm.SelectedItem.Title.ShouldBe("Home");
    }

    [Fact]
    public void CoreViewModelsArePresent()
    {
        _vm.Items.Count.ShouldBeGreaterThanOrEqualTo(2, "Should at least have Home & About");
        _vm.Items.FirstOrDefault(v => v.Title == "Home").ShouldNotBeNull();
        _vm.Items.FirstOrDefault(v => v.Title == "About").ShouldNotBeNull();
    }
}
