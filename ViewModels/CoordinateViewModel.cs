using CommunityToolkit.Mvvm.ComponentModel;
using MinecraftHelper.Commands;
using MinecraftHelper.Services;

namespace MinecraftHelper.ViewModels;

/// <summary>
/// View model for coordinate conversion tools.
/// </summary>
public sealed partial class CoordinateViewModel : ObservableObject
{
    private readonly MinecraftService _minecraftService = new();

    [ObservableProperty]
    private string _xValue = string.Empty;

    [ObservableProperty]
    private string _zValue = string.Empty;

    [ObservableProperty]
    private string _result = string.Empty;

    public RelayCommand ConvertToNetherCommand { get; }

    public RelayCommand ConvertToOverworldCommand { get; }

    public CoordinateViewModel()
    {
        ConvertToNetherCommand = new RelayCommand(_ => ConvertToNether());
        ConvertToOverworldCommand = new RelayCommand(_ => ConvertToOverworld());
    }

    private void ConvertToNether()
    {
        if (!double.TryParse(XValue, out var x) || !double.TryParse(ZValue, out var z))
        {
            Result = "請輸入有效座標";
            return;
        }

        Result = _minecraftService.ConvertToNether(x, z);
    }

    private void ConvertToOverworld()
    {
        if (!double.TryParse(XValue, out var x) || !double.TryParse(ZValue, out var z))
        {
            Result = "請輸入有效座標";
            return;
        }

        Result = _minecraftService.ConvertToOverworld(x, z);
    }
}
