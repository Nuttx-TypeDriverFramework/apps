using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Etl;

internal sealed class EtlMenu : Menu
{
    public Config<Tristate> ExamplesEtl { get; private set; } = null!;

    internal EtlMenu()
    {
        if (Symbols.HaveCxx.Value && Symbols.Etl.Value)
        {
            ExamplesEtl = this.Config<Tristate>("EXAMPLES_ETL")
                .Prompt("Embedded Template Library (ETL) C++ example")
                .Default(static () => false)
                .Help("Enable the ETL C++ example which showcases the etl::vector container\nand C++11 iterator");
        }
    }
}
