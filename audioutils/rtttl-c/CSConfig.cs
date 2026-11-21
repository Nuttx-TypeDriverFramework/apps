using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Audioutils.RtttlC;

internal sealed class RtttlCMenu : Menu
{
    public Config<bool> AudioutilsRtttlC { get; private set; } = null!;

    internal RtttlCMenu()
    {
        AudioutilsRtttlC = this.Config<bool>("AUDIOUTILS_RTTTL_C")
            .Prompt("RTTTL parsing library")
            .Default(false)
            .Help("Simple library for parsing Ring Tone Text Transfer Language (RTTTL)\n\nDefine how to make a sound:\n\n        void\n        play_tone(struct rtttl_tone tone)\n        {\n                /* TODO: Make a sound with\n                 *      tone.frequency_100hz\n                 *      tone.period_us\n                 *      tone.duration_us\n                 */\n        }\n\nand then play RTTTL string:\n\n        rtttl_play(\"...\", play_tone);");
    }
}
