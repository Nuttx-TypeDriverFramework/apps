using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Audioutils.Nxaudio;

internal sealed class NxaudioMenu : Menu
{
    public Config<bool> AudioutilsNxaudioLib { get; private set; } = null!;
    public Config<string> AudioutilsNxaudioDevpath { get; private set; } = null!;
    public Config<string> AudioutilsNxaudioMsgqname { get; private set; } = null!;

    internal NxaudioMenu()
    {
        AudioutilsNxaudioLib = this.Config<bool>("AUDIOUTILS_NXAUDIO_LIB")
            .Prompt("NX Audio Library")
            .Default(false)
            .Help("Enable support for the NX Audio library.");

        if (AudioutilsNxaudioLib.Value)
        {
            AudioutilsNxaudioDevpath = this.Config<string>("AUDIOUTILS_NXAUDIO_DEVPATH")
                .Prompt("Audio Device file path")
                .Default("/dev/audio/pcm1")
                .Help("Audio device file path of target audio device.");

            AudioutilsNxaudioMsgqname = this.Config<string>("AUDIOUTILS_NXAUDIO_MSGQNAME")
                .Prompt("Message queue name")
                .Default("/tmp/fmaudio_mq")
                .Help("Message queue name (file path) to communicate with audio message loop.");
        }
    }
}
