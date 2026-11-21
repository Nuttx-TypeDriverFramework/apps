using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Math.Libtommath;

internal sealed class LibtommathMenu : Menu
{
    public Config<bool> MathLibtommath { get; private set; } = null!;
    public Config<string> LibtommathVersion { get; private set; } = null!;
    public Config<bool> LibtommathDemos { get; private set; } = null!;
    public Config<Tristate> LibtommathTest { get; private set; } = null!;
    public Config<string> LibtommathTestProgname { get; private set; } = null!;
    public Config<int> LibtommathTestPriority { get; private set; } = null!;
    public Config<int> LibtommathTestStacksize { get; private set; } = null!;
    public Config<Tristate> LibtommathMtestOpponent { get; private set; } = null!;
    public Config<string> LibtommathMtestOpponentProgname { get; private set; } = null!;
    public Config<int> LibtommathMtestOpponentPriority { get; private set; } = null!;
    public Config<int> LibtommathMtestOpponentStacksize { get; private set; } = null!;
    public Config<Tristate> LibtommathTiming { get; private set; } = null!;
    public Config<string> LibtommathTimingProgname { get; private set; } = null!;
    public Config<int> LibtommathTimingPriority { get; private set; } = null!;
    public Config<int> LibtommathTimingStacksize { get; private set; } = null!;
    public Config<Tristate> LibtommathMtest { get; private set; } = null!;
    public Config<string> LibtommathMtestProgname { get; private set; } = null!;
    public Config<int> LibtommathMtestPriority { get; private set; } = null!;
    public Config<int> LibtommathMtestStacksize { get; private set; } = null!;

    internal LibtommathMenu()
    {
        MathLibtommath = this.Config<bool>("MATH_LIBTOMMATH", isMenu: true)
            .Prompt("LibTomMath MPI Math Library")
            .Default(false)
            .Help("LibTomMath, a free open source portable number theoretic\nmultiple-precision integer (MPI) library written entirely in C");

        if (MathLibtommath.Value)
        {
            LibtommathVersion = this.Config<string>("LIBTOMMATH_VERSION")
                .Prompt("LibTomMath Version")
                .Default("1.2.0");

            LibtommathDemos = this.Config<bool>("LIBTOMMATH_DEMOS", isMenu: true)
                .Prompt("LibTomMath MPI Math Library Demos")
                .Default(false)
                .Help("LibTomMath demo and test applications.");

            if (LibtommathDemos.Value)
            {
                LibtommathTest = this.Config<Tristate>("LIBTOMMATH_TEST")
                    .Prompt("LibTomMath Test")
                    .Default(static () => false)
                    .Help("Demo test application for LibTomMath");

                if (Symbols.LibtommathTest.Raw)
                {
                    LibtommathTestProgname = this.Config<string>("LIBTOMMATH_TEST_PROGNAME")
                        .Prompt("Test program name")
                        .Default("tommath_test")
                        .Help("LibTomMath test application name");

                    LibtommathTestPriority = this.Config<int>("LIBTOMMATH_TEST_PRIORITY")
                        .Prompt("Test application priority")
                        .Default(100);

                    LibtommathTestStacksize = this.Config<int>("LIBTOMMATH_TEST_STACKSIZE")
                        .Prompt("Test application stack size")
                        .Default(static () => Symbols.DefaultTaskStacksize.Raw);
                }

                LibtommathMtestOpponent = this.Config<Tristate>("LIBTOMMATH_MTEST_OPPONENT")
                    .Prompt("LibTomMath MTest opponent")
                    .Default(static () => false)
                    .Help("Demo mtest opponent application for LibTomMath");

                if (Symbols.LibtommathMtestOpponent.Raw)
                {
                    LibtommathMtestOpponentProgname = this.Config<string>("LIBTOMMATH_MTEST_OPPONENT_PROGNAME")
                        .Prompt("MTest opponent program name")
                        .Default("tommath_mtest_opponent")
                        .Help("LibTomMath mtest opponent application name");

                    LibtommathMtestOpponentPriority = this.Config<int>("LIBTOMMATH_MTEST_OPPONENT_PRIORITY")
                        .Prompt("MTest opponent application priority")
                        .Default(100);

                    LibtommathMtestOpponentStacksize = this.Config<int>("LIBTOMMATH_MTEST_OPPONENT_STACKSIZE")
                        .Prompt("MTest opponent application stack size")
                        .Default(static () => Symbols.DefaultTaskStacksize.Raw);
                }

                LibtommathTiming = this.Config<Tristate>("LIBTOMMATH_TIMING")
                    .Prompt("LibTomMath Timing")
                    .Default(static () => false)
                    .Help("Demo timing test application for LibTomMath");

                if (Symbols.LibtommathTiming.Raw)
                {
                    LibtommathTimingProgname = this.Config<string>("LIBTOMMATH_TIMING_PROGNAME")
                        .Prompt("Timing program name")
                        .Default("tommath_timing")
                        .Help("LibTomMath test application name");

                    LibtommathTimingPriority = this.Config<int>("LIBTOMMATH_TIMING_PRIORITY")
                        .Prompt("Timing application priority")
                        .Default(100);

                    LibtommathTimingStacksize = this.Config<int>("LIBTOMMATH_TIMING_STACKSIZE")
                        .Prompt("Timing application stack size")
                        .Default(static () => Symbols.DefaultTaskStacksize.Raw);
                }
            }

            LibtommathMtest = this.Config<Tristate>("LIBTOMMATH_MTEST")
                .Prompt("LibTomMath MPI Math Library Mtest")
                .Default(static () => false)
                .Help("LibTomMath mtest applications for LibTomMath");

            if (Symbols.LibtommathMtest.Raw)
            {
                LibtommathMtestProgname = this.Config<string>("LIBTOMMATH_MTEST_PROGNAME")
                    .Prompt("Mtest program name")
                    .Default("tommath_mtest")
                    .Help("LibTomMath test application name");

                LibtommathMtestPriority = this.Config<int>("LIBTOMMATH_MTEST_PRIORITY")
                    .Prompt("Mtest application priority")
                    .Default(100);

                LibtommathMtestStacksize = this.Config<int>("LIBTOMMATH_MTEST_STACKSIZE")
                    .Prompt("Mtest application stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }
        }
    }
}
