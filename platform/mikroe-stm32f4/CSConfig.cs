using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Platform.MikroeStm32f4;

internal sealed class MikroeStm32f4Menu : Menu
{
    public enum ConfigDataSaveLocation { Part, Fs, Rom }
    public Choice<ConfigDataSaveLocation> SelectedConfigDataSaveLocation { get; private set; } = null!;
    public Config<string> MikroeStm32f4ConfigdataFilename { get; private set; } = null!;

    internal MikroeStm32f4Menu()
    {
        if (Symbols.ArchBoardMikroeStm32f4.Value)
        {
            if (Symbols.PlatformConfigdata.Value)
            {
                SelectedConfigDataSaveLocation = this.Choice<ConfigDataSaveLocation>(choice =>
                {
                    choice.Prompt("Config Data save location");
                    choice.Default(ConfigDataSaveLocation.Part);

                    choice.Option(ConfigDataSaveLocation.Part, "MIKROE_STM32F4_CONFIGDATA_PART", "Dedicated FLASH partition using /dev/config");

                    choice.Option(ConfigDataSaveLocation.Fs, "MIKROE_STM32F4_CONFIGDATA_FS", "File system file");

                    choice.Option(ConfigDataSaveLocation.Rom, "MIKROE_STM32F4_CONFIGDATA_ROM", "Program ROM (R/O)");
                });

                if (SelectedConfigDataSaveLocation.Is(ConfigDataSaveLocation.Fs))
                {
                    MikroeStm32f4ConfigdataFilename = this.Config<string>("MIKROE_STM32F4_CONFIGDATA_FILENAME")
                        .Prompt("Path of file to save config data")
                        .Help("Specifies the fully qualified filename where application configuration\ndata is stored on the filesystem.");
                }
            }
        }
    }
}
