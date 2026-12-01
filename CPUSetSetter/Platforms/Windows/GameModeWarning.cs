using CPUSetSetter.Config.Models;
using CPUSetSetter.UI.Tabs.Processes;
using Microsoft.Win32;
using System.Diagnostics;
using System.Windows;


namespace CPUSetSetter.Platforms
{
    /// <summary>
    /// Windows Game Mode is abysmal to gaming performance when combined with CPU Set Setter.
    /// Warn the user, and encourage them to turn it off, or experiment with it on.
    /// </summary>
    public static class WindowsGameModeWarning
    {
        public static void ShowIfEnabled()
        {
            if (!GameModeEnabled())
                return;

            WindowLogger.Write("警告：Windows 游戏模式已开启。这可能会在游戏中使用 CPU Set Setter 时对游戏性能或稳定性产生严重负面影响。");

            if (AppConfig.Instance.ShowGameModePopup)
            {
                App.Current.Dispatcher.InvokeAsync(() =>
                {
                    MessageBoxResult result = MessageBox.Show(
                        "当前已开启 Windows 游戏模式。\n" +
                        "在 AMD CPU 上，游戏模式已知会与 CPU Set Setter 冲突，导致帧率下降甚至游戏崩溃。\n" +
                        "目前尚不确定 Intel CPU 是否受此影响，如果您使用的是 Intel 处理器，欢迎在 GitHub 上反馈您的测试结果！\n\n" +
                        "是否要打开 Windows 游戏模式设置页面？\n\n" +
                        "（可在“设置”选项卡中关闭此弹窗）",
                        "CPU Set Setter：Windows 游戏模式警告",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        OpenGameModeSettings();
                    }
                });
            }
        }

        private static bool GameModeEnabled()
        {
            using RegistryKey? gameBarKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\GameBar");
            if (gameBarKey is null)
                return false;

            object? gameModeValue = gameBarKey.GetValue("AutoGameModeEnabled");
            if (gameModeValue is int value)
                return value != 0;

            return false;
        }

        private static void OpenGameModeSettings()
        {
            Process.Start(new ProcessStartInfo { FileName = "ms-settings:gaming-gamemode", UseShellExecute = true });
        }
    }
}
