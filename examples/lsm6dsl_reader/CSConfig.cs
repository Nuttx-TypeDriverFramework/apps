using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Lsm6dslReader;

internal sealed class Lsm6dslReaderMenu : Menu
{
    public Config<bool> ExamplesLsm6dslReader { get; private set; } = null!;

    internal Lsm6dslReaderMenu()
    {
        if (Symbols.SensorsLsm6dsl.Value)
        {
            ExamplesLsm6dslReader = this.Config<bool>("EXAMPLES_LSM6DSL_READER")
                .Prompt("LSM6DSL reader example")
                .Default(false)
                .Help("Enable the LSM6DSL reader example");
        }
    }
}
