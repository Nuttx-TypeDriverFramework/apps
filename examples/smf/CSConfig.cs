using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Smf;

internal sealed class SmfMenu : Menu
{
    public Config<Tristate> ExamplesSmf { get; private set; } = null!;
    public Config<string> ExamplesSmfProgname { get; private set; } = null!;
    public Config<int> ExamplesSmfPriority { get; private set; } = null!;
    public Config<int> ExamplesSmfStacksize { get; private set; } = null!;
    public Config<int> ExamplesSmfEventQueueSize { get; private set; } = null!;
    public Config<string> ExamplesSmfMqName { get; private set; } = null!;

    internal SmfMenu()
    {
        if (Symbols.NshBuiltinApps.Value)
        {
            if (Symbols.SystemSmf.Value)
            {
                if (Symbols.SystemSmfAncestorSupport.Value)
                {
                    if (Symbols.SystemSmfInitialTransition.Value)
                    {
                        ExamplesSmf = this.Config<Tristate>("EXAMPLES_SMF")
                            .Prompt("State Machine Framework PSICC2 demo (HSM)")
                            .Default(static () => false);
                    }
                }
            }
        }

        if (Symbols.ExamplesSmf.Raw)
        {
            ExamplesSmfProgname = this.Config<string>("EXAMPLES_SMF_PROGNAME")
                .Prompt("Program name")
                .Default("hsm_psicc2");

            ExamplesSmfPriority = this.Config<int>("EXAMPLES_SMF_PRIORITY")
                .Prompt("Priority")
                .Default(100);

            ExamplesSmfStacksize = this.Config<int>("EXAMPLES_SMF_STACKSIZE")
                .Prompt("Stack size")
                .Default(2048);

            ExamplesSmfEventQueueSize = this.Config<int>("EXAMPLES_SMF_EVENT_QUEUE_SIZE")
                .Prompt("Event queue size")
                .Default(10);

            ExamplesSmfMqName = this.Config<string>("EXAMPLES_SMF_MQ_NAME")
                .Prompt("Message queue name")
                .Default("/hsm_psicc2_mq");
        }
    }
}
