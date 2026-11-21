using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Inertial.Madgwick;

internal sealed class MadgwickMenu : Menu
{
    public Config<bool> LibMadgwick { get; private set; } = null!;
    public Config<string> LibMadgwickVer { get; private set; } = null!;

    internal MadgwickMenu()
    {
        if (Symbols.AllowMitComponents.Value)
        {
            LibMadgwick = this.Config<bool>("LIB_MADGWICK")
                .Prompt("Madgwick Fusion Algorithm")
                .Default(false)
                .Help("Enable madgwick fusion algorithm.\nMadgwick is a quick fusion algorithm use integrate\naccelerometer, gyroscope and magnotomer (compass).");
        }

        if (LibMadgwick.Value)
        {
            LibMadgwickVer = this.Config<string>("LIB_MADGWICK_VER")
                .Prompt("Lib Madgwick version")
                .Default("1.2.1");
        }
    }
}
