using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Uniqueid;

internal sealed class UniqueidMenu : Menu
{
    public Config<Tristate> SystemUniqueid { get; private set; } = null!;

    internal UniqueidMenu()
    {
        if (Symbols.BoardctlUniqueid.Value)
        {
            SystemUniqueid = this.Config<Tristate>("SYSTEM_UNIQUEID")
                .Prompt("'uniqueid' command")
                .Default(static () => false)
                .Help("Enable the uniqueid tool");
        }

        if (Symbols.SystemUniqueid.Raw)
        {
        }
    }
}
