using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Hts221Reader;

internal sealed class Hts221ReaderMenu : Menu
{
    public Config<bool> ExamplesHts221Reader { get; private set; } = null!;

    internal Hts221ReaderMenu()
    {
        if (Symbols.SensorsHts221.Value)
        {
            ExamplesHts221Reader = this.Config<bool>("EXAMPLES_HTS221_READER")
                .Prompt("HTS221 reader example")
                .Default(false)
                .Help("Enable the HTS221 reader example");
        }
    }
}
