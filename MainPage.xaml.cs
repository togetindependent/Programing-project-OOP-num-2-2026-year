//Oleksandr Zhylinskyi K-24


using System.Collections.ObjectModel;
using System.Diagnostics;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Storage;
using LABOOP2.Models;
using LABOOP2.Services;

namespace LABOOP2;


public partial class MainPage : ContentPage
{
    private readonly ObservableCollection<AttributeOption> _attributes = new();

  
    private readonly List<IXmlSearchStrategy> _strategies = new()
    {
        new SaxSearchStrategy(),
        new DomSearchStrategy(),
        new LinqSearchStrategy()
    };

    private readonly SearchContext _searchContext;

    private string? _xmlPath;
    private string? _xslPath;
    private List<XmlItem> _lastResults = new();

    public MainPage()
    {
        InitializeComponent();

        _searchContext = new SearchContext(_strategies[0]);

        AttributesView.ItemsSource = _attributes;
        StrategyPicker.ItemsSource = _strategies.Select(s => s.Name).ToList();
        StrategyPicker.SelectedIndex = 0;
    }

  

    private async void OnPickXmlClicked(object? sender, EventArgs e)
    {
        var file = await PickFileAsync("Оберіть XML-файл", ".xml");
        if (file != null)
            await LoadXmlAsync(file.FullPath);
    }

    private async void OnPickXslClicked(object? sender, EventArgs e)
    {
        var file = await PickFileAsync("Оберіть XSL-файл", ".xsl", ".xslt");
        if (file == null) return;

        _xslPath = file.FullPath;
        XslFileLabel.Text = file.FileName;
    }

    private static Task<FileResult?> PickFileAsync(string title, params string[] extensions)
    {
        var fileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            { DevicePlatform.WinUI, extensions }
        });

        return FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = title,
            FileTypes = fileTypes
        });
    }

 
    private async Task LoadXmlAsync(string path)
    {
        try
        {
            var keys = await Task.Run(() => XmlAttributeScanner.Scan(path));

            _xmlPath = path;
            _attributes.Clear();
            foreach (var key in keys)
                _attributes.Add(new AttributeOption(key));

            ClearOutput();
            XmlFileLabel.Text = Path.GetFileName(path);
            StatusLabel.Text = $"Знайдено атрибутів: {keys.Count}. Позначте ті, за якими треба шукати.";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Сорі, Не вдалося прочитати XML", ex.Message, "OK");
        }
    }



    private async void OnSearchClicked(object? sender, EventArgs e)
    {
        string? error = ValidateSearchInput();
        if (error != null)
        {
            await DisplayAlert("Увага", error, "OK");
            return;
        }

        await RunSearchAsync();
    }

    private string? ValidateSearchInput()
    {
        if (_xmlPath == null)
            return "Спочатку оберіть XML-файл.";
        if (!_attributes.Any(a => a.IsSelected))
            return "Позначте хоча б один атрибут, за яким шукати.";
        if (string.IsNullOrWhiteSpace(KeywordEntry.Text))
            return "Введіть ключові слова.";

        return null;
    }

    private async Task RunSearchAsync()
    {
        string xmlPath = _xmlPath!;
        var selected = _attributes.Where(a => a.IsSelected).Select(a => a.Key).ToList();
        var criteria = new SearchCriteria(KeywordEntry.Text ?? string.Empty, selected);

        _searchContext.SetStrategy(_strategies[StrategyPicker.SelectedIndex]);

        try
        {
            var stopwatch = Stopwatch.StartNew();
            _lastResults = await Task.Run(() => _searchContext.Execute(xmlPath, criteria));
            stopwatch.Stop();

            OutputEditor.Text = ItemFormatter.Format(_lastResults);
            StatusLabel.Text =
                $"{_searchContext.StrategyName}: знайдено {_lastResults.Count} запис(ів) за {stopwatch.ElapsedMilliseconds} мс.";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Помилка пошуку", ex.Message, "OK");
        }
    }


    private void OnClearClicked(object? sender, EventArgs e)
    {
        KeywordEntry.Text = string.Empty;
        foreach (var attribute in _attributes)
            attribute.IsSelected = false;

        ClearOutput();
    }

    private void ClearOutput()
    {
        OutputEditor.Text = string.Empty;
        StatusLabel.Text = string.Empty;
        _lastResults = new List<XmlItem>();
    }


    private async void OnTransformFileClicked(object? sender, EventArgs e) =>
        await ExportHtmlAsync(resultsOnly: false);

    private async void OnTransformResultsClicked(object? sender, EventArgs e) =>
        await ExportHtmlAsync(resultsOnly: true);

    private async Task ExportHtmlAsync(bool resultsOnly)
    {
        if (_xmlPath == null || _xslPath == null)
        {
            await DisplayAlert("Повітряна тривога", "Оберіть і XML-файл, і XSL-файл.", "OK");
            return;
        }

        if (resultsOnly && _lastResults.Count == 0)
        {
            await DisplayAlert("Повітряна тривога", "Немає результатів пошуку. Спочатку виконайте пошук.", "OK");
            return;
        }

        string xmlPath = _xmlPath;
        string xslPath = _xslPath;
        string folder = Path.GetDirectoryName(xmlPath) ?? FileSystem.AppDataDirectory;
        string htmlPath = Path.Combine(
            folder,
            Path.GetFileNameWithoutExtension(xmlPath) + (resultsOnly ? "_results.html" : ".html"));
        var indexes = _lastResults.Select(item => item.Index).ToList();

        try
        {
            await Task.Run(() =>
            {
                if (resultsOnly)
                    HtmlExporter.TransformResults(xmlPath, xslPath, indexes, htmlPath);
                else
                    HtmlExporter.TransformFile(xmlPath, xslPath, htmlPath);
            });

            StatusLabel.Text = "HTML збережено: " + htmlPath;
        }
        catch (Exception ex)
        {
            await DisplayAlert("На жаль,Помилка трансформації", ex.Message, "OK");
            return;
        }

        await OpenFileAsync(htmlPath);
    }

    private static async Task OpenFileAsync(string path)
    {
        try
        {
            await Launcher.Default.OpenAsync(new OpenFileRequest("Ура,Результат трансформації", new ReadOnlyFile(path)));
        }
        catch
        {
            
        }
    }


    //e

    private async void OnExitClicked(object? sender, EventArgs e)
    {
        bool exit = await DisplayAlert(
            "Підтвердження",
            "Чи дійсно ви хочете завершити роботу з програмою?",
            "Так",
            "Ні");

        if (exit)
            Application.Current?.Quit();
    }
}
