using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Cromfs;

internal sealed class CromfsMenu : Menu
{
    public Config<bool> ExamplesCromfs { get; private set; } = null!;

    internal CromfsMenu()
    {
        if (Symbols.FsCromfs.Value && Symbols.BuildFlat.Value)
        {
            ExamplesCromfs = this.Config<bool>("EXAMPLES_CROMFS")
                .Prompt("CROMFS Example")
                .Default(false)
                .Help("Enable the CROMFS loader example\n\nNOTE:  This example simple creates a CROMFS image.  There is no\nprogram to be executed.  If properly constructed, it should provide\nthe in-memory, compressed file system image used by the CROMFS file\nsystem.\n\nFrom the NSH command line, this file system can be mounted like:\n\n  nsh> mount -t cromfs /mnt/cromfs\n\nNOTE:  Since this example does export symbols used with the OS, it\ncan only be used in the FLAT build mode.");
        }
    }
}
