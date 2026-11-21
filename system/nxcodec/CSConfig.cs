using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Nxcodec;

internal sealed class NxcodecMenu : Menu
{
    public Config<bool> SystemNxcodec { get; private set; } = null!;
    public Config<string> SystemNxcodecProgname { get; private set; } = null!;
    public Config<int> SystemNxcodecPriority { get; private set; } = null!;
    public Config<int> SystemNxcodecStacksize { get; private set; } = null!;

    internal NxcodecMenu()
    {
        SystemNxcodec = this.Config<bool>("SYSTEM_NXCODEC")
            .Prompt("NxCodec test application")
            .Default(false)
            .Help("This application is a command-line tool that verifies the functionality\nof NuttX codecs. Specifically, it serves as a verification tool for v4l2m2m.\n\nBy default, it is the decodeing mode, with a default parameter size of\n640x480, input format of H264, and output format of YUV420. The `-i`\nparameter corresponds to the input parameter before it, and the `-i`\nparameter corresponds to the output parameter after it.");

        if (SystemNxcodec.Value)
        {
            SystemNxcodecProgname = this.Config<string>("SYSTEM_NXCODEC_PROGNAME")
                .Prompt("Program name")
                .Default("nxcodec")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemNxcodecPriority = this.Config<int>("SYSTEM_NXCODEC_PRIORITY")
                .Prompt("nxcodec task priority")
                .Default(100);

            SystemNxcodecStacksize = this.Config<int>("SYSTEM_NXCODEC_STACKSIZE")
                .Prompt("nxcodec stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
