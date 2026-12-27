using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using DevGuru.ViewModels;

namespace DevGuru.Features.JsonFormatter;

public partial class JsonFormatterViewModel : ViewModelBase
{
    /// <summary>
    /// Input JSON to be formatted.
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(FormatCommand))]
    [NotifyCanExecuteChangedFor(nameof(MinifyCommand))]
    private string _input = string.Empty;

    /// <summary>
    /// Output JSON after formatting has been applied.
    /// </summary>
    [ObservableProperty]
    private string _output = string.Empty;

    /// <summary>
    /// Error message if there was an issue formatting the JSON.
    /// </summary>
    [ObservableProperty]
    private string _error = string.Empty;

    /// <summary>
    /// Number of levels to indent when pretty-formatting the JSON.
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
        var options = new JsonWriterOptions
        {
            Indented = true,
            IndentCharacter = UseSpaces ? ' ' : '\t',
            IndentSize = IndentSize,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        FormatJson(options);
    }

    /// <summary>
    /// Minifies the input JSON.
    /// </summary>
    [RelayCommand(CanExecute = nameof(HasInput))]
    private void Minify()
    {
        var options = new JsonWriterOptions
        {
            Indented = false,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        FormatJson(options);
    }

    [RelayCommand]
    private void Clear()
    {
        Input = string.Empty;
        Output = string.Empty;
        Error = string.Empty;
    }

    /// <summary>
    /// Performs the actual formatting based on the supplied <paramref name="options"/>.
    /// </summary>
    /// <param name="options">The options to use when formatting the input JSON.</param>
    private void FormatJson(JsonWriterOptions options)
    {
        Output = string.Empty;
        Error = string.Empty;

        try
        {
            using var document = JsonDocument.Parse(Input ?? string.Empty);
            using var stream = new MemoryStream();

            using (var writer = new Utf8JsonWriter(stream, options))
                document.WriteTo(writer);

            Output = Encoding.UTF8.GetString(stream.ToArray());
        }
        catch (JsonException ex)
        {
            Error = ex.Message;
        }
    }

    private bool HasInput => !string.IsNullOrEmpty(Input);
}
