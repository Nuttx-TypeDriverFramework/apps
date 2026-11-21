using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Buttons;

internal sealed class ButtonsMenu : Menu
{
    public enum NotificationMechanism { Signal, Poll }
    public Config<Tristate> ExamplesButtons { get; private set; } = null!;
    public Config<string> ExamplesButtonsProgname { get; private set; } = null!;
    public Config<int> ExamplesButtonsPriority { get; private set; } = null!;
    public Config<int> ExamplesButtonsStacksize { get; private set; } = null!;
    public Config<string> ExamplesButtonsDevpath { get; private set; } = null!;
    public Config<bool> ExamplesButtonsNames { get; private set; } = null!;
    public Choice<NotificationMechanism> SelectedNotificationMechanism { get; private set; } = null!;
    public Config<int> ExamplesButtonsQtd { get; private set; } = null!;
    public Config<string> ExamplesButtonsName0 { get; private set; } = null!;
    public Config<string> ExamplesButtonsName1 { get; private set; } = null!;
    public Config<string> ExamplesButtonsName2 { get; private set; } = null!;
    public Config<string> ExamplesButtonsName3 { get; private set; } = null!;
    public Config<string> ExamplesButtonsName4 { get; private set; } = null!;
    public Config<string> ExamplesButtonsName5 { get; private set; } = null!;
    public Config<string> ExamplesButtonsName6 { get; private set; } = null!;
    public Config<string> ExamplesButtonsName7 { get; private set; } = null!;

    internal ButtonsMenu()
    {
        if (Symbols.InputButtons.Value)
        {
            ExamplesButtons = this.Config<Tristate>("EXAMPLES_BUTTONS")
                .Prompt("Buttons driver example")
                .Default(static () => false)
                .Help("Enable the Buttons drivers example");
        }

        if (Symbols.ExamplesButtons.Raw)
        {
            ExamplesButtonsProgname = this.Config<string>("EXAMPLES_BUTTONS_PROGNAME")
                .Prompt("Program name")
                .Default("buttons")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesButtonsPriority = this.Config<int>("EXAMPLES_BUTTONS_PRIORITY")
                .Prompt("Button task priority")
                .Default(100);

            ExamplesButtonsStacksize = this.Config<int>("EXAMPLES_BUTTONS_STACKSIZE")
                .Prompt("Button stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesButtonsDevpath = this.Config<string>("EXAMPLES_BUTTONS_DEVPATH")
                .Prompt("Button device path")
                .Default("/dev/buttons");

            ExamplesButtonsNames = this.Config<bool>("EXAMPLES_BUTTONS_NAMES")
                .Prompt("Show Buttons Names")
                .Default(false)
                .Help("Enable to show the button's name in the application.");

            SelectedNotificationMechanism = this.Choice<NotificationMechanism>(choice =>
            {
                choice.Prompt("Notification mechanism");
                choice.Default(NotificationMechanism.Signal);

                choice.Option(NotificationMechanism.Signal, "EXAMPLES_BUTTONS_SIGNAL", "Notify using signals");

                choice.Option(NotificationMechanism.Poll, "EXAMPLES_BUTTONS_POLL", "Notify using poll()");
            });

            if (ExamplesButtonsNames.Value)
            {
                ExamplesButtonsQtd = this.Config<int>("EXAMPLES_BUTTONS_QTD")
                    .Prompt("Number of Buttons in the Board")
                    .Default(8);

                ExamplesButtonsName0 = this.Config<string>("EXAMPLES_BUTTONS_NAME0")
                    .Prompt("Button 0 Name")
                    .Default("BUTTON0");

                ExamplesButtonsName1 = this.Config<string>("EXAMPLES_BUTTONS_NAME1")
                    .Prompt("Button 1 Name")
                    .Default("BUTTON1");

                ExamplesButtonsName2 = this.Config<string>("EXAMPLES_BUTTONS_NAME2")
                    .Prompt("Button 2 Name")
                    .Default("BUTTON2");

                ExamplesButtonsName3 = this.Config<string>("EXAMPLES_BUTTONS_NAME3")
                    .Prompt("Button 3 Name")
                    .Default("BUTTON3");

                ExamplesButtonsName4 = this.Config<string>("EXAMPLES_BUTTONS_NAME4")
                    .Prompt("Button 4 Name")
                    .Default("BUTTON4");

                ExamplesButtonsName5 = this.Config<string>("EXAMPLES_BUTTONS_NAME5")
                    .Prompt("Button 5 Name")
                    .Default("BUTTON5");

                ExamplesButtonsName6 = this.Config<string>("EXAMPLES_BUTTONS_NAME6")
                    .Prompt("Button 6 Name")
                    .Default("BUTTON6");

                ExamplesButtonsName7 = this.Config<string>("EXAMPLES_BUTTONS_NAME7")
                    .Prompt("Button 7 Name")
                    .Default("BUTTON7");
            }
        }
    }
}
