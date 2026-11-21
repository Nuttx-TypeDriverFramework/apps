using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Games.Snake;

internal sealed class SnakeMenu : Menu
{
    public enum InputMethod { Consolekey, Gpio }
    public Config<bool> GamesSnake { get; private set; } = null!;
    public Config<string> GamesSnakeProgname { get; private set; } = null!;
    public Config<int> GamesSnakePriority { get; private set; } = null!;
    public Config<int> GamesSnakeStacksize { get; private set; } = null!;
    public Config<bool> DebugSnakeGame { get; private set; } = null!;
    public Config<string> GamesSnakeLedMatrixPath { get; private set; } = null!;
    public Config<int> GamesSnakeLedMatrixRows { get; private set; } = null!;
    public Config<int> GamesSnakeLedMatrixCols { get; private set; } = null!;
    public Choice<InputMethod> SelectedInputMethod { get; private set; } = null!;
    public Config<string> GamesSnakeUpKeyPath { get; private set; } = null!;
    public Config<string> GamesSnakeDownKeyPath { get; private set; } = null!;
    public Config<string> GamesSnakeLeftKeyPath { get; private set; } = null!;
    public Config<string> GamesSnakeRightKeyPath { get; private set; } = null!;

    internal SnakeMenu()
    {
        GamesSnake = this.Config<bool>("GAMES_SNAKE")
            .Prompt("Snake Game")
            .Default(false)
            .Help("Enable Snake game.");

        if (GamesSnake.Value)
        {
            GamesSnakeProgname = this.Config<string>("GAMES_SNAKE_PROGNAME")
                .Prompt("Program name")
                .Default("snake")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            GamesSnakePriority = this.Config<int>("GAMES_SNAKE_PRIORITY")
                .Prompt("Snake Game task priority")
                .Default(100);

            GamesSnakeStacksize = this.Config<int>("GAMES_SNAKE_STACKSIZE")
                .Prompt("Snake Game stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            DebugSnakeGame = this.Config<bool>("DEBUG_SNAKE_GAME")
                .Prompt("Print board status to the serial console for debugging")
                .Default(false);

            GamesSnakeLedMatrixPath = this.Config<string>("GAMES_SNAKE_LED_MATRIX_PATH")
                .Prompt("LED matrix path")
                .Default("/dev/leds0")
                .Help("Path of the led matrix");

            GamesSnakeLedMatrixRows = this.Config<int>("GAMES_SNAKE_LED_MATRIX_ROWS")
                .Prompt("LED Matrix row count")
                .Default(8);

            GamesSnakeLedMatrixCols = this.Config<int>("GAMES_SNAKE_LED_MATRIX_COLS")
                .Prompt("LED Matrix column count")
                .Default(8);

            SelectedInputMethod = this.Choice<InputMethod>("INPUT_METHOD", choice =>
            {
                choice.Prompt("Input Device (Serial Console, GPIO, etc)");
                choice.Default(InputMethod.Consolekey);

                choice.Option(InputMethod.Consolekey, "GAMES_SNAKE_USE_CONSOLEKEY", "Serial Console as Input");

                choice.Option(InputMethod.Gpio, "GAMES_SNAKE_USE_GPIO", "GPIO pins as Input");
            });

            if (SelectedInputMethod.Is(InputMethod.Gpio))
            {
                GamesSnakeUpKeyPath = this.Config<string>("GAMES_SNAKE_UP_KEY_PATH")
                    .Prompt("Up key path")
                    .Default("/dev/gpio0")
                    .Help("Path of the up key to read");

                GamesSnakeDownKeyPath = this.Config<string>("GAMES_SNAKE_DOWN_KEY_PATH")
                    .Prompt("Down key path")
                    .Default("/dev/gpio1")
                    .Help("Path of the down key to read");

                GamesSnakeLeftKeyPath = this.Config<string>("GAMES_SNAKE_LEFT_KEY_PATH")
                    .Prompt("Left key path")
                    .Default("/dev/gpio2")
                    .Help("Path of the left key to read");

                GamesSnakeRightKeyPath = this.Config<string>("GAMES_SNAKE_RIGHT_KEY_PATH")
                    .Prompt("Right key path")
                    .Default("/dev/gpio3")
                    .Help("Path of the right key to read");
            }
        }
    }
}
