using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Lab3.Models;
using System.Xml.Serialization;
using System.Text.Json;
using System.Collections.Generic;


namespace Lab3.Views;

public partial class MainWindow : Window
{
    private ObservableCollection<Pracownik> pracownicy = new();
    private int nextId = 1;

    public MainWindow()
    {
        InitializeComponent();
        Tabela.ItemsSource = pracownicy;
    }

    private async void Dodaj_Click(object? sender, RoutedEventArgs e)
    {
        var okno = new OknoDodawania();
        await okno.ShowDialog(this);

        if (!string.IsNullOrWhiteSpace(okno.Imie) && !string.IsNullOrWhiteSpace(okno.Nazwisko))
        {
            pracownicy.Add(new Pracownik
            {
                Id = nextId++,
                Imie = okno.Imie,
                Nazwisko = okno.Nazwisko,
                Wiek = okno.Wiek,
                Stanowisko = okno.Stanowisko
            });
        }
    }

    private void Usun_Click(object? sender, RoutedEventArgs e)
    {
        if (Tabela.SelectedItem is Pracownik p)
            pracownicy.Remove(p);
    }

    private async void ZapiszCsv_Click(object? sender, RoutedEventArgs e)
    {
        var plik = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Wybierz lokalizację zapisu pliku CSV",
            SuggestedFileName = "pracownicy.csv",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("Pliki CSV")
                {
                    Patterns = new[] { "*.csv" }
                }
            }
        });

        if (plik != null)
        {
            var sciezka = plik.Path.LocalPath;
            ExportToCSV(sciezka);
        }
    }

    private async void OdczytajCsv_Click(object? sender, RoutedEventArgs e)
    {
        var pliki = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Wybierz plik CSV do wczytania",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Pliki CSV")
                {
                    Patterns = new[] { "*.csv" }
                }
            }
        });

        if (pliki.Count > 0)
        {
            var sciezka = pliki[0].Path.LocalPath;
            LoadCSV(sciezka);
        }
    }

    private void ExportToCSV(string filePath)
    {
        string csvContent = "Id,Imie,Nazwisko,Wiek,Stanowisko" + System.Environment.NewLine;

        foreach (var p in pracownicy)
        {
            csvContent += $"{p.Id},{p.Imie},{p.Nazwisko},{p.Wiek},{p.Stanowisko}" + System.Environment.NewLine;
        }

        File.WriteAllText(filePath, csvContent);
    }

    private void LoadCSV(string filePath)
    {
        if (!File.Exists(filePath))
            return;

        string[] lines = File.ReadAllLines(filePath);

        pracownicy.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] values = lines[i].Split(',');

            if (values.Length == 5)
            {
                pracownicy.Add(new Pracownik
                {
                    Id = int.Parse(values[0]),
                    Imie = values[1],
                    Nazwisko = values[2],
                    Wiek = int.Parse(values[3]),
                    Stanowisko = values[4]
                });
            }
        }

        if (pracownicy.Count > 0)
            nextId = pracownicy.Max(p => p.Id) + 1;
        else
            nextId = 1;
    }
    
    private async void ZapiszXml_Click(object? sender, RoutedEventArgs e)
    {
        var plik = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Zapisz XML",
            SuggestedFileName = "pracownicy.xml",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("Pliki XML")
                {
                    Patterns = new[] { "*.xml" }
                }
            }
        });

        if (plik != null)
        {
            var serializer = new XmlSerializer(typeof(List<Pracownik>));
            using var writer = new StreamWriter(plik.Path.LocalPath);
            serializer.Serialize(writer, pracownicy.ToList());
        }
    }
    private async void OdczytajXml_Click(object? sender, RoutedEventArgs e)
    {
        var pliki = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Odczytaj XML",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Pliki XML")
                {
                    Patterns = new[] { "*.xml" }
                }
            }
        });

        if (pliki.Count > 0)
        {
            var serializer = new XmlSerializer(typeof(List<Pracownik>));
            using var reader = new StreamReader(pliki[0].Path.LocalPath);

            var lista = (List<Pracownik>)serializer.Deserialize(reader);

            pracownicy.Clear();
            foreach (var p in lista)
                pracownicy.Add(p);

            nextId = pracownicy.Any() ? pracownicy.Max(p => p.Id) + 1 : 1;
        }
    }
    private async void ZapiszJson_Click(object? sender, RoutedEventArgs e)
    {
        var plik = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Zapisz JSON",
            SuggestedFileName = "pracownicy.json",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("Pliki JSON")
                {
                    Patterns = new[] { "*.json" }
                }
            }
        });

        if (plik != null)
        {
            string json = JsonSerializer.Serialize(pracownicy.ToList());
            File.WriteAllText(plik.Path.LocalPath, json);
        }
    }
}