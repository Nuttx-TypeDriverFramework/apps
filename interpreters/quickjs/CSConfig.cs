using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Interpreters.Quickjs;

internal sealed class QuickjsMenu : Menu
{
    public enum QuickJSCommandLineInterpreter { None, Mini, Full }
    public Config<Tristate> InterpretersQuickjs { get; private set; } = null!;
    public Choice<QuickJSCommandLineInterpreter> SelectedQuickJSCommandLineInterpreter { get; private set; } = null!;
    public Config<bool> InterpretersQuickjsBignum { get; private set; } = null!;
    public Config<int> InterpretersQuickjsPriority { get; private set; } = null!;
    public Config<int> InterpretersQuickjsStacksize { get; private set; } = null!;
    public Config<bool> InterpretersQuickjsExtHook { get; private set; } = null!;

    internal QuickjsMenu()
    {
        InterpretersQuickjs = this.Config<Tristate>("INTERPRETERS_QUICKJS")
            .Prompt("QuickJS JavaScript interpreter")
            .Default(static () => false);

        if (Symbols.InterpretersQuickjs.Raw)
        {
            SelectedQuickJSCommandLineInterpreter = this.Choice<QuickJSCommandLineInterpreter>(choice =>
            {
                choice.Prompt("QuickJS command line interpreter");
                choice.Default(QuickJSCommandLineInterpreter.None);

                choice.Option(QuickJSCommandLineInterpreter.None, "INTERPRETERS_QUICKJS_NONE", "Disable quickjs interpreter");

                choice.Option(QuickJSCommandLineInterpreter.Mini, "INTERPRETERS_QUICKJS_MINI", "Minimal quickjs interpreter");

                choice.Option(QuickJSCommandLineInterpreter.Full, "INTERPRETERS_QUICKJS_FULL", "normal quickjs interpreter");
            });

            InterpretersQuickjsBignum = this.Config<bool>("INTERPRETERS_QUICKJS_BIGNUM")
                .Prompt("Bignum support")
                .Default(false)
                .Help("It's depend on libatomic,\nNot all platform support it.");

            InterpretersQuickjsPriority = this.Config<int>("INTERPRETERS_QUICKJS_PRIORITY")
                .Prompt("QuickJS interpreter priority")
                .Default(100);

            InterpretersQuickjsStacksize = this.Config<int>("INTERPRETERS_QUICKJS_STACKSIZE")
                .Prompt("QuickJS interpreter stack size")
                .Default(8192);

            if (SelectedQuickJSCommandLineInterpreter.Is(QuickJSCommandLineInterpreter.Mini))
            {
                InterpretersQuickjsExtHook = this.Config<bool>("INTERPRETERS_QUICKJS_EXT_HOOK")
                    .Prompt("External init/destroy hook")
                    .Default(false)
                    .Help("Since minimal interpreter only support 'console.log',\nyou can export custom module by implement init/destroy hook.");
            }
        }
    }
}
