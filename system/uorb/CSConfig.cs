using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Uorb;

internal sealed class UorbMenu : Menu
{
    public Config<Tristate> Uorb { get; private set; } = null!;
    public Config<int> UorbPriority { get; private set; } = null!;
    public Config<int> UorbStacksize { get; private set; } = null!;
    public Config<bool> UorbFormat { get; private set; } = null!;
    public Config<bool> UorbListener { get; private set; } = null!;
    public Config<bool> UorbGenerator { get; private set; } = null!;
    public Config<bool> UorbTests { get; private set; } = null!;
    public Config<int> UorbLoopMaxEvents { get; private set; } = null!;
    public Config<string> UorbStorageDir { get; private set; } = null!;
    public Config<bool> DebugUorb { get; private set; } = null!;
    public Config<bool> UorbAlert { get; private set; } = null!;
    public Config<bool> UorbError { get; private set; } = null!;
    public Config<bool> UorbWarn { get; private set; } = null!;
    public Config<bool> UorbInfo { get; private set; } = null!;

    internal UorbMenu()
    {
        if (Symbols.Sensors.Value && Symbols.Usensor.Value)
        {
            Uorb = this.Config<Tristate>("UORB", isMenu: true)
                .Prompt("uorb(micro object request broker)")
                .Default(static () => false);
        }

        if (Symbols.Uorb.Raw)
        {
            UorbPriority = this.Config<int>("UORB_PRIORITY")
                .Prompt("task priority")
                .Default(100);

            UorbStacksize = this.Config<int>("UORB_STACKSIZE")
                .Prompt("stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            UorbFormat = this.Config<bool>("UORB_FORMAT")
                .Default(false);

            UorbListener = this.Config<bool>("UORB_LISTENER")
                .Prompt("uorb listener")
                .Default(false);
            if (Symbols.UorbListener.Value)
            {
                Symbols.UorbFormat.Value = true;
            }

            UorbGenerator = this.Config<bool>("UORB_GENERATOR")
                .Prompt("uorb generator")
                .Default(false);
            if (Symbols.UorbGenerator.Value)
            {
                Symbols.UorbFormat.Value = true;
            }

            UorbTests = this.Config<bool>("UORB_TESTS")
                .Prompt("uorb unit tests")
                .Default(false);

            if (Symbols.EventFd.Value)
            {
                UorbLoopMaxEvents = this.Config<int>("UORB_LOOP_MAX_EVENTS")
                    .Prompt("uorb loop max events")
                    .Default(0);
            }

            if (UorbTests.Value)
            {
                UorbStorageDir = this.Config<string>("UORB_STORAGE_DIR")
                    .Prompt("uorb test result storage dir")
                    .Default("/data/");
            }

            if (Symbols.LibcFloatingpoint.Value && Symbols.SensorsUseFloat.Value)
            {
                DebugUorb = this.Config<bool>("DEBUG_UORB")
                    .Prompt("uorb debug output")
                    .Default(false);
                if (Symbols.DebugUorb.Value)
                {
                    Symbols.LibcPrintExtension.Value = true;
                    Symbols.UorbFormat.Value = true;
                }
            }

            if (DebugUorb.Value)
            {
                if (Symbols.DebugAlert.Value)
                {
                    UorbAlert = this.Config<bool>("UORB_ALERT")
                        .Prompt("uorb panic output")
                        .Default(false);
                }

                if (Symbols.DebugError.Value)
                {
                    UorbError = this.Config<bool>("UORB_ERROR")
                        .Prompt("uorb error output")
                        .Default(false);
                }

                if (Symbols.DebugWarn.Value)
                {
                    UorbWarn = this.Config<bool>("UORB_WARN")
                        .Prompt("uorb warn output")
                        .Default(false);
                }

                if (Symbols.DebugInfo.Value)
                {
                    UorbInfo = this.Config<bool>("UORB_INFO")
                        .Prompt("uorb info output")
                        .Default(false);
                }
            }
        }
    }
}
