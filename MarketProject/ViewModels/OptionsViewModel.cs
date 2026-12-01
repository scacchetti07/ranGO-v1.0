using System.Collections.ObjectModel;
using System.Diagnostics;
using Avalonia;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Rango.App.ViewModels;

public partial class OptionsViewModel : ViewModelBase
{
    private const string _light = "Claro";
    private const string _dark = "Escuro";

    [ObservableProperty]
    private string _currentAppTheme;

    partial void OnCurrentAppThemeChanged(string value)
    {
        var theme = GetTheme(value);
        if (theme is null) return;
        Application.Current.RequestedThemeVariant = theme;
    }

    public OptionsViewModel()
    {
        Themes = new ObservableCollection<string> { _dark, _light };
        DefaultThemes();
    }

    public void DefaultThemes()
    {
        CurrentAppTheme = _dark;
    }

    [RelayCommand]
    private void AccessWebSite()
    {
        ProcessStartInfo psi = new ProcessStartInfo
        {
            FileName = "https://pietromauergodoy.github.io/ranGO_WebSite/",
            UseShellExecute = true
        };
        Process.Start(psi);
    }

    [RelayCommand]
    private void SentAMailTo()
    {
        ProcessStartInfo psi = new ProcessStartInfo
        {
            FileName = "mailto:rangoemp@gmail.com",
            UseShellExecute = true
        };
        Process.Start(psi);
    }

    public ObservableCollection<string> Themes { get; }

    public ThemeVariant GetTheme(string value)
    {
        return value switch
        {
            _light => ThemeVariant.Light,
            _dark => ThemeVariant.Dark,
            _ => null
        };
    }
}