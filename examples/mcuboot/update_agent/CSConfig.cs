using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Mcuboot.UpdateAgent;

internal sealed class UpdateAgentMenu : Menu
{
    public Config<bool> ExamplesMcubootUpdateAgent { get; private set; } = null!;
    public Config<string> ExamplesMcubootUpdateAgentUpdateUrl { get; private set; } = null!;
    public Config<int> ExamplesMcubootUpdateAgentDlBufferSize { get; private set; } = null!;
    public Config<bool> ExamplesMcubootUpdateAgentDlVerifyMd5 { get; private set; } = null!;
    public Config<string> ExamplesMcubootUpdateAgentDlMd5Hash { get; private set; } = null!;

    internal UpdateAgentMenu()
    {
        if (Symbols.NetTcp.Value)
        {
            ExamplesMcubootUpdateAgent = this.Config<bool>("EXAMPLES_MCUBOOT_UPDATE_AGENT")
                .Prompt("MCUboot update agent example")
                .Default(false)
                .Help("Example application that implements an update agent that downloads\nan application firmware image from a given URL and saves it to the\nsecondary slot as a pending update.");
            if (Symbols.ExamplesMcubootUpdateAgent.Value)
            {
                Symbols.BootMcuboot.Value = true;
            }
        }

        if (ExamplesMcubootUpdateAgent.Value)
        {
            ExamplesMcubootUpdateAgentUpdateUrl = this.Config<string>("EXAMPLES_MCUBOOT_UPDATE_AGENT_UPDATE_URL")
                .Prompt("URL for update image")
                .Default("");

            ExamplesMcubootUpdateAgentDlBufferSize = this.Config<int>("EXAMPLES_MCUBOOT_UPDATE_AGENT_DL_BUFFER_SIZE")
                .Prompt("Download buffer size in bytes")
                .Default(512);

            if (Symbols.CodecsHashMd5.Value)
            {
                ExamplesMcubootUpdateAgentDlVerifyMd5 = this.Config<bool>("EXAMPLES_MCUBOOT_UPDATE_AGENT_DL_VERIFY_MD5")
                    .Prompt("Calculate MD5 of update image")
                    .Default(false);
            }

            if (ExamplesMcubootUpdateAgentDlVerifyMd5.Value)
            {
                ExamplesMcubootUpdateAgentDlMd5Hash = this.Config<string>("EXAMPLES_MCUBOOT_UPDATE_AGENT_DL_MD5_HASH")
                    .Prompt("Expected MD5 sum of update image")
                    .Default("");
            }
        }
    }
}
