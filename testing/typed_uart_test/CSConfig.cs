using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedUartTest;

internal sealed class TypedUartTestMenu : Menu
{
    public Config<bool> TestingTypedUart { get; private set; } = null!;
    public Config<string> TestingTypedUartProgname { get; private set; } = null!;
    public Config<int> TestingTypedUartPriority { get; private set; } = null!;
    public Config<int> TestingTypedUartStacksize { get; private set; } = null!;

    internal TypedUartTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedUart = this.Config<bool>("TESTING_TYPED_UART")
                .Prompt("Typed UART framework verification & interactive test")
                .Default(false)
                .Help("Build the NSH command-line self-test and loopback utility for the Local-COM Typed UART framework.");

            if (TestingTypedUart.Value)
            {
                TestingTypedUartProgname = this.Config<string>("TESTING_TYPED_UART_PROGNAME")
                    .Prompt("Program name")
                    .Default("typed_uart_test");

                TestingTypedUartPriority = this.Config<int>("TESTING_TYPED_UART_PRIORITY")
                    .Prompt("Typed UART test task priority")
                    .Default(100);

                TestingTypedUartStacksize = this.Config<int>("TESTING_TYPED_UART_STACKSIZE")
                    .Prompt("Typed UART test stack size")
                    .Default(4096);
            }
        }
    }
}
