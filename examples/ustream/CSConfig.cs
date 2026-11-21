using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Ustream;

internal sealed class UstreamMenu : Menu
{
    public Config<Tristate> ExamplesUstream { get; private set; } = null!;
    public Config<string> ExamplesUstreamAddr { get; private set; } = null!;
    public Config<bool> ExamplesUstreamUsePoll { get; private set; } = null!;

    internal UstreamMenu()
    {
        if (Symbols.NetLocal.Value)
        {
            ExamplesUstream = this.Config<Tristate>("EXAMPLES_USTREAM")
                .Prompt("Unix domain stream example")
                .Default(static () => false)
                .Help("Enable the Unix domain SOCK_STREAM test example");
        }

        if (Symbols.ExamplesUstream.Raw)
        {
            ExamplesUstreamAddr = this.Config<string>("EXAMPLES_USTREAM_ADDR")
                .Prompt("Unix domain address")
                .Default("/dev/fifo");

            ExamplesUstreamUsePoll = this.Config<bool>("EXAMPLES_USTREAM_USE_POLL")
                .Prompt("Use poll for checking socket readiness")
                .Default(false);
        }
    }
}
