using DevGuru.Features.JsonFormatter;

namespace DevGuru.UnitTests.JsonFormatter;

public class JsonFormatterViewModelTests
{
    private const string MinifiedJson = """{"name":"test","items":[1,2]}""";
    private const string TwoSpaceFormattedJson = """
        {
          "name": "test",
          "items": [
            1,
            2
          ]
        }
        """;
    private const string FourSpaceFormattedJson = """
        {
            "name": "test",
            "items": [
                1,
                2
            ]
        }
        """;
    private const string OneTabFormattedJson = "{\n" +
        "\t\"name\": \"test\",\n" +
        "\t\"items\": [\n" +
        "\t\t1,\n" +
        "\t\t2\n" +
        "\t]\n" +
        "}";
    private const string TwoTabFormattedJson = "{\n" +
        "\t\t\"name\": \"test\",\n" +
        "\t\t\"items\": [\n" +
        "\t\t\t\t1,\n" +
        "\t\t\t\t2\n" +
        "\t\t]\n" +
        "}";

    private readonly JsonFormatterViewModel _vm;

    public JsonFormatterViewModelTests()
    {
        _vm = new();
    }

    [Fact]
    public void EnsurePropertyDefaultsAtStart()
    {
        _vm.Input.ShouldBeEmpty();
        _vm.Output.ShouldBeEmpty();
        _vm.Error.ShouldBeEmpty();
        _vm.IndentSize.ShouldBe(2);
        _vm.UseSpaces.ShouldBeTrue();
    }

    [Fact]
    public void ClearShouldResetProperties()
    {
        // arrange
        _vm.Input = "foo";
        _vm.Output = "bar";
        _vm.Error = "boo";

        // act
        _vm.ClearCommand.Execute(null);

        // assert
        _vm.Input.ShouldBeEmpty();
        _vm.Output.ShouldBeEmpty();
        _vm.Error.ShouldBeEmpty();
    }

    [Fact]
    public void FormatAndMinifyShouldBeDisabledWhenInputIsEmpty()
    {
        _vm.FormatCommand.CanExecute(null).ShouldBeFalse();
        _vm.MinifyCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public void FormatAndMinifyShouldBeEnabledWhenInputIsNotEmpty()
    {
        // arange
        _vm.Input = "foo";

        // assert
        _vm.FormatCommand.CanExecute(null).ShouldBeTrue();
        _vm.MinifyCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public void InvalidInputOnFormatProducesAnError()
    {
        // arrange
        _vm.Input = "foo";

        // act
        _vm.FormatCommand.Execute(null);

        // assert
        _vm.Error.ShouldNotBeEmpty();
    }

    [Fact]
    public void InvalidInputOnMinifyProducesAnError()
    {
        // arrange
        _vm.Input = "foo";

        // act
        _vm.MinifyCommand.Execute(null);

        // assert
        _vm.Error.ShouldNotBeEmpty();
    }

    [Theory]
    [InlineData(MinifiedJson, 2, true, TwoSpaceFormattedJson)]
    [InlineData(MinifiedJson, 4, true, FourSpaceFormattedJson)]
    [InlineData(MinifiedJson, 1, false, OneTabFormattedJson)]
    [InlineData(MinifiedJson, 2, false, TwoTabFormattedJson)]
    public void FormatProducesProperOutput(string input, int indentSize, bool useSpaces, string expectedOutput)
    {
        // arrange
        _vm.Input = input;
        _vm.IndentSize = indentSize;
        _vm.UseSpaces = useSpaces;

        // act
        _vm.FormatCommand.Execute(null);

        // assert
        _vm.Output.ShouldBe(expectedOutput);
    }

    [Theory]
    [InlineData(TwoSpaceFormattedJson, MinifiedJson)]
    [InlineData(FourSpaceFormattedJson, MinifiedJson)]
    [InlineData(OneTabFormattedJson, MinifiedJson)]
    [InlineData(TwoTabFormattedJson, MinifiedJson)]
    public void MinifyProducesProperOutput(string input, string expectedOutput)
    {
        // arrange
        _vm.Input = input;

        // act
        _vm.MinifyCommand.Execute(null);

        // assert
        _vm.Output.ShouldBe(expectedOutput);
    }
}
