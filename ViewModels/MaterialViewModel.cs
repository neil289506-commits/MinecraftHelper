using System.Collections.ObjectModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using MinecraftHelper.Commands;
using MinecraftHelper.Models;
using MinecraftHelper.Services;

namespace MinecraftHelper.ViewModels;

/// <summary>
/// View model for material requirements.
/// </summary>
public sealed partial class MaterialViewModel : ObservableObject
{
    private readonly MaterialService _materialService = new();

    [ObservableProperty]
    private string _quantity = string.Empty;

    [ObservableProperty]
    private string _itemInput = string.Empty;

    [ObservableProperty]
    private string _txtOutput = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private ObservableCollection<MaterialRequirementData> _materials = new();

    public RelayCommand CalculateCommand { get; }

    public RelayCommand ClearCommand { get; }

    public RelayCommand ConvertToTxtCommand { get; }

    public MaterialViewModel()
    {
        CalculateCommand = new RelayCommand(_ => Calculate());
        ClearCommand = new RelayCommand(_ => Reset());
        ConvertToTxtCommand = new RelayCommand(_ => ConvertToTxt());
        Materials = new ObservableCollection<MaterialRequirementData>(_materialService.GetMaterials());
    }

    private void Calculate()
    {
        ErrorMessage = string.Empty;

        if (!int.TryParse(Quantity, out var quantity) || quantity < 0)
        {
            ErrorMessage = "請輸入有效的數量。";
            return;
        }

        var updated = _materialService.Calculate(quantity);
        Materials = new ObservableCollection<MaterialRequirementData>(
            _materialService.GetMaterials().Select(material => new MaterialRequirementData
            {
                Name = material.Name,
                ItemId = material.ItemId,
                Unit = material.Unit,
                AmountPerUnit = updated[material.Name]
            }));
    }

    private void Reset()
    {
        Quantity = string.Empty;
        ItemInput = string.Empty;
        TxtOutput = string.Empty;
        ErrorMessage = string.Empty;
        Materials = new ObservableCollection<MaterialRequirementData>(_materialService.GetMaterials());
    }

    private void ConvertToTxt()
    {
        ErrorMessage = string.Empty;
        TxtOutput = string.Empty;

        if (string.IsNullOrWhiteSpace(ItemInput))
        {
            ErrorMessage = "請輸入格式為 minecraft:item | 數量。";
            return;
        }

        var parts = ItemInput.Split('|', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2 || !int.TryParse(parts[1], out var amount) || amount < 0)
        {
            ErrorMessage = "格式錯誤，請輸入 minecraft:item | 數量。";
            return;
        }

        var itemName = parts[0].Trim();
        if (string.IsNullOrEmpty(itemName))
        {
            ErrorMessage = "請輸入正確的物品名稱。";
            return;
        }

        if (!itemName.StartsWith("minecraft:", StringComparison.OrdinalIgnoreCase))
        {
            itemName = $"minecraft:{itemName}";
        }

        TxtOutput = $"{itemName} {amount}";

        try
        {
            var outputPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "item-conversion.txt");
            File.WriteAllText(outputPath, TxtOutput);
        }
        catch
        {
            // 如果寫入失敗，仍保留轉換結果
        }
    }
}
