using CommunityToolkit.Mvvm.ComponentModel;
using MinecraftHelper.Commands;
using MinecraftHelper.Models;
using MinecraftHelper.Services;

namespace MinecraftHelper.ViewModels;

/// <summary>
/// View model for settings and theme selection.
/// </summary>
public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly SettingsService _settingsService = new();

    [ObservableProperty]
    private string _selectedFont = "Segoe UI";

    [ObservableProperty]
    private double _fontSize = 14;

    [ObservableProperty]
    private double _animationSpeed = 1.0;

    [ObservableProperty]
    private double _windowOpacity = 0.96;

    [ObservableProperty]
    private string _selectedLanguage = "中文";

    public RelayCommand SaveCommand { get; }

    public SettingsViewModel()
    {
        SaveCommand = new RelayCommand(_ => Save());
        Load();
    }

    private async void Load()
    {
        var settings = await _settingsService.LoadAsync();
        SelectedFont = settings.FontFamily;
        FontSize = settings.FontSize;
        AnimationSpeed = settings.AnimationSpeed;
        WindowOpacity = settings.WindowOpacity;
        SelectedLanguage = settings.Language;
    }

    private async void Save()
    {
        var settings = new AppSettings
        {
            FontFamily = SelectedFont,
            FontSize = FontSize,
            AnimationSpeed = AnimationSpeed,
            WindowOpacity = WindowOpacity,
            Language = SelectedLanguage
        };

        await _settingsService.SaveAsync(settings);
    }
}
