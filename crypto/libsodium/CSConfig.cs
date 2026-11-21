using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Crypto.Libsodium;

internal sealed class LibsodiumMenu : Menu
{
    public Config<bool> Libsodium { get; private set; } = null!;
    public Config<string> LibsodiumVersion { get; private set; } = null!;
    public Config<Tristate> LibsodiumTest { get; private set; } = null!;
    public Config<int> LibsodiumTestPriority { get; private set; } = null!;
    public Config<int> LibsodiumTestStacksize { get; private set; } = null!;

    internal LibsodiumMenu()
    {
        if (Symbols.AllowIcsComponents.Value)
        {
            Libsodium = this.Config<bool>("LIBSODIUM", isMenu: true)
                .Prompt("Libsodium Cryptography Library")
                .Default(false)
                .Help("Enable support for Libsodium.");
        }

        if (Libsodium.Value)
        {
            LibsodiumVersion = this.Config<string>("LIBSODIUM_VERSION")
                .Prompt("Libsodium Version")
                .Default("1.0.18");

            LibsodiumTest = this.Config<Tristate>("LIBSODIUM_TEST")
                .Prompt("Enable Libsodium test")
                .Default(static () => false)
                .Help("Enable the Libsodium test.");

            if (Symbols.LibsodiumTest.Raw)
            {
                LibsodiumTestPriority = this.Config<int>("LIBSODIUM_TEST_PRIORITY")
                    .Prompt("Libsodium test priority")
                    .Default(100);

                LibsodiumTestStacksize = this.Config<int>("LIBSODIUM_TEST_STACKSIZE")
                    .Prompt("Libsodium test stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }
        }
    }
}
