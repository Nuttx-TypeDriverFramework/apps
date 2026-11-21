using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Lis3dshReader;

internal sealed class Lis3dshReaderMenu : Menu
{
    public Config<Tristate> ExamplesLis3dshReader { get; private set; } = null!;
    public Config<string> ExamplesLis3dshReaderProgname { get; private set; } = null!;

    internal Lis3dshReaderMenu()
    {
        if (Symbols.Lis3dsh.Value)
        {
            if (Symbols.SpiExchange.Value)
            {
                ExamplesLis3dshReader = this.Config<Tristate>("EXAMPLES_LIS3DSH_READER")
                    .Prompt("LIS3DSH acceleration reader example")
                    .Default(static () => false)
                    .Help("Enable the LIS3DSH reader example");
            }
        }

        if (Symbols.ExamplesLis3dshReader.Raw)
        {
            ExamplesLis3dshReaderProgname = this.Config<string>("EXAMPLES_LIS3DSH_READER_PROGNAME")
                .Prompt("Program name")
                .Default("lis3dsh_reader")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");
        }
    }
}
