using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Industry.Scpi;

internal sealed class ScpiMenu : Menu
{
    public Config<Tristate> ScpiParser { get; private set; } = null!;
    public Config<bool> ScpiParserDemo { get; private set; } = null!;
    public Config<int> ScpiParserDemoPriority { get; private set; } = null!;
    public Config<int> ScpiParserDemoStacksize { get; private set; } = null!;

    internal ScpiMenu()
    {
        ScpiParser = this.Config<Tristate>("SCPI_PARSER")
            .Prompt("SCPI instrument side parser")
            .Default(static () => false);

        if (Symbols.ScpiParser.Raw)
        {
            ScpiParserDemo = this.Config<bool>("SCPI_PARSER_DEMO")
                .Prompt("Enable the SCPI parser library demo")
                .Default(false);
        }

        if (ScpiParserDemo.Value)
        {
            ScpiParserDemoPriority = this.Config<int>("SCPI_PARSER_DEMO_PRIORITY")
                .Prompt("SCPI demo program priority")
                .Default(100);

            ScpiParserDemoStacksize = this.Config<int>("SCPI_PARSER_DEMO_STACKSIZE")
                .Prompt("SCPI demo program stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
