using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Lsm330spiTest;

internal sealed class Lsm330spiTestMenu : Menu
{
    public Config<Tristate> ExamplesLsm330spiTest { get; private set; } = null!;
    public Config<string> ExamplesLsm330spiTestProgname { get; private set; } = null!;
    public Config<int> ExamplesLsm330spiTestPriority { get; private set; } = null!;
    public Config<int> ExamplesLsm330spiTestStacksize { get; private set; } = null!;

    internal Lsm330spiTestMenu()
    {
        if (Symbols.SensorsLsm330spi.Value)
        {
            ExamplesLsm330spiTest = this.Config<Tristate>("EXAMPLES_LSM330SPI_TEST")
                .Prompt("LSM330 SPI test program")
                .Default(static () => false)
                .Help("Enable the LSM330 sensor SPI test program.");
        }

        if (Symbols.ExamplesLsm330spiTest.Raw)
        {
            ExamplesLsm330spiTestProgname = this.Config<string>("EXAMPLES_LSM330SPI_TEST_PROGNAME")
                .Prompt("Program name")
                .Default("lsm330spi_test")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesLsm330spiTestPriority = this.Config<int>("EXAMPLES_LSM330SPI_TEST_PRIORITY")
                .Prompt("lsm330spi_test task priority")
                .Default(100);

            ExamplesLsm330spiTestStacksize = this.Config<int>("EXAMPLES_LSM330SPI_TEST_STACKSIZE")
                .Prompt("lsm330spi_test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
