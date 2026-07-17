using System;
using System.Runtime.InteropServices;
using System.Windows;
using MinecraftHelper.Services;

namespace MinecraftHelper;

public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        InitializeConsole();
        Log("啟動 Minecraft Helper...");

        var window = new MainWindow();
        MainWindow = window;

        try
        {
            var settingsService = new SettingsService();
            await settingsService.LoadAsync();
            Log("設定載入完成。\n");
        }
        catch (Exception exception)
        {
            Log($"設定載入失敗：{exception}");
        }

        window.Show();
        Log("主視窗已開啟。");
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Log("應用程式結束。");
        base.OnExit(e);
    }

    private const int ATTACH_PARENT_PROCESS = -1;

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool AllocConsole();

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool AttachConsole(int dwProcessId);

    private static void InitializeConsole()
    {
        if (!AttachConsole(ATTACH_PARENT_PROCESS))
        {
            AllocConsole();
        }
    }

    public static void Log(string message)
    {
        try
        {
            var output = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            Console.WriteLine(output);
        }
        catch
        {
            // 當沒有可用主控台時忽略
        }
    }
}