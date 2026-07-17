using CommunityToolkit.Mvvm.ComponentModel;
using MinecraftHelper.Commands;
using MinecraftHelper.Services;

namespace MinecraftHelper.ViewModels;

/// <summary>
/// View model for Minecraft experience calculations.
/// </summary>
public sealed partial class ExperienceViewModel : ObservableObject
{
    private readonly ExperienceService _experienceService = new();

    [ObservableProperty]
    private string _startLevel = "0";

    [ObservableProperty]
    private string _endLevel = "30";

    [ObservableProperty]
    private string _totalXp = string.Empty;

    [ObservableProperty]
    private string _result = string.Empty;

    public RelayCommand CalculateCommand { get; }

    public RelayCommand ReverseLookupCommand { get; }

    public ExperienceViewModel()
    {
        CalculateCommand = new RelayCommand(_ => CalculateXp());
        ReverseLookupCommand = new RelayCommand(_ => ReverseLookup());
    }

    private void CalculateXp()
    {
        if (!int.TryParse(StartLevel, out var start) || !int.TryParse(EndLevel, out var end))
        {
            Result = "請輸入有效等級";
            return;
        }

        var xp = _experienceService.GetTotalXp(end) - _experienceService.GetTotalXp(start);
        Result = $"需 {xp} XP";
    }

    private void ReverseLookup()
    {
        if (!int.TryParse(TotalXp, out var total))
        {
            Result = "請輸入有效 XP";
            return;
        }

        Result = $"等級為 {_experienceService.GetLevelFromXp(total)}";
    }
}
