using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Plcatool;

internal sealed class PlcatoolMenu : Menu
{
    public Config<bool> NetutilsPlcatool { get; private set; } = null!;

    internal PlcatoolMenu()
    {
        NetutilsPlcatool = this.Config<bool>("NETUTILS_PLCATOOL")
            .Prompt("plcatool support")
            .Default(false)
            .Help("Build in support for the plcatool command. This command allows configuring\nthe PLCA access method in 10BASE-T1S network adapters supporting PLCA.\nSyntax of the plcatool is inspired by the corresponding syntax used by the ethtool.");
    }
}
