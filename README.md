# Minecraft Helper

簡短說明

- 這是基於 WPF (.NET 8) 的小工具，提供堆疊、座標換算、附魔與經驗值等功能。
- `Calculator` 頁面已移除（不再包含計算機功能）。
- 側邊選單背景已固定為黑色。

快速開始

1. 建置

```powershell
dotnet build
```

2. 執行（開發模式）

```powershell
dotnet run
```

3. 發佈（產生 x64 發行檔）

```powershell
dotnet publish -c Release -r win-x64 --self-contained false /p:PublishSingleFile=false
```

輸出路徑

- build（偵錯）: `bin\Debug\net8.0-windows\win-x64\`
- 發佈（Release）: `bin\Release\net8.0-windows\win-x64\publish\`

開發注意事項

- 若遇到 MSBuild 鎖檔警告（MSB3026），請關閉正在執行的 `Minecraft Helper.exe`，再重新建置。
- 若要恢復 Calculator 或重新加入新頁面，請在 `Views` 與 `ViewModels` 目錄新增相應檔案並註冊到導覽清單。

聯絡

如需進一步修改，請在專案中開啟對應的 `Views`、`ViewModels` 或 `Services` 檔案進行編輯。

安裝程式（Inno Setup）

- 專案已提供 Inno Setup 腳本：`installer\MinecraftHelper.iss`，預設會打包 `bin\Release\net8.0-windows\win-x64\publish\` 的所有檔案。
- 若尚未安裝 Inno Setup，請先到 https://jrsoftware.org/ 下載並安裝 Inno Setup。
- 使用命令列編譯（安裝 Inno Setup 後）：

```powershell
ISCC installer\MinecraftHelper.iss
```

編譯成功後會在腳本同目錄產生 `MinecraftHelperInstaller.exe`（或依 `OutputBaseFilename` 設定）。

注意：請先執行 `dotnet publish -c Release -r win-x64` 並確認 `publish` 資料夾存在且包含 `Minecraft Helper.exe`，否則安裝程式內不會包含執行檔。
