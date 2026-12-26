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
    [ObservableProperty]
    private string _input = string.Empty;

    [ObservableProperty]
    private string _output = string.Empty;

    [ObservableProperty]
    private string _error = string.Empty;

    [RelayCommand]
    private void Format()
    {
        var options = new JsonWriterOptions
        {
            Indented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        FormatJson(options);
    }

    [RelayCommand]
    private void Minify()
    {
        var options = new JsonWriterOptions
        {
            Indented = false,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        FormatJson(options);
    }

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
}
