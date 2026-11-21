using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Lsm303Reader;

internal sealed class Lsm303ReaderMenu : Menu
{
    public Config<bool> ExamplesLsm303Reader { get; private set; } = null!;

    internal Lsm303ReaderMenu()
    {
        if (Symbols.SensorsLsm303agr.Value)
        {
            ExamplesLsm303Reader = this.Config<bool>("EXAMPLES_LSM303_READER")
                .Prompt("LSM303 reader example")
                .Default(false)
                .Help("Enable the LSM303 reader example");
        }
    }
}
