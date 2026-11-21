using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Cpuload;

internal sealed class CpuloadMenu : Menu
{
    public Config<Tristate> SystemCpuload { get; private set; } = null!;

    internal CpuloadMenu()
    {
        SystemCpuload = this.Config<Tristate>("SYSTEM_CPULOAD")
            .Prompt("cpuload test")
            .Default(static () => false);
    }
}
