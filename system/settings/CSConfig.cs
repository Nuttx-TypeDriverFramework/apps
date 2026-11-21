using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Settings;

internal sealed class SettingsMenu : Menu
{
    public Config<bool> SystemSettings { get; private set; } = null!;
    public Config<int> SystemSettingsMapSize { get; private set; } = null!;
    public Config<int> SystemSettingsKeySize { get; private set; } = null!;
    public Config<int> SystemSettingsValueSize { get; private set; } = null!;
    public Config<int> SystemSettingsMaxStorages { get; private set; } = null!;
    public Config<int> SystemSettingsMaxFilename { get; private set; } = null!;
    public Config<bool> SystemSettingsCachedSaves { get; private set; } = null!;
    public Config<int> SystemSettingsCacheTimeMs { get; private set; } = null!;
    public Config<int> SystemSettingsMaxSignals { get; private set; } = null!;
    public Config<int> SystemSettingsSigno { get; private set; } = null!;

    internal SettingsMenu()
    {
        SystemSettings = this.Config<bool>("SYSTEM_SETTINGS")
            .Prompt("Settings Functions")
            .Default(false)
            .Help("The settings storage can be used to store and retrieve various\nconfigurable parameters. This storage is a RAM-based map (for fast access)\nbut one or more files can be used too (so values can persist across system\nreboots).");

        if (SystemSettings.Value)
        {
            SystemSettingsMapSize = this.Config<int>("SYSTEM_SETTINGS_MAP_SIZE")
                .Prompt("Settings storage size")
                .Default(20)
                .Help("The size of the settings storage, i.e. the\nmaximum number of settings that can be created.");

            SystemSettingsKeySize = this.Config<int>("SYSTEM_SETTINGS_KEY_SIZE")
                .Prompt("Settings key size")
                .Default(20)
                .Help("Maximum size of a setting key.");

            SystemSettingsValueSize = this.Config<int>("SYSTEM_SETTINGS_VALUE_SIZE")
                .Prompt("Settings value size")
                .Default(20)
                .Help("Maximum size of a string setting value.");

            SystemSettingsMaxStorages = this.Config<int>("SYSTEM_SETTINGS_MAX_STORAGES")
                .Prompt("Settings files")
                .Default(2)
                .Help("Maximum number of supported settings files.");

            SystemSettingsMaxFilename = this.Config<int>("SYSTEM_SETTINGS_MAX_FILENAME")
                .Prompt("Settings filename size")
                .Default(50)
                .Help("Maximum size of settings filename.");

            SystemSettingsCachedSaves = this.Config<bool>("SYSTEM_SETTINGS_CACHED_SAVES")
                .Prompt("Cache save operations")
                .Default(true)
                .Help("If enabled saving to the storages will be cached.\n\nWhenever a save is triggered, the settings will only\nbe saved in the RAM map (and will be immediately\neffective). Writes to the storages though will\nhappen after a small delay.\n\nThis improves performance greatly when multiple\nsuccessive saves are to be performed, as the actual\nwrite will happen only once, asynchronously.");

            if (SystemSettingsCachedSaves.Value)
            {
                SystemSettingsCacheTimeMs = this.Config<int>("SYSTEM_SETTINGS_CACHE_TIME_MS")
                    .Prompt("Cache Delay (ms)")
                    .Default(100)
                    .Help("Sets the delay after a setting is changed before they are written");
            }

            SystemSettingsMaxSignals = this.Config<int>("SYSTEM_SETTINGS_MAX_SIGNALS")
                .Prompt("Max. settings signals")
                .Default(2)
                .Help("Maximum number of signals that can be registered\non the settings storage.");

            SystemSettingsSigno = this.Config<int>("SYSTEM_SETTINGS_SIGNO")
                .Prompt("Signal Number to use")
                .Default(32)
                .Range(static () => RuleValue.From("32"), static () => RuleValue.From("63"))
                .Help("The Signal number to use for notifies");
        }
    }
}
