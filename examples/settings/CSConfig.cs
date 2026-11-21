using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Settings;

internal sealed class SettingsMenu : Menu
{
    public enum SelectSettingsStorageLocation { Tmpfs, Other }
    public Config<Tristate> ExamplesSettings { get; private set; } = null!;
    public Config<string> ExamplesSettingsProgname { get; private set; } = null!;
    public Config<int> ExamplesSettingsPriority { get; private set; } = null!;
    public Config<int> ExamplesSettingsStacksize { get; private set; } = null!;
    public Choice<SelectSettingsStorageLocation> SelectedSelectSettingsStorageLocation { get; private set; } = null!;
    public Config<string> ExamplesSettingsExistingStorage { get; private set; } = null!;
    public Config<string> ExamplesSettingsFilename { get; private set; } = null!;

    internal SettingsMenu()
    {
        ExamplesSettings = this.Config<Tristate>("EXAMPLES_SETTINGS")
            .Prompt("Settings example")
            .Default(static () => false)
            .Help("Enable the \"settings\" example. This uses the functions provided in\nsystem/settings to test the storage and retrieval of various\nconfigurable parameters");

        if (Symbols.ExamplesSettings.Raw)
        {
            ExamplesSettingsProgname = this.Config<string>("EXAMPLES_SETTINGS_PROGNAME")
                .Prompt("Program name")
                .Default("settings")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesSettingsPriority = this.Config<int>("EXAMPLES_SETTINGS_PRIORITY")
                .Prompt("settings task priority")
                .Default(100);

            ExamplesSettingsStacksize = this.Config<int>("EXAMPLES_SETTINGS_STACKSIZE")
                .Prompt("settings stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SelectedSelectSettingsStorageLocation = this.Choice<SelectSettingsStorageLocation>(choice =>
            {
                choice.Prompt("Select settings storage location");
                choice.Default(SelectSettingsStorageLocation.Tmpfs);

                choice.Option(SelectSettingsStorageLocation.Tmpfs, "EXAMPLES_SETTINGS_USE_TMPFS", "Use TMPFS")
                    .Help("TMPFS will be enabled and used");
                if (choice.Is(SelectSettingsStorageLocation.Tmpfs))
                {
                    Symbols.FsTmpfs.Value = true;
                }

                choice.Option(SelectSettingsStorageLocation.Other, "EXAMPLES_SETTINGS_USE_OTHER", "Use existing/other storage media");
            });

            if (SelectedSelectSettingsStorageLocation.Is(SelectSettingsStorageLocation.Other))
            {
                ExamplesSettingsExistingStorage = this.Config<string>("EXAMPLES_SETTINGS_EXISTING_STORAGE")
                    .Prompt("Path to existing storage media")
                    .Default("/mnt/mmcsd0");
            }

            ExamplesSettingsFilename = this.Config<string>("EXAMPLES_SETTINGS_FILENAME")
                .Prompt("Filename")
                .Default("settings")
                .Help("filename to be used. This append will append .txt and .bin\nto this name to use/create two settings files.");
        }
    }
}
