using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Games.Match4;

internal sealed class Match4Menu : Menu
{
    public enum InputDeviceSerialConsoleGpioEtc { Consolekey, Gpio }
    public Config<bool> GamesMatch4 { get; private set; } = null!;
    public Config<string> GamesMatch4Progname { get; private set; } = null!;
    public Config<int> GamesMatch4Priority { get; private set; } = null!;
    public Config<int> GamesMatch4Stacksize { get; private set; } = null!;
    public Config<bool> Match4GameDebug { get; private set; } = null!;
    public Config<string> GamesMatch4LedMatrixPath { get; private set; } = null!;
    public Config<int> GamesMatch4LedMatrixRows { get; private set; } = null!;
    public Config<int> GamesMatch4LedMatrixCols { get; private set; } = null!;
    public Choice<InputDeviceSerialConsoleGpioEtc> SelectedInputDeviceSerialConsoleGpioEtc { get; private set; } = null!;
    public Config<string> GamesMatch4DownKeyPath { get; private set; } = null!;
    public Config<string> GamesMatch4LeftKeyPath { get; private set; } = null!;
    public Config<string> GamesMatch4RightKeyPath { get; private set; } = null!;

    internal Match4Menu()
    {
        GamesMatch4 = this.Config<bool>("GAMES_MATCH4")
            .Prompt("Match 4 Game")
            .Default(false)
            .Help("Enable Match 4 game.");

        if (GamesMatch4.Value)
        {
            GamesMatch4Progname = this.Config<string>("GAMES_MATCH4_PROGNAME")
                .Prompt("Program name")
                .Default("match")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            GamesMatch4Priority = this.Config<int>("GAMES_MATCH4_PRIORITY")
                .Prompt("Match 4 Game task priority")
                .Default(100);

            GamesMatch4Stacksize = this.Config<int>("GAMES_MATCH4_STACKSIZE")
                .Prompt("Match 4 Game stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            Match4GameDebug = this.Config<bool>("MATCH4_GAME_DEBUG")
                .Prompt("Print board status to the serial console for debugging")
                .Default(false);

            GamesMatch4LedMatrixPath = this.Config<string>("GAMES_MATCH4_LED_MATRIX_PATH")
                .Prompt("LED matrix path")
                .Default("/dev/leds0")
                .Help("Path of the led matrix");

            GamesMatch4LedMatrixRows = this.Config<int>("GAMES_MATCH4_LED_MATRIX_ROWS")
                .Prompt("LED Matrix row count")
                .Default(8);

            GamesMatch4LedMatrixCols = this.Config<int>("GAMES_MATCH4_LED_MATRIX_COLS")
                .Prompt("LED Matrix column count")
                .Default(8);

            SelectedInputDeviceSerialConsoleGpioEtc = this.Choice<InputDeviceSerialConsoleGpioEtc>(choice =>
            {
                choice.Prompt("Input Device (Serial Console, GPIO, etc)");
                choice.Default(InputDeviceSerialConsoleGpioEtc.Consolekey);

                choice.Option(InputDeviceSerialConsoleGpioEtc.Consolekey, "GAMES_MATCH4_USE_CONSOLEKEY", "Serial Console as Input");

                choice.Option(InputDeviceSerialConsoleGpioEtc.Gpio, "GAMES_MATCH4_USE_GPIO", "GPIO pins as Input");
            });

            if (SelectedInputDeviceSerialConsoleGpioEtc.Is(InputDeviceSerialConsoleGpioEtc.Gpio))
            {
                GamesMatch4DownKeyPath = this.Config<string>("GAMES_MATCH4_DOWN_KEY_PATH")
                    .Prompt("Down key path")
                    .Default("/dev/gpio1")
                    .Help("Path of the down key to read");

                GamesMatch4LeftKeyPath = this.Config<string>("GAMES_MATCH4_LEFT_KEY_PATH")
                    .Prompt("Left key path")
                    .Default("/dev/gpio2")
                    .Help("Path of the left key to read");

                GamesMatch4RightKeyPath = this.Config<string>("GAMES_MATCH4_RIGHT_KEY_PATH")
                    .Prompt("Right key path")
                    .Default("/dev/gpio3")
                    .Help("Path of the right key to read");
            }
        }
    }
}
