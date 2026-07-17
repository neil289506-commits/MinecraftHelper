using CommunityToolkit.Mvvm.ComponentModel;

namespace MinecraftHelper.ViewModels;

/// <summary>
/// View model for the home dashboard page.
/// </summary>
public sealed partial class HomeViewModel : ObservableObject
{
    public string Version => "1.0.0";

    public string UpdateInfo => "加入 MVVM 與多頁面介面，支援深色主題與設定持久化。";
}
