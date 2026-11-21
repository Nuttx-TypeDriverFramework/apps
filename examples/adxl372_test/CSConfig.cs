using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Adxl372Test;

internal sealed class Adxl372TestMenu : Menu
{
    public Config<Tristate> ExamplesAdxl372Test { get; private set; } = null!;
    public Config<string> ExamplesAdxl372TestProgname { get; private set; } = null!;
    public Config<int> ExamplesAdxl372TestPriority { get; private set; } = null!;
    public Config<int> ExamplesAdxl372TestStacksize { get; private set; } = null!;

    internal Adxl372TestMenu()
    {
        if (Symbols.SensorsAdxl372.Value)
        {
            ExamplesAdxl372Test = this.Config<Tristate>("EXAMPLES_ADXL372_TEST")
                .Prompt("ADXL372 test program")
                .Default(static () => false)
                .Help("Enable the ADXL372 sensor SPI test program.");
        }

        if (Symbols.ExamplesAdxl372Test.Raw)
        {
            ExamplesAdxl372TestProgname = this.Config<string>("EXAMPLES_ADXL372_TEST_PROGNAME")
                .Prompt("Program name")
                .Default("adxl372_test")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesAdxl372TestPriority = this.Config<int>("EXAMPLES_ADXL372_TEST_PRIORITY")
                .Prompt("adxl372_test task priority")
                .Default(100);

            ExamplesAdxl372TestStacksize = this.Config<int>("EXAMPLES_ADXL372_TEST_STACKSIZE")
                .Prompt("adxl372_test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
