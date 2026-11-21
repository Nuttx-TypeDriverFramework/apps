using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Mcuboot.UpdateAgentLocal;

internal sealed class UpdateAgentLocalMenu : Menu
{
    public Config<Tristate> ExamplesMcubootLocalAgent { get; private set; } = null!;
    public Config<string> ExamplesMcubootLocalAgentProgname { get; private set; } = null!;
    public Config<int> ExamplesMcubootLocalAgentPriority { get; private set; } = null!;
    public Config<int> ExamplesMcubootLocalAgentStacksize { get; private set; } = null!;
    public Config<string> ExamplesMcubootLocalAgentDefaultPath { get; private set; } = null!;

    internal UpdateAgentLocalMenu()
    {
        if (Symbols.BootMcuboot.Value)
        {
            ExamplesMcubootLocalAgent = this.Config<Tristate>("EXAMPLES_MCUBOOT_LOCAL_AGENT")
                .Prompt("MCUBoot Local Update Agent")
                .Default(static () => false)
                .Help("Enable the MCUBoot Local Update Agent example.\nThis application reads a firmware binary from local storage\nand copies it to the MCUBoot secondary flash slot for update.");
            if (Symbols.ExamplesMcubootLocalAgent.Raw)
            {
                Symbols.Boardctl.Value = true;
                Symbols.BoardctlReset.Value = true;
            }
        }

        if (Symbols.ExamplesMcubootLocalAgent.Raw)
        {
            ExamplesMcubootLocalAgentProgname = this.Config<string>("EXAMPLES_MCUBOOT_LOCAL_AGENT_PROGNAME")
                .Prompt("Program name")
                .Default("mcuboot_local_agent")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesMcubootLocalAgentPriority = this.Config<int>("EXAMPLES_MCUBOOT_LOCAL_AGENT_PRIORITY")
                .Prompt("MCUBoot Local Agent task priority")
                .Default(100);

            ExamplesMcubootLocalAgentStacksize = this.Config<int>("EXAMPLES_MCUBOOT_LOCAL_AGENT_STACKSIZE")
                .Prompt("MCUBoot Local Agent stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesMcubootLocalAgentDefaultPath = this.Config<string>("EXAMPLES_MCUBOOT_LOCAL_AGENT_DEFAULT_PATH")
                .Prompt("Default firmware file path")
                .Default("/mnt/sdcard/firmware.bin")
                .Help("Default path to the firmware binary file on local storage.\nThis can be overridden by passing a path as a command line argument.");
        }
    }
}
