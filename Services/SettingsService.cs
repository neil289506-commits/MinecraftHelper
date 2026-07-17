using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using MinecraftHelper.Models;

namespace MinecraftHelper.Services;

/// <summary>
/// Handles persistence and application of user settings.
/// </summary>
public sealed class SettingsService
{
    private readonly string _settingsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");

    public AppSettings Settings { get; private set; } = new();

    public async Task<AppSettings> LoadAsync()
    {
        if (!File.Exists(_settingsPath))
        {
            Settings = new AppSettings();
            await SaveAsync(Settings);
            return Settings;
        }

        try
        {
            var json = await File.ReadAllTextAsync(_settingsPath);
            Settings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
        }
        catch
        {
            Settings = new AppSettings();
        }

        ApplySettings(Settings);
        return Settings;
    }

    public async Task SaveAsync(AppSettings settings)
    {
        Settings = settings;
        var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_settingsPath, json);
        ApplySettings(settings);
    }

    public void ApplySettings(AppSettings settings)
    {
        var app = Application.Current;
        if (app?.MainWindow is not Window window)
        {
            return;
        }

        window.Opacity = settings.WindowOpacity;
        window.FontFamily = new FontFamily(settings.FontFamily);
        window.FontSize = settings.FontSize;

        var palette = CreatePalette("#000000", "#000000", "#000000", "#FFFFFF", "#CCCCCC", "#FFFFFF", "#FFFFFF");

        app.Resources["WindowBrush"] = new SolidColorBrush(palette.WindowColor);
        app.Resources["CardBrush"] = new SolidColorBrush(palette.CardColor);
        app.Resources["PanelBrush"] = new SolidColorBrush(palette.PanelColor);
        app.Resources["MenuBrush"] = new SolidColorBrush(Colors.Black);
        app.Resources["AccentBrush"] = new SolidColorBrush(palette.AccentColor);
        app.Resources["AccentHoverBrush"] = new SolidColorBrush(palette.AccentHoverColor);
        app.Resources["TextBrush"] = new SolidColorBrush(palette.TextColor);
        app.Resources["MenuTextBrush"] = new SolidColorBrush(InvertColor(palette.TextColor));
        app.Resources["MutedBrush"] = new SolidColorBrush(palette.MutedColor);
        app.Resources["BorderBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3F4750")!);
    }

    private static Color InvertColor(Color color)
    {
        return Color.FromRgb((byte)(255 - color.R), (byte)(255 - color.G), (byte)(255 - color.B));
    }

    private static ThemePalette CreatePalette(string window, string card, string panel, string accent, string accentHover, string text, string muted)
        => new(
            (Color)ColorConverter.ConvertFromString(window)!,
            (Color)ColorConverter.ConvertFromString(card)!,
            (Color)ColorConverter.ConvertFromString(panel)!,
            (Color)ColorConverter.ConvertFromString(accent)!,
            (Color)ColorConverter.ConvertFromString(accentHover)!,
            (Color)ColorConverter.ConvertFromString(text)!,
            (Color)ColorConverter.ConvertFromString(muted)!);

    private sealed record ThemePalette(Color WindowColor, Color CardColor, Color PanelColor, Color AccentColor, Color AccentHoverColor, Color TextColor, Color MutedColor);
}
