using DevGuru.Features.XmlFormatter;

namespace DevGuru.UnitTests.XmlFormatter;

public class XmlFormatterViewModelTests
{
    private const string MinifiedXml = """<root><person name="test" age="48" gender="male" /></root>""";
    private const string TwoSpaceFormattedXml = """
        <root>
          <person
            name="test"
            age="48"
            gender="male" />
        </root>
        """;
    private const string FourSpaceFormattedXml = """
        <root>
            <person
                name="test"
                age="48"
                gender="male" />
        </root>
        """;
    private const string OneTabFormattedXml = "<root>\n" +
        "\t<person\n" +
        "\t\tname=\"test\"\n" +
        "\t\tage=\"48\"\n" +
        "\t\tgender=\"male\" />\n" +
        "</root>";
    private const string TwoTabFormattedXml = "<root>\n" +
        "\t\t<person\n" +
        "\t\t\t\tname=\"test\"\n" +
        "\t\t\t\tage=\"48\"\n" +
        "\t\t\t\tgender=\"male\" />\n" +
        "</root>";

    private readonly XmlFormatterViewModel _vm;

    public XmlFormatterViewModelTests()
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
    [InlineData(MinifiedXml, 2, true, TwoSpaceFormattedXml)]
    [InlineData(MinifiedXml, 4, true, FourSpaceFormattedXml)]
    [InlineData(MinifiedXml, 1, false, OneTabFormattedXml)]
    [InlineData(MinifiedXml, 2, false, TwoTabFormattedXml)]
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
    [InlineData(TwoSpaceFormattedXml, MinifiedXml)]
    [InlineData(FourSpaceFormattedXml, MinifiedXml)]
    [InlineData(OneTabFormattedXml, MinifiedXml)]
    [InlineData(TwoTabFormattedXml, MinifiedXml)]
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
