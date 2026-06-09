namespace SDAWorshipConstructor.ViewModels;

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SDAWorshipConstructor.DTO;
using SDAWorshipConstructor.Enums;
using SDAWorshipConstructor.Factories;
using SDAWorshipConstructor.Helpers;
using SDAWorshipConstructor.Models;
using SDAWorshipConstructor.Services;
using SDAWorshipConstructor.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly FormItemFactory _formItemfactory;
    private readonly JsonFileService _jsonFileService;
    private readonly HttpService _httpService;

    public MainWindowViewModel()
    {

        _jsonFileService = new JsonFileService();
        _formItemfactory = new FormItemFactory();
        _httpService = new HttpService(new HttpClient());

        SelectedTool = Tools.First();

        var songs = _jsonFileService.Load<List<string>>(Path.Combine(AppContext.BaseDirectory, Constants.HymnFile)) ?? [];
        HymnItem.SongsSource = new ObservableCollection<string>(songs);
    }

    public ObservableCollection<FormItem> Items { get; set; } = [];
    public ObservableCollection<Tool> Tools { get; } =
    [
        new Tool { Type = ToolType.Title, Label = "Заголовок" },
        new Tool { Type = ToolType.Text, Label = "Текст пункт" },
        new Tool { Type = ToolType.Responsible, Label = "Пункт с ответственным" },
        new Tool { Type = ToolType.Hymn, Label = "Гимн" }
    ];

    [ObservableProperty]
    private FormItem? selectedItem;

    [ObservableProperty]
    private Tool selectedTool;

    [RelayCommand]
    private void Insert()
    {
        if (SelectedTool is null)
            return;

        var item = _formItemfactory.Create(SelectedTool.Type);
        Items.Add(item);
    }

    [RelayCommand]
    private void MoveUp(FormItem? item)
    {
        if (item == null) return;

        int index = Items.IndexOf(item);
        if (index > 0)
        {
            Items.Move(index, index - 1);
            SelectedItem = item;
        }
    }

    [RelayCommand]
    private void MoveDown(FormItem? item)
    {
        if (item == null) return;

        int index = Items.IndexOf(item);
        if (index >= 0 && index < Items.Count - 1)
        {
            Items.Move(index, index + 1);
            SelectedItem = item;
        }
    }

    [RelayCommand]
    private void Reset()
    {
        Items.Clear();
    }

    [RelayCommand]
    private void LoadFromFile()
    {
        var data = _jsonFileService.Load<ObservableCollection<FormItem>>(Path.Combine(AppContext.BaseDirectory,Constants.StructFile));
        if (data != null)
        {
            Items.Clear();
            foreach (var item in data)
            {
                Items.Add(item);
            } 
        }
    }

    [RelayCommand]
    private async Task LoadFromNetwork()
    {
        try
        {
            var data = await _httpService.LoadAsync(AppSettings.Current.Url);

            Items.Clear();
            foreach (var item in data)
            {
                Items.Add(item);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Неизвестная ошибка: {ex.Message}");
        }

    }
    
    [RelayCommand]
    private void Print()
    {
        //need refactoring to service
        if (!File.Exists(Path.Combine(AppContext.BaseDirectory, Constants.StructFile)))
        {
            if (SaveCommand != null && SaveCommand.CanExecute(null))
            {
                SaveCommand.Execute(null);
            }
        }

        try
        {
            var components = _jsonFileService.Load<List<JsonPrintDTO>>(Path.Combine(AppContext.BaseDirectory, Constants.StructFile));

            if (components == null || components.Count == 0)
            {
                return;
            }

            var sb = new StringBuilder();

            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang=\"ru\">");
            sb.AppendLine("<head>");
            sb.AppendLine("    <meta charset=\"UTF-8\">");
            sb.AppendLine("    <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">");
            sb.AppendLine("    <title>План богослужения</title>");
            sb.AppendLine("    <style>");
            sb.AppendLine("        body { font-family: \"Georgia\", serif; background-color: #ffffff; color: #1a1a1a; margin: 0; padding: 40px 20px; line-height: 1.6; }");
            sb.AppendLine("        .container { max-width: 1000px; margin: 0 auto; border-top: 4px solid #111111; padding-top: 30px; }");
            sb.AppendLine("        h1 { font-size: 24px; font-weight: normal; text-transform: uppercase; letter-spacing: 2px; text-align: center; margin-bottom: 40px; color: #111111; }");
            sb.AppendLine("        .item { padding: 12px 0; margin-bottom: 0; border-bottom: 1px solid #e5e5e5; display: flex; justify-content: space-between; align-items: flex-start; page-break-inside: avoid; }");
            sb.AppendLine("        .type-title { border-bottom: 2px solid #111111; margin-top: 25px; padding-bottom: 5px; }");
            sb.AppendLine("        .type-title .label { font-family: \"Segoe UI\", Arial, sans-serif; font-size: 14px; font-weight: bold; text-transform: uppercase; letter-spacing: 1px; color: #111111; }");
            sb.AppendLine("        .label { font-size: 16px; color: #1a1a1a; max-width: 70%; }");
            sb.AppendLine("        .details { font-family: \"Segoe UI\", Arial, sans-serif; font-size: 13px; color: #555555; text-align: right; padding-left: 15px; padding-top: 2px; max-width: 600px; }");
            sb.AppendLine("        .type-text .label { font-style: italic; color: #444444; }");

            sb.AppendLine("        .print-actions { text-align: center; margin-bottom: 30px; padding: 10px; background-color: #f8f9fa; border-radius: 8px; border: 1px solid #e5e5e5; }");
            sb.AppendLine("        .btn-print { background-color: #111111; color: #ffffff; border: none; padding: 10px 24px; font-family: \"Segoe UI\", sans-serif; font-size: 14px; font-weight: bold; border-radius: 4px; cursor: pointer; text-transform: uppercase; letter-spacing: 1px; transition: background-color 0.2s; }");
            sb.AppendLine("        .btn-print:hover { background-color: #333333; }");

            sb.AppendLine("        @media print {");
            sb.AppendLine("            body { padding: 0; }");
            sb.AppendLine("            .container { max-width: 100%; }");
            sb.AppendLine("            .print-actions { display: none; }");
            sb.AppendLine("        }");
            sb.AppendLine("    </style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("<div class=\"container\">");
            sb.AppendLine("    <h1>План богослужения</h1>");
            sb.AppendLine("<div class=\"print-actions\">");
            sb.AppendLine("    <button class=\"btn-print\" onclick=\"window.print()\">🖨️ Распечатать план</button>");
            sb.AppendLine("</div>");

            foreach (var comp in components)
            {
                switch (comp.Type.ToLower())
                {
                    case "title":
                        sb.AppendLine("    <div class=\"item type-title\">");
                        sb.AppendLine($"        <div class=\"label\">{comp.Label}</div>");
                        sb.AppendLine("    </div>");
                        break;

                    case "hymn":
                        sb.AppendLine("    <div class=\"item type-hymn\">");
                        sb.AppendLine($"        <div class=\"label\">{comp.Label}</div>");
                        sb.AppendLine($"        <div class=\"details\">{comp.SelectedSong}</div>");
                        sb.AppendLine("    </div>");
                        break;

                    case "text":
                        sb.AppendLine("    <div class=\"item type-text\">");
                        sb.AppendLine($"        <div class=\"label\">{comp.Label}</div>");
                        sb.AppendLine("    </div>");
                        break;

                    case "responsible":
                        sb.AppendLine("    <div class=\"item type-responsible\">");
                        sb.AppendLine($"        <div class=\"label\">{comp.Label}</div>");
                        sb.AppendLine($"        <div class=\"details\">отв. {comp.Responsible}</div>");
                        sb.AppendLine("    </div>");
                        break;
                }
            }

            sb.AppendLine("</div>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            var htmlPreviewPath = Path.Combine(AppContext.BaseDirectory, Constants.HtmlPreviewFile);
            File.WriteAllText(htmlPreviewPath, sb.ToString(), Encoding.UTF8);

            Process.Start(new ProcessStartInfo
            {
                FileName = htmlPreviewPath,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Ошибка при генерации HTML: {ex.Message}");
        }
    }

    [RelayCommand]
    private void Save()
    {
        _jsonFileService.Save(Path.Combine(AppContext.BaseDirectory, Constants.StructFile), Items);
    }

    [RelayCommand]
    private void Delete(FormItem? item)
    {
        if (item != null)
        {
            Items.Remove(item);
        }
    }

    [RelayCommand]
    private async Task OpenAbout(Window ownerWindow)
    {
        if (ownerWindow is null) return;

        var aboutWindow = new AboutWindow()
        {
            DataContext = new AboutWindowViewModel()
        };

        await aboutWindow.ShowDialog(ownerWindow);
    }
}
