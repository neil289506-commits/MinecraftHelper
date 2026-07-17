using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using MinecraftHelper.Models;
using MinecraftHelper.Services;

namespace MinecraftHelper.ViewModels;

/// <summary>
/// View model for enchantment reference data.
/// </summary>
public sealed partial class EnchantmentViewModel : ObservableObject
{
    private readonly EnchantmentService _enchantmentService = new();

    [ObservableProperty]
    private ObservableCollection<EnchantmentGroupData> _groups = new();

    public EnchantmentViewModel()
    {
        Groups = new ObservableCollection<EnchantmentGroupData>(_enchantmentService.GetEnchantmentGroups());
    }
}
