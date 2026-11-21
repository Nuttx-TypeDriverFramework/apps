using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Smf;

internal sealed class SmfMenu : Menu
{
    public Config<bool> SystemSmf { get; private set; } = null!;
    public Config<bool> SystemSmfAncestorSupport { get; private set; } = null!;
    public Config<bool> SystemSmfInitialTransition { get; private set; } = null!;

    internal SmfMenu()
    {
        SystemSmf = this.Config<bool>("SYSTEM_SMF")
            .Prompt("(SMF) support")
            .Default(false)
            .Help("Enables the State Machine Framework (SMF) for implementing state machines");

        if (SystemSmf.Value)
        {
            SystemSmfAncestorSupport = this.Config<bool>("SYSTEM_SMF_ANCESTOR_SUPPORT")
                .Prompt("Enable ancestor/parent state support")
                .Default(false)
                .Help("Enables support for parent/ancestor relationships between SMF states.\nRequired for hierarchical state machines.");

            if (SystemSmfAncestorSupport.Value)
            {
                SystemSmfInitialTransition = this.Config<bool>("SYSTEM_SMF_INITIAL_TRANSITION")
                    .Prompt("Enable initial transition support")
                    .Default(false)
                    .Help("Enables support for initial transitions in hierarchical states.\nDepends on ancestor/parent state support.");
            }
        }
    }
}
