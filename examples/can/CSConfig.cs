using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Can;

internal sealed class CanMenu : Menu
{
    public enum ReadOnlyWriteOnlyOrReadWrite { Read, Write, Readwrite }
    public Config<Tristate> ExamplesCan { get; private set; } = null!;
    public Config<string> ExamplesCanDevpath { get; private set; } = null!;
    public Config<int> ExamplesCanNmsgs { get; private set; } = null!;
    public Choice<ReadOnlyWriteOnlyOrReadWrite> SelectedReadOnlyWriteOnlyOrReadWrite { get; private set; } = null!;

    internal CanMenu()
    {
        if (Symbols.Can.Value)
        {
            ExamplesCan = this.Config<Tristate>("EXAMPLES_CAN")
                .Prompt("CAN example")
                .Default(static () => false)
                .Help("Enable the CAN example");
        }

        if (Symbols.ExamplesCan.Raw)
        {
            ExamplesCanDevpath = this.Config<string>("EXAMPLES_CAN_DEVPATH")
                .Prompt("Device Path")
                .Default("/dev/can0")
                .Help("The device path");

            ExamplesCanNmsgs = this.Config<int>("EXAMPLES_CAN_NMSGS")
                .Prompt("Number of Messages")
                .Default(0)
                .Help("The number of CAN messages to send before returning");

            SelectedReadOnlyWriteOnlyOrReadWrite = this.Choice<ReadOnlyWriteOnlyOrReadWrite>(choice =>
            {
                choice.Prompt("Read-only, write-only or read-write");
                choice.Default(ReadOnlyWriteOnlyOrReadWrite.Readwrite);
                choice.Help("Choose to only read, only write, or read and write CAN messages");

                choice.Option(ReadOnlyWriteOnlyOrReadWrite.Read, "EXAMPLES_CAN_READ", "Read-only")
                    .Help("Only read CAN messages");

                choice.Option(ReadOnlyWriteOnlyOrReadWrite.Write, "EXAMPLES_CAN_WRITE", "Write-only")
                    .Help("Only write CAN messages");

                choice.Option(ReadOnlyWriteOnlyOrReadWrite.Readwrite, "EXAMPLES_CAN_READWRITE", "Read-write")
                    .Help("Read and write CAN messages");
            });
        }
    }
}
