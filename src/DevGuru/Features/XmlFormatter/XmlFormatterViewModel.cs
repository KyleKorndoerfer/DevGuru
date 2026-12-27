using System.Text;
using System.Xml;
using System.Xml.Linq;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using DevGuru.ViewModels;

namespace DevGuru.Features.XmlFormatter;

public partial class XmlFormatterViewModel : ViewModelBase
{
    /// <summary>
    /// Input XML to be formatted.
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(FormatCommand))]
    [NotifyCanExecuteChangedFor(nameof(MinifyCommand))]
    private string _input = string.Empty;

    /// <summary>
    /// Output XML after formatting has been applied.
    /// </summary>
    [ObservableProperty]
    private string _output = string.Empty;

    /// <summary>
    /// Error message if there was an issue formatting the XML.
    /// </summary>
    [ObservableProperty]
    private string _error = string.Empty;

    // <summary>
    /// Number of levels to indent when pretty-formatting the XML.
    /// </summary>
    [ObservableProperty]
    private int _indentSize = 2;

    /// <summary>
    /// Use tabs or spaces for indentation.
    /// </summary>
    [ObservableProperty]
    private bool _useSpaces = true;

    /// <summary>
    /// Formats the input JSON using the options selected.
    /// </summary>
    [RelayCommand(CanExecute = nameof(HasInput))]
    private void Format()
    {
        var settings = new XmlWriterSettings
        {
            Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            Indent = true,
            IndentChars = new string(UseSpaces ? ' ' : '\t', IndentSize),
            NewLineOnAttributes = true,
            OmitXmlDeclaration = true
        };

        FormatXml(settings);
    }

    /// <summary>
    /// Minifies the input JSON.
    /// </summary>
    [RelayCommand(CanExecute = nameof(HasInput))]
    private void Minify()
    {
        var settings = new XmlWriterSettings
        {
            Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            Indent = false,
            NewLineOnAttributes = false,
            OmitXmlDeclaration = true,
        };

        FormatXml(settings);
    }

    [RelayCommand]
    private void Clear()
    {
        Input = string.Empty;
        Output = string.Empty;
        Error = string.Empty;
    }

    private void FormatXml(XmlWriterSettings settings)
    {
        Output = string.Empty;
        Error = string.Empty;

        try
        {
            var doc = XDocument.Parse(Input ?? string.Empty);
            using var stream = new MemoryStream();

            using (var writer = XmlWriter.Create(stream, settings))
                doc.WriteTo(writer);

            Output = Encoding.UTF8.GetString(stream.ToArray());
        }
        catch (XmlException ex)
        {
            Error = ex.Message;
        }
    }

    private bool HasInput() => !string.IsNullOrEmpty(Input);
}
