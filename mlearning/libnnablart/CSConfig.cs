using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Mlearning.Libnnablart;

internal sealed class LibnnablartMenu : Menu
{
    public Config<bool> NnablaRt { get; private set; } = null!;
    public Config<string> NnablaRtVer { get; private set; } = null!;

    internal LibnnablartMenu()
    {
        NnablaRt = this.Config<bool>("NNABLA_RT")
            .Prompt("NNABLA Runtime Libraries")
            .Default(false)
            .Help("This is a runtime library for inference Neural Networks\ncreated by Neural Network Libraries.\nhttps://github.com/sony/nnabla-c-runtime");

        if (NnablaRt.Value)
        {
            NnablaRtVer = this.Config<string>("NNABLA_RT_VER")
                .Prompt("Default NNABLA Runtime version")
                .Default("1.24.0");
        }
    }
}
