using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Lab3.Views;

public partial class OknoDodawania : Window
{
    public string Imie { get; private set; } = "";
    public string Nazwisko { get; private set; } = "";
    public int Wiek { get; private set; }
    public string Stanowisko { get; private set; } = "";

    public OknoDodawania()
    {
        InitializeComponent();
    }

    private void OK_Click(object? sender, RoutedEventArgs e)
    {
        Imie = PoleImie.Text ?? "";
        Nazwisko = PoleNazwisko.Text ?? "";

        if (int.TryParse(PoleWiek.Text, out int wiek))
            Wiek = wiek;

        if (PoleStanowisko.SelectedItem is ComboBoxItem wybraneStanowisko)
            Stanowisko = wybraneStanowisko.Content?.ToString() ?? "";

        Close();
    }

    private void Anuluj_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}