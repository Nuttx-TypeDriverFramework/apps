using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Tee;

internal sealed class TeeMenu : Menu
{
    public Config<Tristate> SystemTee { get; private set; } = null!;
    public Config<int> SystemTeeStacksize { get; private set; } = null!;
    public Config<int> SystemTeePriority { get; private set; } = null!;

    internal TeeMenu()
    {
        SystemTee = this.Config<Tristate>("SYSTEM_TEE")
            .Prompt("Tee Command")
            .Default(static () => false)
            .Help("Enable support for the tee command.");

        if (Symbols.SystemTee.Raw)
        {
            SystemTeeStacksize = this.Config<int>("SYSTEM_TEE_STACKSIZE")
                .Prompt("tee stack size")
                .Default(1536)
                .Help("The size of stack allocated for the tee task.");

            SystemTeePriority = this.Config<int>("SYSTEM_TEE_PRIORITY")
                .Prompt("tee priority")
                .Default(100)
                .Help("The priority of the tee task.");
        }
    }
}
