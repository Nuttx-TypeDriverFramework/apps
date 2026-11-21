using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.AudioRttl;

internal sealed class AudioRttlMenu : Menu
{
    public Config<bool> ExamplesAudioSound { get; private set; } = null!;
    public Config<string> ExamplesAudioSoundProgname { get; private set; } = null!;
    public Config<int> ExamplesAudioSoundPriority { get; private set; } = null!;
    public Config<int> ExamplesAudioSoundStacksize { get; private set; } = null!;

    internal AudioRttlMenu()
    {
        ExamplesAudioSound = this.Config<bool>("EXAMPLES_AUDIO_SOUND")
            .Prompt("Audio tone generator example (RTTL player)")
            .Default(false)
            .Help("Enable the audio RTTL player example");

        if (ExamplesAudioSound.Value)
        {
            ExamplesAudioSoundProgname = this.Config<string>("EXAMPLES_AUDIO_SOUND_PROGNAME")
                .Prompt("Program name")
                .Default("audio_rttl");

            ExamplesAudioSoundPriority = this.Config<int>("EXAMPLES_AUDIO_SOUND_PRIORITY")
                .Prompt("Audio sound task priority")
                .Default(150);

            ExamplesAudioSoundStacksize = this.Config<int>("EXAMPLES_AUDIO_SOUND_STACKSIZE")
                .Prompt("Audio sound stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
