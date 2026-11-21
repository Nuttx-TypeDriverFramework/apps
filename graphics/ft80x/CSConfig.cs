using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Ft80x;

internal sealed class Ft80xMenu : Menu
{
    public Config<bool> GraphicsFt80x { get; private set; } = null!;
    public Config<int> GraphicsFt80xBufsize { get; private set; } = null!;
    public Config<int> GraphicsFt80xCmdemptySignal { get; private set; } = null!;
    public Config<int> GraphicsFt80xTagSignal { get; private set; } = null!;
    public Config<Hex> GraphicsFt80xAudioBufoffset { get; private set; } = null!;
    public Config<Hex> GraphicsFt80xAudioBufsize { get; private set; } = null!;
    public Config<bool> GraphicsFt80xDebugError { get; private set; } = null!;
    public Config<bool> GraphicsFt80xDebugWarn { get; private set; } = null!;
    public Config<bool> GraphicsFt80xDebugInfo { get; private set; } = null!;

    internal Ft80xMenu()
    {
        GraphicsFt80x = this.Config<bool>("GRAPHICS_FT80X")
            .Prompt("FTDI/BridgeTek FT80x library")
            .Default(false)
            .Help("Enable support for the FTDI/BridgeTek FT80x library.");

        if (GraphicsFt80x.Value)
        {
            GraphicsFt80xBufsize = this.Config<int>("GRAPHICS_FT80X_BUFSIZE")
                .Prompt("I/O buffer size")
                .Default(512)
                .Range(static () => RuleValue.From("32"), static () => RuleValue.From("8192"))
                .Help("The size of the local display list I/O buffer.  Bigger is better!\nThis size should be an even multiple of 4 bytes (otherwise, the size\nwill be truncated to the next lower, aligned size).");

            GraphicsFt80xCmdemptySignal = this.Config<int>("GRAPHICS_FT80X_CMDEMPTY_SIGNAL")
                .Prompt("CMDEMPTY event signal")
                .Default(18)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("31"))
                .Help("This is the signal that will be received when the co-processor CMD\nFIFO becomes empty.");

            GraphicsFt80xTagSignal = this.Config<int>("GRAPHICS_FT80X_TAG_SIGNAL")
                .Prompt("TAG event signal")
                .Default(19)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("31"))
                .Help("This is the signal that will be received when the co-processor the\ndetected touch tag changes.");

            GraphicsFt80xAudioBufoffset = this.Config<Hex>("GRAPHICS_FT80X_AUDIO_BUFOFFSET")
                .Prompt("RAM G audio buffer start offset")
                .Default(static () => RuleValue.From("0x00000"))
                .Range(static () => RuleValue.From("0x00000"), static () => RuleValue.From("0x3f800"))
                .Help("When playing an audio file, chunks of the audio file will be stored\nin a circular buffer in graphics RAM (RAMG G, 256Kb).\n\nCONFIG_GRAPHICS_FT80X_AUDIO_BUFOFFSET is the starting offset in RAM G\nfor that buffer and CONFIG_FT80x_AUDIO_BUFSIZE is the size of the\nbuffer.\n\nThe buffer may, of course, be used for other purposes when not\nplaying an audio file.");

            GraphicsFt80xAudioBufsize = this.Config<Hex>("GRAPHICS_FT80X_AUDIO_BUFSIZE")
                .Prompt("RAM G audio buffer size")
                .Default(static () => RuleValue.From("0x10000"))
                .Range(static () => RuleValue.From("0x00800"), static () => RuleValue.From("0x38000"))
                .Help("When playing an audio file, chunks of the audio file will be stored\nin a circular buffer in graphics RAM (RAMG G, 256Kb).\n\nCONFIG_GRAPHICS_FT80X_AUDIO_BUFOFFSET is the starting offset in RAM G\nfor that buffer and CONFIG_FT80x_AUDIO_BUFSIZE is the size of the\nbuffer.\n\nThe buffer may, of course, be used for other purposes when not\nplaying an audio file.");

            GraphicsFt80xDebugError = this.Config<bool>("GRAPHICS_FT80X_DEBUG_ERROR")
                .Prompt("Enable error output")
                .Default(true);

            if (GraphicsFt80xDebugError.Value)
            {
                GraphicsFt80xDebugWarn = this.Config<bool>("GRAPHICS_FT80X_DEBUG_WARN")
                    .Prompt("Enable warning output")
                    .Default(false);
            }

            if (GraphicsFt80xDebugWarn.Value)
            {
                GraphicsFt80xDebugInfo = this.Config<bool>("GRAPHICS_FT80X_DEBUG_INFO")
                    .Prompt("Enable informational output")
                    .Default(false);
            }
        }
    }
}
