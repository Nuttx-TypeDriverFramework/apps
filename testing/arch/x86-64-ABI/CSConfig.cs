using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Arch.X8664ABI;

internal sealed class X8664AbiMenu : Menu
{
    public Config<bool> TestingX8664Abi { get; private set; } = null!;

    internal X8664AbiMenu()
    {
        if (Symbols.AllowGplComponents.Value)
        {
            TestingX8664Abi = this.Config<bool>("TESTING_X86_64_ABI")
                .Prompt("X86_64_ABI testing support")
                .Default(false)
                .Help("Enable support for the X86_64_ABI testing framework");
        }
    }
}
