using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Games.Brickmatch;

internal sealed class BrickmatchMenu : Menu
{
    public enum OutputDeviceLedMatrixLcdScreenEtc { LcdScreen, LedMatrix }
    public enum InputDeviceJoystickGestureSensorEtc { Consolekey, Djoystick, Gesture, Gpio }
    public Config<bool> GamesBrickmatch { get; private set; } = null!;
    public Config<string> GamesBrickmatchProgname { get; private set; } = null!;
    public Config<int> GamesBrickmatchPriority { get; private set; } = null!;
    public Config<int> GamesBrickmatchStacksize { get; private set; } = null!;
    public Choice<OutputDeviceLedMatrixLcdScreenEtc> SelectedOutputDeviceLedMatrixLcdScreenEtc { get; private set; } = null!;
    public Config<string> GamesBrickmatchLedMatrixPath { get; private set; } = null!;
    public Config<int> GamesBrickmatchLedMatrixRows { get; private set; } = null!;
    public Config<int> GamesBrickmatchLedMatrixCols { get; private set; } = null!;
    public Choice<InputDeviceJoystickGestureSensorEtc> SelectedInputDeviceJoystickGestureSensorEtc { get; private set; } = null!;
    public Config<string> GamesBrickmatchUpKeyPath { get; private set; } = null!;
    public Config<string> GamesBrickmatchDownKeyPath { get; private set; } = null!;
    public Config<string> GamesBrickmatchLeftKeyPath { get; private set; } = null!;
    public Config<string> GamesBrickmatchRightKeyPath { get; private set; } = null!;

    internal BrickmatchMenu()
    {
        GamesBrickmatch = this.Config<bool>("GAMES_BRICKMATCH")
            .Prompt("Brickmatch Game")
            .Default(false)
            .Help("Enable Brickmatch games. Brickmatch is like a mix\nbetween Tetris and Crush Candy. The inspiration came\nfrom a Shift game that was available for Android in the\nF-Droid store. The original game source code still here:\nhttps://github.com/boombuler/Shift/ but the game only works\nfor old Android versions (4.x).\nNOTE: The source code here is not based on that code from\nabove github.");

        if (GamesBrickmatch.Value)
        {
            GamesBrickmatchProgname = this.Config<string>("GAMES_BRICKMATCH_PROGNAME")
                .Prompt("Program name")
                .Default("brick")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            GamesBrickmatchPriority = this.Config<int>("GAMES_BRICKMATCH_PRIORITY")
                .Prompt("Brickmatch Game task priority")
                .Default(100);

            GamesBrickmatchStacksize = this.Config<int>("GAMES_BRICKMATCH_STACKSIZE")
                .Prompt("Brickmatch Game stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SelectedOutputDeviceLedMatrixLcdScreenEtc = this.Choice<OutputDeviceLedMatrixLcdScreenEtc>(choice =>
            {
                choice.Prompt("Output Device (LED Matrix, LCD Screen, etc)");
                choice.Default(OutputDeviceLedMatrixLcdScreenEtc.LcdScreen);

                choice.Option(OutputDeviceLedMatrixLcdScreenEtc.LcdScreen, "GAMES_BRICKMATCH_USE_LCD_SCREEN", "LCD Screen as Output (Also APA102 Matrix as LCD Interface)");

                choice.Option(OutputDeviceLedMatrixLcdScreenEtc.LedMatrix, "GAMES_BRICKMATCH_USE_LED_MATRIX", "LED Matrix as Output");
            });

            if (SelectedOutputDeviceLedMatrixLcdScreenEtc.Is(OutputDeviceLedMatrixLcdScreenEtc.LedMatrix))
            {
                GamesBrickmatchLedMatrixPath = this.Config<string>("GAMES_BRICKMATCH_LED_MATRIX_PATH")
                    .Prompt("LED matrix path")
                    .Default("/dev/leds0")
                    .Help("Path of the led matrix");

                GamesBrickmatchLedMatrixRows = this.Config<int>("GAMES_BRICKMATCH_LED_MATRIX_ROWS")
                    .Prompt("LED Matrix row count")
                    .Default(8);

                GamesBrickmatchLedMatrixCols = this.Config<int>("GAMES_BRICKMATCH_LED_MATRIX_COLS")
                    .Prompt("LED Matrix column count")
                    .Default(8);
            }

            SelectedInputDeviceJoystickGestureSensorEtc = this.Choice<InputDeviceJoystickGestureSensorEtc>(choice =>
            {
                choice.Prompt("Input Device (Joystick, Gesture Sensor, etc)");
                choice.Default(InputDeviceJoystickGestureSensorEtc.Consolekey);

                if (!Symbols.InputDjoystick.Value && !Symbols.SensorsApds9960.Value)
                {
                    choice.Option(InputDeviceJoystickGestureSensorEtc.Consolekey, "GAMES_BRICKMATCH_USE_CONSOLEKEY", "Serial Console as Input");
                }

                if (Symbols.InputDjoystick.Value)
                {
                    choice.Option(InputDeviceJoystickGestureSensorEtc.Djoystick, "GAMES_BRICKMATCH_USE_DJOYSTICK", "Discrete Joystick as Input");
                }

                if (Symbols.SensorsApds9960.Value)
                {
                    choice.Option(InputDeviceJoystickGestureSensorEtc.Gesture, "GAMES_BRICKMATCH_USE_GESTURE", "Gesture Sensor APDS-9960 as Input");
                }

                choice.Option(InputDeviceJoystickGestureSensorEtc.Gpio, "GAMES_BRICKMATCH_USE_GPIO", "GPIO pins as Input");
            });

            if (SelectedInputDeviceJoystickGestureSensorEtc.Is(InputDeviceJoystickGestureSensorEtc.Gpio))
            {
                GamesBrickmatchUpKeyPath = this.Config<string>("GAMES_BRICKMATCH_UP_KEY_PATH")
                    .Prompt("Up key path")
                    .Default("/dev/gpio0")
                    .Help("Path of the up key to read");

                GamesBrickmatchDownKeyPath = this.Config<string>("GAMES_BRICKMATCH_DOWN_KEY_PATH")
                    .Prompt("Down key path")
                    .Default("/dev/gpio1")
                    .Help("Path of the down key to read");

                GamesBrickmatchLeftKeyPath = this.Config<string>("GAMES_BRICKMATCH_LEFT_KEY_PATH")
                    .Prompt("Left key path")
                    .Default("/dev/gpio2")
                    .Help("Path of the left key to read");

                GamesBrickmatchRightKeyPath = this.Config<string>("GAMES_BRICKMATCH_RIGHT_KEY_PATH")
                    .Prompt("Right key path")
                    .Default("/dev/gpio3")
                    .Help("Path of the right key to read");
            }
        }
    }
}
