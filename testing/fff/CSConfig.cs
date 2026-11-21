using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Fff;

internal sealed class FffMenu : Menu
{
    public Config<Tristate> TestingFff { get; private set; } = null!;

    internal FffMenu()
    {
        TestingFff = this.Config<Tristate>("TESTING_FFF")
            .Prompt("Enable FakeFunctionFramework")
            .Default(static () => false)
            .Help("Enable FakeFunctionFramework");
    }
}
