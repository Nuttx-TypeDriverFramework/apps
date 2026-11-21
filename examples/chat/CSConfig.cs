using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Chat;

internal sealed class ChatMenu : Menu
{
    public Config<Tristate> ExamplesChat { get; private set; } = null!;
    public Config<string> ExamplesChatTtyDevnode { get; private set; } = null!;
    public Config<int> ExamplesChatTimeoutSeconds { get; private set; } = null!;
    public Config<int> ExamplesChatSize { get; private set; } = null!;
    public Config<string> ExamplesChatPreset0 { get; private set; } = null!;
    public Config<string> ExamplesChatPreset1 { get; private set; } = null!;
    public Config<string> ExamplesChatPreset2 { get; private set; } = null!;
    public Config<string> ExamplesChatPreset3 { get; private set; } = null!;

    internal ChatMenu()
    {
        ExamplesChat = this.Config<Tristate>("EXAMPLES_CHAT", isMenu: true)
            .Prompt("AT modem chat utility")
            .Default(static () => false)
            .Help("Enable the AT chat utility.");
        if (Symbols.ExamplesChat.Raw)
        {
            Symbols.NetutilsChat.Value = true;
        }

        if (Symbols.ExamplesChat.Raw)
        {
            ExamplesChatTtyDevnode = this.Config<string>("EXAMPLES_CHAT_TTY_DEVNODE")
                .Prompt("default modem chat TTY device node")
                .Default("/dev/ttyS1")
                .Help("TTY device node used by modem chat.");

            ExamplesChatTimeoutSeconds = this.Config<int>("EXAMPLES_CHAT_TIMEOUT_SECONDS")
                .Prompt("default modem timeout (sec)")
                .Default(20)
                .Help("The default timeout in seconds for the expected string to be\nreceived.");

            ExamplesChatSize = this.Config<int>("EXAMPLES_CHAT_SIZE")
                .Prompt("maximum chat script file size")
                .Default(1024)
                .Help("Maximum size of a chat script file, in bytes. Used for run-time\nbuffer allocation when reading from file.");

            ExamplesChatPreset0 = this.Config<string>("EXAMPLES_CHAT_PRESET0")
                .Prompt("preset script 0")
                .Default("")
                .Help("Preset chat script number 0.");

            ExamplesChatPreset1 = this.Config<string>("EXAMPLES_CHAT_PRESET1")
                .Prompt("preset script 1")
                .Default("")
                .Help("Preset chat script number 1.");

            ExamplesChatPreset2 = this.Config<string>("EXAMPLES_CHAT_PRESET2")
                .Prompt("preset script 2")
                .Default("")
                .Help("Preset chat script number 2.");

            ExamplesChatPreset3 = this.Config<string>("EXAMPLES_CHAT_PRESET3")
                .Prompt("preset script 3")
                .Default("")
                .Help("Preset chat script number 3.");
        }
    }
}
