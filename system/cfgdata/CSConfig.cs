using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Cfgdata;

internal sealed class CfgdataMenu : Menu
{
    public Config<Tristate> SystemCfgdata { get; private set; } = null!;
    public Config<int> SystemCfgdataStacksize { get; private set; } = null!;
    public Config<int> SystemCfgdataPriority { get; private set; } = null!;

    internal CfgdataMenu()
    {
        if (!Symbols.MtdConfigNone.Value)
        {
            SystemCfgdata = this.Config<Tristate>("SYSTEM_CFGDATA")
                .Prompt("Cfgdata Command")
                .Default(static () => false)
                .Help("Enable support for the CFGDATA tool.");
        }

        if (Symbols.SystemCfgdata.Raw)
        {
            SystemCfgdataStacksize = this.Config<int>("SYSTEM_CFGDATA_STACKSIZE")
                .Prompt("Builtin task stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("Size of the task to configure when started cfgdata from NSH");

            SystemCfgdataPriority = this.Config<int>("SYSTEM_CFGDATA_PRIORITY")
                .Prompt("Builtin task priority")
                .Default(100)
                .Help("Priority of the task to configure when started cfgdata from NSH");
        }
    }
}
