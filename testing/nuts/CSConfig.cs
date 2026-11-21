using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Nuts;

internal sealed class NutsMenu : Menu
{
    public Config<Tristate> TestingNuts { get; private set; } = null!;
    public Config<string> TestingNutsProgname { get; private set; } = null!;
    public Config<int> TestingNutsStacksize { get; private set; } = null!;
    public NutsTestSuitesMenu TestSuites { get; private set; } = null!;

    internal NutsMenu()
    {
        if (Symbols.TestingCmocka.Value)
        {
            TestingNuts = this.Config<Tristate>("TESTING_NUTS")
                .Prompt("NuttX Unit Test Selection (NUTS)")
                .Default(static () => false)
                .Help("Enable the NuttX unit test selection, based on the cmocka test framework.");
        }

        if (Symbols.TestingNuts.Raw)
        {
            this.Comment("Program options");

            TestingNutsProgname = this.Config<string>("TESTING_NUTS_PROGNAME")
                .Prompt("Program name")
                .Default("nuts")
                .Help("The name of the program.");

            TestingNutsStacksize = this.Config<int>("TESTING_NUTS_STACKSIZE")
                .Prompt("Stack size")
                .Default(1024)
                .Help("Size of the stack used to create the task.");

            TestSuites = this.Add(new NutsTestSuitesMenu());
        }
    }
}

internal sealed class NutsTestSuitesMenu : Menu
{
    public Config<bool> TestingNutsDstructs { get; private set; } = null!;
    public Config<bool> TestingNutsDstructsList { get; private set; } = null!;
    public Config<bool> TestingNutsDstructsCbuf { get; private set; } = null!;
    public Config<bool> TestingNutsDevices { get; private set; } = null!;
    public Config<bool> TestingNutsDevicesDevnull { get; private set; } = null!;
    public Config<bool> TestingNutsDevicesDevzero { get; private set; } = null!;
    public Config<bool> TestingNutsDevicesDevascii { get; private set; } = null!;
    public Config<bool> TestingNutsDevicesDevconsole { get; private set; } = null!;
    public Config<bool> TestingNutsDevicesDevurandom { get; private set; } = null!;

    internal NutsTestSuitesMenu() : base("Test suites")
    {
        this.Comment("Data structures");

        TestingNutsDstructs = this.Config<bool>("TESTING_NUTS_DSTRUCTS")
            .Prompt("Collections tests")
            .Default(false)
            .Help("Enable test suites for collections.");

        if (TestingNutsDstructs.Value)
        {
            TestingNutsDstructsList = this.Config<bool>("TESTING_NUTS_DSTRUCTS_LIST")
                .Prompt("List testing")
                .Default(true)
                .Help("Enable list test cases.");

            TestingNutsDstructsCbuf = this.Config<bool>("TESTING_NUTS_DSTRUCTS_CBUF")
                .Prompt("Circular buffer testing")
                .Default(true)
                .Help("Enable circular buffer test cases.");
        }

        this.Comment("Devices");

        TestingNutsDevices = this.Config<bool>("TESTING_NUTS_DEVICES")
            .Prompt("Device tests")
            .Default(false)
            .Help("Enable test suites for devices.");

        if (TestingNutsDevices.Value)
        {
            if (Symbols.DevNull.Value)
            {
                TestingNutsDevicesDevnull = this.Config<bool>("TESTING_NUTS_DEVICES_DEVNULL")
                    .Prompt("/dev/null test")
                    .Default(true)
                    .Help("Enable test cases for /dev/null device.");
            }

            if (Symbols.DevZero.Value)
            {
                TestingNutsDevicesDevzero = this.Config<bool>("TESTING_NUTS_DEVICES_DEVZERO")
                    .Prompt("/dev/zero test")
                    .Default(true)
                    .Help("Enable test cases for /dev/zero device.");
            }

            if (Symbols.DevAscii.Value)
            {
                TestingNutsDevicesDevascii = this.Config<bool>("TESTING_NUTS_DEVICES_DEVASCII")
                    .Prompt("/dev/ascii test")
                    .Default(true)
                    .Help("Enable test cases for /dev/ascii device.");
            }

            if (Symbols.DevConsole.Value)
            {
                TestingNutsDevicesDevconsole = this.Config<bool>("TESTING_NUTS_DEVICES_DEVCONSOLE")
                    .Prompt("/dev/console test")
                    .Default(true)
                    .Help("Enable test cases for /dev/console device.");
            }

            if (Symbols.DevUrandom.Value)
            {
                TestingNutsDevicesDevurandom = this.Config<bool>("TESTING_NUTS_DEVICES_DEVURANDOM")
                    .Prompt("/dev/urandom test")
                    .Default(true)
                    .Help("Enable test cases for /dev/urandom device.");
            }
        }
    }
}
