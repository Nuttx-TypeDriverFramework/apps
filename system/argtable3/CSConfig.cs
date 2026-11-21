using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Argtable3;

internal sealed class Argtable3Menu : Menu
{
    public Config<bool> SystemArgtable3 { get; private set; } = null!;
    public Config<string> SystemArgtable3Version { get; private set; } = null!;
    public Config<Tristate> SystemArgtable3Test { get; private set; } = null!;
    public Config<string> SystemArgtable3TestProgname { get; private set; } = null!;
    public Config<int> SystemArgtable3TestPriority { get; private set; } = null!;
    public Config<int> SystemArgtable3TestStacksize { get; private set; } = null!;

    internal Argtable3Menu()
    {
        SystemArgtable3 = this.Config<bool>("SYSTEM_ARGTABLE3")
            .Prompt("ARGTABLE3 library")
            .Default(false)
            .Help("Enables the ARGTABLE3 library.");

        if (SystemArgtable3.Value)
        {
            SystemArgtable3Version = this.Config<string>("SYSTEM_ARGTABLE3_VERSION")
                .Prompt("ARGTABLE3 Version")
                .Default("3.2.0.7402e6e");

            SystemArgtable3Test = this.Config<Tristate>("SYSTEM_ARGTABLE3_TEST")
                .Prompt("System Argtable3 Test")
                .Default(static () => false)
                .Help("test application for argtable3");

            if (Symbols.SystemArgtable3Test.Raw)
            {
                SystemArgtable3TestProgname = this.Config<string>("SYSTEM_ARGTABLE3_TEST_PROGNAME")
                    .Prompt("Test program name")
                    .Default("argtable3_test")
                    .Help("Argtable3 test application name");

                SystemArgtable3TestPriority = this.Config<int>("SYSTEM_ARGTABLE3_TEST_PRIORITY")
                    .Prompt("Test application priority")
                    .Default(100);

                SystemArgtable3TestStacksize = this.Config<int>("SYSTEM_ARGTABLE3_TEST_STACKSIZE")
                    .Prompt("Test application stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }
        }
    }
}
