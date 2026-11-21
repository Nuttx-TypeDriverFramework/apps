using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Games.Cgol;

internal sealed class CgolMenu : Menu
{
    public Config<bool> GamesCgol { get; private set; } = null!;
    public Config<string> GamesCgolProgname { get; private set; } = null!;
    public Config<int> GamesCgolPriority { get; private set; } = null!;
    public Config<int> GamesCgolStacksize { get; private set; } = null!;
    public Config<string> GamesCgolFbdev { get; private set; } = null!;
    public Config<bool> GamesCgolDblbuf { get; private set; } = null!;
    public Config<int> GamesCgolMapwidth { get; private set; } = null!;
    public Config<int> GamesCgolMapheight { get; private set; } = null!;
    public Config<int> GamesCgolFramedelay { get; private set; } = null!;
    public Config<int> GamesCgolDensity { get; private set; } = null!;

    internal CgolMenu()
    {
        if (Symbols.VideoFb.Value)
        {
            GamesCgol = this.Config<bool>("GAMES_CGOL")
                .Prompt("Conway's Game of Life")
                .Default(false)
                .Help("Enable Conway's Game of Life.");
        }

        if (GamesCgol.Value)
        {
            GamesCgolProgname = this.Config<string>("GAMES_CGOL_PROGNAME")
                .Prompt("Program name")
                .Default("cgol")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            GamesCgolPriority = this.Config<int>("GAMES_CGOL_PRIORITY")
                .Prompt("CGOL task priority")
                .Default(100);

            GamesCgolStacksize = this.Config<int>("GAMES_CGOL_STACKSIZE")
                .Prompt("CGOL stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            GamesCgolFbdev = this.Config<string>("GAMES_CGOL_FBDEV")
                .Prompt("CGOL frame buffer device path")
                .Default("/dev/fb0")
                .Help("The frame buffer device path that will be used by default for rendering.\nDevice path can still be selected from first command line argument.");

            GamesCgolDblbuf = this.Config<bool>("GAMES_CGOL_DBLBUF")
                .Prompt("CGOL double buffered")
                .Default(false)
                .Help("If enabled, CGOL will allocate enough RAM for a 'second frame buffer'.\nRendering will be done to this buffer and copied to the real frame\nbuffer once complete. This is necessary for some devices, but requires\na lot more memory.");

            GamesCgolMapwidth = this.Config<int>("GAMES_CGOL_MAPWIDTH")
                .Prompt("Map width")
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("500000"))
                .Default(256)
                .Help("This is the width of the game map. It must be greater than or equal to\nthe width of the frame buffer. It must also be a multiple of the target\ndevice's `sizeof(unsigned int) * 8`.");

            GamesCgolMapheight = this.Config<int>("GAMES_CGOL_MAPHEIGHT")
                .Prompt("Map height")
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("500000"))
                .Default(256)
                .Help("This is the height of the game map. It must be greater than or equal to\nthe height of the frame buffer.");

            GamesCgolFramedelay = this.Config<int>("GAMES_CGOL_FRAMEDELAY")
                .Prompt("Microseconds between frames")
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("10000000"))
                .Default(0)
                .Help("This adds a delay between frames in microseconds. If the render is too\nfast for you to \"enjoy\", then you can slow it down with this.");

            GamesCgolDensity = this.Config<int>("GAMES_CGOL_DENSITY")
                .Prompt("Cell density")
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("10000"))
                .Default(6)
                .Help("The initial cell density to populate the map with. The map will be\nrandomly initialized with `TOTAL_CELLS * (1 / density)` cells, not\naccounting for overlap.");
        }
    }
}
