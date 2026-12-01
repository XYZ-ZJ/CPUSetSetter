using CommunityToolkit.Mvvm.ComponentModel;
using CPUSetSetter.Platforms;
using CPUSetSetter.Themes;
using CPUSetSetter.UI.Tabs.Processes;
using System.Collections.ObjectModel;


namespace CPUSetSetter.Config.Models
{
    public partial class AppConfig : ObservableConfigObject
    {
        private static bool _exists = false;
        public static readonly AppConfig Instance = AppConfigFile.Load();
        public static AppConfig Load() => Instance; // Function to more explicitly control when the config gets loaded

        private Task? _saveTask = null;

        // Masks that can be used by program rules and rule templates
        public ObservableCollection<LogicalProcessorMask> LogicalProcessorMasks { get; }
        // Program rules that define which mask should be used on a specific program
        public ObservableCollection<ProgramRule> ProgramRules { get; }
        // Rules with optional wildcards that can automatically create program rules
        public ObservableCollection<RuleTemplate> RuleTemplates { get; }

        [ObservableProperty]
        private bool _muteHotkeySound;

        [ObservableProperty]
        private bool _startMinimized;

        [ObservableProperty]
        private bool _disableWelcomeMessage;

        [ObservableProperty]
        private bool _showGameModePopup;

        [ObservableProperty]
        private bool _showUpdatePopup;

        [ObservableProperty]
        private bool _clearMasksOnClose;

        [ObservableProperty]
        private Theme _uiTheme;

        public bool IsFirstRun { get; }

        private readonly Lock _saveTaskLock = new();
        private bool _isSaving = false;

        public AppConfig(List<LogicalProcessorMask> logicalProcessorMasks,
            List<ProgramRule> programRules,
            List<RuleTemplate> ruleTemplates,
            bool muteHotkeySound,
            bool startMinimized,
            bool disableWelcomeMessage,
            bool showGameModePopup,
            bool showUpdatePopup,
            bool clearMasksOnClose,
            Theme uiTheme,
            bool generateDefaultMasks,
            bool isFirstRun,
            int configVersion)
        {
            if (_exists)
            {
                throw new InvalidOperationException("Only a single AppConfig can be constructed in the app's lifetime");
            }
            _exists = true;

            LogicalProcessorMasks = new(logicalProcessorMasks);
            ProgramRules = new(programRules);
            RuleTemplates = new(ruleTemplates);
            _muteHotkeySound = muteHotkeySound;
            _startMinimized = startMinimized;
            _disableWelcomeMessage = disableWelcomeMessage;
            _showGameModePopup = showGameModePopup;
            _showUpdatePopup = showUpdatePopup;
            _clearMasksOnClose = clearMasksOnClose;
            _uiTheme = uiTheme;
            IsFirstRun = isFirstRun;

            if (!DisableWelcomeMessage)
            {
                WindowLogger.Write(
                    "欢迎使用！您可以在此处为进程应用核心掩码，所有更改都会自动保存并在下次进程运行时自动生效。\n" +
                    "您可以在“核心掩码”选项卡中自定义掩码与快捷键；进阶用户可在“规则”选项卡中为整个文件夹创建规则模板。\n" +
                    "希望这款工具对您有所帮助！如有任何问题、建议或反馈，欢迎在 GitHub 上提交 Issue！\n");
            }

            if (CpuInfo.DieDetectionFailed && CpuInfo.Manufacturer == Manufacturer.AMD)
            {
                WindowLogger.Write("提示：Windows 10 上无法自动检测 CCD。如果您使用的是多 CCD 处理器，需要手动创建 CCD 核心掩码。");
            }

            bool hasChangesToSave = false;

            if (generateDefaultMasks)
            {
                // Create a default set of masks for this system's CPU
                List<string> names = [];
                foreach ((string name, List<bool> boolMask) in CpuInfo.DefaultLogicalProcessorMasks)
                {
                    names.Add(name);
                    LogicalProcessorMasks.Add(new(name, MaskApplyType.CPUSet, boolMask, []));
                }
                if (names.Count > 0)
                {
                    hasChangesToSave = true;
                    WindowLogger.Write($"已创建以下默认核心掩码：{string.Join(", ", names)}");
                }
            }

            if (MigrateConfig(configVersion))
            {
                hasChangesToSave = true;
            }

            if (hasChangesToSave)
            {
                Save();
            }

            SaveOnCollectionChanged(LogicalProcessorMasks);
            SaveOnCollectionChanged(ProgramRules);
            SaveOnCollectionChanged(RuleTemplates);

            AppTheme.ApplyTheme(UiTheme);
        }

        /// <summary>
        /// Initiate a config save. The saving is delayed by a few milliseconds so that bulk changes don't do 30+ saves in a row
        /// </summary>
        public void Save()
        {
            using (_saveTaskLock.EnterScope())
            {
                if (!_isSaving)
                {
                    _isSaving = true;
                    _saveTask = App.Current.Dispatcher.BeginInvoke(DelayedSave).Task;
                }
            }
        }

        private async Task DelayedSave()
        {
            await Task.Delay(30);

            using (_saveTaskLock.EnterScope())
            {
                AppConfigFile.Save(this);
                _isSaving = false;
            }
        }

        public void WaitForSave()
        {
            _saveTask?.Wait();
        }

        partial void OnUiThemeChanged(Theme value)
        {
            AppTheme.ApplyTheme(value);
        }

        private bool MigrateConfig(int loadedConfigVersion)
        {
            bool hasMigrated = loadedConfigVersion < AppConfigFile.ConfigVersion;

            if (loadedConfigVersion < 2)
            {
                // Config 1 -> 2 migration
                // New default masks were added. If they are not present yet, add them to the user's config
                List<string> newNames = [];
                foreach ((string name, List<bool> boolMask) in CpuInfo.DefaultLogicalProcessorMasks)
                {
                    if (!LogicalProcessorMasks.Any(existing => existing.Name == name))
                    {
                        newNames.Add(name);
                        LogicalProcessorMasks.Add(new(name, MaskApplyType.CPUSet, boolMask, []));
                    }
                }
                if (newNames.Count > 0)
                {
                    WindowLogger.Write($"已创建以下新的默认核心掩码：{string.Join(", ", newNames)}");
                }
            }

            return hasMigrated;
        }
    }
}
