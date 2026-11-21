using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Fs.Memfd;

internal sealed class MemfdMenu : Menu
{
    public Config<bool> TestingMemfd { get; private set; } = null!;

    internal MemfdMenu()
    {
        if (!Symbols.LibcMemfdError.Value && Symbols.MmKasan.Value)
        {
            TestingMemfd = this.Config<bool>("TESTING_MEMFD")
                .Prompt("Testing the stability of memfd")
                .Default(false)
                .Help("Enable to test the stability of memfd");
        }
    }
}
