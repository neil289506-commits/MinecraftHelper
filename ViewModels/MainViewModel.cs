using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using MinecraftHelper.Commands;
using MinecraftHelper.Models;

namespace MinecraftHelper.ViewModels;

/// <summary>
/// Hosts the main navigation and currently selected view model.
/// </summary>
public sealed partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private object? _currentViewModel;

    [ObservableProperty]
    private string _pageTitle = "Minecraft Helper";

    public ObservableCollection<NavigationItem> NavigationItems { get; } = new()
    {
        new() { Title = "首頁", Icon = "🏠", ViewModelKey = "Home" },
        new() { Title = "座標換算", Icon = "🌍", ViewModelKey = "Coordinates" },
        new() { Title = "幾組幾個", Icon = "📦", ViewModelKey = "Stacks" },
        new() { Title = "經驗值", Icon = "⭐", ViewModelKey = "Experience" },
        new() { Title = "附魔", Icon = "📖", ViewModelKey = "Enchantments" },
        new() { Title = "設定", Icon = "⚙", ViewModelKey = "Settings" }
    };

    public RelayCommand NavigateCommand { get; }

    public MainViewModel()
    {
        NavigateCommand = new RelayCommand(parameter => NavigateTo(parameter as string));
        NavigateTo("Home");
    }

    public void NavigateTo(string? viewModelKey)
    {
        CurrentViewModel = viewModelKey switch
        {
            "Coordinates" => new CoordinateViewModel(),
            "Stacks" => new StackViewModel(),
            "Experience" => new ExperienceViewModel(),
            "Enchantments" => new EnchantmentViewModel(),
            "Settings" => new SettingsViewModel(),
            _ => new HomeViewModel()
        };

        PageTitle = viewModelKey switch
        {
            "Coordinates" => "座標換算",
            "Stacks" => "幾組幾個",
            "Experience" => "經驗值",
            "Enchantments" => "附魔",
            "Settings" => "設定",
            _ => "首頁"
        };
    }
}
