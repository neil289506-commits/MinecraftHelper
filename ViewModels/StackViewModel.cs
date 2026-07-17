using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using MinecraftHelper.Commands;
using MinecraftHelper.Services;

namespace MinecraftHelper.ViewModels;

/// <summary>
/// View model for grouping calculations.
/// </summary>
public sealed partial class StackViewModel : ObservableObject
{
    private readonly MinecraftService _minecraftService = new();

    [ObservableProperty]
    private string _itemCount = string.Empty;

    [ObservableProperty]
    private int _selectedStackSize = 64;

    [ObservableProperty]
    private string _result = string.Empty;

    public RelayCommand CalculateCommand { get; }

    public StackViewModel()
    {
        CalculateCommand = new RelayCommand(_ => Calculate());
    }

    private void Calculate()
    {
        if (!TryParseItemCount(ItemCount, SelectedStackSize, out var total))
        {
            Result = "請輸入有效數量，例如 128、2組 5個 或 2*64。";
            return;
        }

        Result = _minecraftService.CalculateStack(total, SelectedStackSize);
    }

    private static bool TryParseItemCount(string? input, int stackSize, out int total)
    {
        total = 0;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        input = input.Trim();
        if (int.TryParse(input, out total) && total >= 0)
        {
            return true;
        }

        var groupMatch = Regex.Match(input, @"^(?<groups>\d+)\s*組\s*(?<remain>\d+)\s*個$", RegexOptions.IgnoreCase);
        if (groupMatch.Success && int.TryParse(groupMatch.Groups["groups"].Value, out var groups) && int.TryParse(groupMatch.Groups["remain"].Value, out var remain))
        {
            total = groups * stackSize + remain;
            return true;
        }

        var multiMatch = Regex.Match(input, @"^(?<count>\d+)\s*(?:x|\*)\s*(?<size>\d+)$", RegexOptions.IgnoreCase);
        if (multiMatch.Success && int.TryParse(multiMatch.Groups["count"].Value, out var count) && int.TryParse(multiMatch.Groups["size"].Value, out var size))
        {
            total = count * size;
            return true;
        }

        return false;
    }
}
