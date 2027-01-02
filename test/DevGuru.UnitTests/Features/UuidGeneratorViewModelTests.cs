using System.Text.RegularExpressions;

using DevGuru.Features.UuidGenerator;

namespace DevGuru.UnitTests.Features;

public class UuidGeneratorViewModelTests
{
    private readonly UuidGeneratorViewModel _vm;

    public UuidGeneratorViewModelTests()
    {
        _vm = new();
        SetDefaults();
    }

    [Fact]
    public void GenerateASingleValueWithDefaults()
    {
        // act
        _vm.GenerateCommand.Execute(null);

        // assert
        _vm.Output.ShouldNotBeNullOrEmpty();
        Regex.IsMatch(_vm.Output, "^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$").ShouldBeTrue();
        Guid.TryParse(_vm.Output, out Guid _).ShouldBeTrue();
    }

    [Fact]
    public void GenerateFiveValuesWithDefaults()
    {
        // arrage
        _vm.Count = 5;

        // act
        _vm.GenerateCommand.Execute(null);

        // assert
        _vm.Output.ShouldNotBeNullOrEmpty();
        var values = _vm.Output.Split(Environment.NewLine);
        values.Length.ShouldBe(5);
    }

    [Fact]
    public void GenerateWithoutHyphens()
    {
        // arrange
        _vm.Format = 1;

        // act
        _vm.GenerateCommand.Execute(null);

        // assert
        _vm.Output.ShouldNotBeNullOrEmpty();
        _vm.Output.ShouldNotContain('-');
    }

    [Fact]
    public void GenerateAsUppercaseShouldContainUppercaseCharacters()
    {
        // arrange
        _vm.IsUppercase = true;

        // act
        _vm.GenerateCommand.Execute(null);

        // assert
        _vm.Output.ShouldNotBeNullOrEmpty();
        Regex.IsMatch(_vm.Output, "^[0-9A-F]{8}-[0-9A-F]{4}-[0-9A-F]{4}-[0-9A-F]{4}-[0-9A-F]{12}$").ShouldBeTrue();
        Regex.IsMatch(_vm.Output, "^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$").ShouldBeFalse();
    }

    [Fact]
    public void GenerateWithBrackets()
    {
        // arrange
        _vm.Format = 2;

        // act
        _vm.GenerateCommand.Execute(null);

        // assert
        _vm.Output.ShouldNotBeNull();
        _vm.Output.StartsWith('{').ShouldBeTrue();
        _vm.Output.EndsWith('}').ShouldBeTrue();
    }

    [Fact]
    public void GenerateWithParenthesis()
    {
        // arrange
        _vm.Format = 3;

        // act
        _vm.GenerateCommand.Execute(null);

        // assert
        _vm.Output.ShouldNotBeNull();
        _vm.Output.StartsWith('(').ShouldBeTrue();
        _vm.Output.EndsWith(')').ShouldBeTrue();
    }

    [Fact]
    public void GenerateAsHexidecimal()
    {
        // arrange
        _vm.Format = 4;

        // act
        _vm.GenerateCommand.Execute(null);

        // assert
        _vm.Output.ShouldNotBeNullOrEmpty();
        Regex.IsMatch(_vm.Output, @"^\{0x[0-9a-f]{8},0x[0-9a-f]{4},0x[0-9a-f]{4},\{0x[0-9a-f]{2}(?:,0x[0-9a-f]{2}){7}\}\}$").ShouldBeTrue();
    }

    [Fact]
    public void GenerateNonRandomValues()
    {
        // arrange
        _vm.Count = 2;
        _vm.IsRandom = false;

        // act
        _vm.GenerateCommand.Execute(null);

        // assert
        _vm.Output.ShouldNotBeNullOrEmpty();
        var values = _vm.Output.Split(Environment.NewLine);
        values.Length.ShouldBe(2);
        values[0].Substring(0, 8).ShouldBe(values[1].Substring(0, 8));
    }

    private void SetDefaults()
    {
        _vm.Count = 1;
        _vm.Format = 0;
        _vm.IsUppercase = false;
        _vm.IsRandom = true;
    }
}
