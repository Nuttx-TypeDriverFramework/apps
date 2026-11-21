using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Drivers.Rng.NistSts;

internal sealed class NistStsMenu : Menu
{
    public Config<Tristate> TestingNistSts { get; private set; } = null!;
    public Config<string> TestingNistStsProgname { get; private set; } = null!;
    public Config<int> TestingNistStsPriority { get; private set; } = null!;
    public Config<int> TestingNistStsStacksize { get; private set; } = null!;
    public Config<string> TestingNistStsVersion { get; private set; } = null!;

    internal NistStsMenu()
    {
        TestingNistSts = this.Config<Tristate>("TESTING_NIST_STS")
            .Prompt("NIST Statistical Test Suite")
            .Default(static () => false)
            .Help("https://csrc.nist.gov/projects/random-bit-generation/documentation-and-software");

        if (Symbols.TestingNistSts.Raw)
        {
            TestingNistStsProgname = this.Config<string>("TESTING_NIST_STS_PROGNAME")
                .Prompt("Program name")
                .Default("nist_sts");

            TestingNistStsPriority = this.Config<int>("TESTING_NIST_STS_PRIORITY")
                .Prompt("nist_sts task priority")
                .Default(100);

            TestingNistStsStacksize = this.Config<int>("TESTING_NIST_STS_STACKSIZE")
                .Prompt("nist_sts stack size")
                .Default(8192);

            TestingNistStsVersion = this.Config<string>("TESTING_NIST_STS_VERSION")
                .Prompt("nist_sts version")
                .Default("2_1_2");
        }
    }
}
