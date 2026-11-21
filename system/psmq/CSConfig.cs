using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Psmq;

internal sealed class PsmqMenu : Menu
{
    public Config<bool> SystemPsmq { get; private set; } = null!;
    public Config<int> PsmqMaxClients { get; private set; } = null!;
    public Config<int> PsmqMsgMax { get; private set; } = null!;
    public Config<int> PsmqdPriority { get; private set; } = null!;
    public Config<int> PsmqdStacksize { get; private set; } = null!;
    public Config<bool> PsmqToolsPub { get; private set; } = null!;
    public Config<int> PsmqPubPriority { get; private set; } = null!;
    public Config<int> PsmqPubStacksize { get; private set; } = null!;
    public Config<bool> PsmqToolsSub { get; private set; } = null!;
    public Config<int> PsmqSubPriority { get; private set; } = null!;
    public Config<int> PsmqSubStacksize { get; private set; } = null!;

    internal PsmqMenu()
    {
        if (Symbols.DisableMqueue.Value || !Symbols.LoggingEmbedlog.Value)
        {
            this.Comment("psmq requires LOGGING_EMBEDLOG and !DISABLE_MQUEUE");
        }

        if (!Symbols.DisableMqueue.Value && Symbols.LoggingEmbedlog.Value)
        {
            SystemPsmq = this.Config<bool>("SYSTEM_PSMQ", isMenu: true)
                .Prompt("psmq")
                .Default(false)
                .Help("psmq is tool set which allows IPC communication in publish/subscribe way\ncreated on top of posix messege queue. Full documentation is available\nat: https://psmq.bofc.pl (despite the domain, it is in english).\n\nLibrary is licensed under BSD 2-clause license. See LICENSE file in\nthe downloaded code for license details.");
        }

        if (SystemPsmq.Value)
        {
            PsmqMaxClients = this.Config<int>("PSMQ_MAX_CLIENTS")
                .Prompt("Max number of clients")
                .Default(8)
                .Help("This  defines  how  many  clients  single  broker process will\nsupport.  Broker will return error for clients that want to\nregister to it and there are already max clients connected.  psmqd\nwill  allocate client array with static storage duration that is\nabout 12 bytes (may vary depending on architecture) for each\nclient.");

            PsmqMsgMax = this.Config<int>("PSMQ_MSG_MAX")
                .Prompt("Max size of payload")
                .Range(static () => RuleValue.From("6"), static () => RuleValue.From("2147483647"))
                .Default(24)
                .Help("Defines maximum size of message that can be sent via psmq.\nMessage consists of topic and payload. Topic is always\nnull-terminated after which payload follows. This allows\nfor some flexibility, ie if PSMQ_MSG_MAX was be 10, then\ntopic could be 3 bytes long and payload 7, but also\ntopic could take 9 bytes and payload only 1.\n\nThis value has direct impact on runtime memory usage by\npsmq as this increases size of struct that is used when\nallocating memory for client. This has no impact on\nnumber of bytes that are sent because only actual data\nis sent over mqueue.");

            PsmqdPriority = this.Config<int>("PSMQD_PRIORITY")
                .Prompt("psmqd broker task priority")
                .Default(100);

            PsmqdStacksize = this.Config<int>("PSMQD_STACKSIZE")
                .Prompt("psmqd broker stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            PsmqToolsPub = this.Config<bool>("PSMQ_TOOLS_PUB")
                .Prompt("Enable psmq_pub tool")
                .Default(false)
                .Help("Enables program which allows to publish message over psmq directly\nfrom command line.");

            if (PsmqToolsPub.Value)
            {
                PsmqPubPriority = this.Config<int>("PSMQ_PUB_PRIORITY")
                    .Prompt("psmq_pub broker task priority")
                    .Default(100);

                PsmqPubStacksize = this.Config<int>("PSMQ_PUB_STACKSIZE")
                    .Prompt("psmq_pub broker stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }

            PsmqToolsSub = this.Config<bool>("PSMQ_TOOLS_SUB")
                .Prompt("Enable psmq_sub tool")
                .Default(false)
                .Help("Enables program which allows to listen to published messages on\nchosen topics. It also has capabilities to log these messages to\na chosen file.");

            if (PsmqToolsSub.Value)
            {
                PsmqSubPriority = this.Config<int>("PSMQ_SUB_PRIORITY")
                    .Prompt("psmq_sub broker task priority")
                    .Default(100);

                PsmqSubStacksize = this.Config<int>("PSMQ_SUB_STACKSIZE")
                    .Prompt("psmq_sub broker stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }
        }
    }
}
