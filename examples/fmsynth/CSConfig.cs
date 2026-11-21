using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Fmsynth;

internal sealed class FmsynthMenu : Menu
{
    public Config<Tristate> ExamplesFmsynth { get; private set; } = null!;
    public Config<string> ExamplesFmsynthKeyboardProgname { get; private set; } = null!;
    public Config<int> ExamplesFmsynthKeyboardPriority { get; private set; } = null!;
    public Config<int> ExamplesFmsynthKeyboardStacksize { get; private set; } = null!;
    public Config<string> ExamplesFmsynthMmlplayerProgname { get; private set; } = null!;
    public Config<int> ExamplesFmsynthMmlplayerPriority { get; private set; } = null!;
    public Config<int> ExamplesFmsynthMmlplayerStacksize { get; private set; } = null!;

    internal FmsynthMenu()
    {
        ExamplesFmsynth = this.Config<Tristate>("EXAMPLES_FMSYNTH")
            .Prompt("FM Synthesizer examples")
            .Default(static () => false)
            .Help("Examples for fmsynth library.");

        if (Symbols.ExamplesFmsynth.Raw)
        {
            ExamplesFmsynthKeyboardProgname = this.Config<string>("EXAMPLES_FMSYNTH_KEYBOARD_PROGNAME")
                .Prompt("Simple music keyboard Program name")
                .Default("keyboard")
                .Help("Command name of this \"Simple music keyboard\".");

            ExamplesFmsynthKeyboardPriority = this.Config<int>("EXAMPLES_FMSYNTH_KEYBOARD_PRIORITY")
                .Prompt("Simple music keyboard task priority")
                .Default(100);

            ExamplesFmsynthKeyboardStacksize = this.Config<int>("EXAMPLES_FMSYNTH_KEYBOARD_STACKSIZE")
                .Prompt("Simple music keyboard stack size")
                .Default(2048);

            ExamplesFmsynthMmlplayerProgname = this.Config<string>("EXAMPLES_FMSYNTH_MMLPLAYER_PROGNAME")
                .Prompt("MML Player Program name")
                .Default("mmlplayer")
                .Help("Command name of this \"MML Player\".");

            ExamplesFmsynthMmlplayerPriority = this.Config<int>("EXAMPLES_FMSYNTH_MMLPLAYER_PRIORITY")
                .Prompt("MML Player task priority")
                .Default(100);

            ExamplesFmsynthMmlplayerStacksize = this.Config<int>("EXAMPLES_FMSYNTH_MMLPLAYER_STACKSIZE")
                .Prompt("MML Player stack size")
                .Default(2048);
        }
    }
}
