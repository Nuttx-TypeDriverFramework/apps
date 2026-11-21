using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Lte.Alt1250;

internal sealed class Alt1250Menu : Menu
{
    public Config<Tristate> LteAlt1250 { get; private set; } = null!;
    public Config<string> LteAlt1250Progname { get; private set; } = null!;
    public Config<int> LteAlt1250Priority { get; private set; } = null!;
    public Config<int> LteAlt1250Stacksize { get; private set; } = null!;
    public Config<bool> LteAlt1250EnableHibernationMode { get; private set; } = null!;
    public Alt1250SmsConfigurationMenu SmsConfiguration { get; private set; } = null!;
    public Config<bool> LteAlt1250ExtendIoctl { get; private set; } = null!;
    public Config<bool> LteAlt1250LaunchEventTask { get; private set; } = null!;
    public Config<int> LteAlt1250EventTaskPriority { get; private set; } = null!;
    public Config<int> LteAlt1250EventTaskStacksize { get; private set; } = null!;
    public Config<int> LteAlt1250Containers { get; private set; } = null!;
    public Config<int> LteAlt1250ControlSockets { get; private set; } = null!;
    public Config<bool> LteAlt1250DebugMsg { get; private set; } = null!;

    internal Alt1250Menu()
    {
        if (Symbols.NetUsrsock.Value && Symbols.ModemAlt1250.Value)
        {
            LteAlt1250 = this.Config<Tristate>("LTE_ALT1250")
                .Prompt("ALT1250 usrsock daemon")
                .Default(static () => false)
                .Help("Enable support for the alt1250 usrsock daemon");
            if (Symbols.LteAlt1250.Raw)
            {
                Symbols.NetUsrsockTcp.Value = true;
                Symbols.NetUsrsockIcmp.Value = true;
                Symbols.Pipes.Value = true;
                Symbols.NetUsrsockOther.Raw = "y";
            }
        }

        if (Symbols.LteAlt1250.Raw)
        {
            LteAlt1250Progname = this.Config<string>("LTE_ALT1250_PROGNAME")
                .Prompt("alt1250 program name")
                .Default("alt1250");

            LteAlt1250Priority = this.Config<int>("LTE_ALT1250_PRIORITY")
                .Prompt("alt1250 task priority")
                .Default(100);

            LteAlt1250Stacksize = this.Config<int>("LTE_ALT1250_STACKSIZE")
                .Prompt("alt1250 stack size")
                .Default(2048);

            if (Symbols.Pm.Value)
            {
                LteAlt1250EnableHibernationMode = this.Config<bool>("LTE_ALT1250_ENABLE_HIBERNATION_MODE")
                    .Prompt("Enable LTE hibernation mode")
                    .Default(false)
                    .Help("Enable LTE hibernation mode to reduce current\nconsumption during communication standby.");
            }

            SmsConfiguration = this.Add(new Alt1250SmsConfigurationMenu());

            LteAlt1250ExtendIoctl = this.Config<bool>("LTE_ALT1250_EXTEND_IOCTL")
                .Prompt("Enabling extended ioctl handler")
                .Default(false);

            LteAlt1250LaunchEventTask = this.Config<bool>("LTE_ALT1250_LAUNCH_EVENT_TASK")
                .Prompt("Launches an internal task to handle events")
                .Default(true)
                .Help("Launches an internal task to handle the event.\nIt is also possible to disable this option and handle events with a user task.\nIf disabled, use lapi_evtinit() and lapi_evtyield().");

            if (LteAlt1250LaunchEventTask.Value)
            {
                LteAlt1250EventTaskPriority = this.Config<int>("LTE_ALT1250_EVENT_TASK_PRIORITY")
                    .Prompt("internal task priority")
                    .Default(100);

                LteAlt1250EventTaskStacksize = this.Config<int>("LTE_ALT1250_EVENT_TASK_STACKSIZE")
                    .Prompt("internal task stack size")
                    .Default(2048);
            }

            LteAlt1250Containers = this.Config<int>("LTE_ALT1250_CONTAINERS")
                .Prompt("Number of containers")
                .Default(10)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("255"))
                .Help("Determines the maximum number of containers.\nThe container is a buffer used to communicate with the ALT1250\nthat contains the relevant information for communication.\nIncreasing this value may improve the performance during parallel processing.\nOn the other hand, decreasing this value will reduce the memory usage.");

            LteAlt1250ControlSockets = this.Config<int>("LTE_ALT1250_CONTROL_SOCKETS")
                .Prompt("Number of sockets for control")
                .Default(3)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("10"))
                .Help("Determines the maximum number of sockets used for LAPI and SMS.");

            LteAlt1250DebugMsg = this.Config<bool>("LTE_ALT1250_DEBUG_MSG")
                .Prompt("Enable debug output messages")
                .Default(false);
        }
    }
}

internal sealed class Alt1250SmsConfigurationMenu : Menu
{
    public enum ConfigureNatureOfAddressIndicator { Unknown, International, National, NetworkSpec, Subscriber, Alpanumeric, Abbreviated, Reserved }
    public enum ConfigureNumberingPlanIndicator { Unknown, Isdn, Data, Telex, ServiceCentreSpec, ServiceCentreSpec2, National, Private, Ermes, Reserved }
    public Config<bool> LteAlt1250SmsToa { get; private set; } = null!;
    public Choice<ConfigureNatureOfAddressIndicator> SelectedConfigureNatureOfAddressIndicator { get; private set; } = null!;
    public Choice<ConfigureNumberingPlanIndicator> SelectedConfigureNumberingPlanIndicator { get; private set; } = null!;

    internal Alt1250SmsConfigurationMenu() : base("SMS configuration")
    {
        LteAlt1250SmsToa = this.Config<bool>("LTE_ALT1250_SMS_TOA")
            .Prompt("Configure type of address of destination address")
            .Default(false)
            .Help("Change the type of address of the destination address.");

        if (LteAlt1250SmsToa.Value)
        {
            SelectedConfigureNatureOfAddressIndicator = this.Choice<ConfigureNatureOfAddressIndicator>(choice =>
            {
                choice.Prompt("Configure Nature of Address Indicator");

                choice.Option(ConfigureNatureOfAddressIndicator.Unknown, "LTE_ALT1250_SMS_NAI_UNKNOWN", "Unkown");

                choice.Option(ConfigureNatureOfAddressIndicator.International, "LTE_ALT1250_SMS_NAI_INTERNATIONAL", "International number");

                choice.Option(ConfigureNatureOfAddressIndicator.National, "LTE_ALT1250_SMS_NAI_NATIONAL", "National number");

                choice.Option(ConfigureNatureOfAddressIndicator.NetworkSpec, "LTE_ALT1250_SMS_NAI_NETWORK_SPEC", "Network specific number");

                choice.Option(ConfigureNatureOfAddressIndicator.Subscriber, "LTE_ALT1250_SMS_NAI_SUBSCRIBER", "Subscriber number");

                choice.Option(ConfigureNatureOfAddressIndicator.Alpanumeric, "LTE_ALT1250_SMS_NAI_ALPANUMERIC", "Alphanumeric");

                choice.Option(ConfigureNatureOfAddressIndicator.Abbreviated, "LTE_ALT1250_SMS_NAI_ABBREVIATED", "Abbreviated number");

                choice.Option(ConfigureNatureOfAddressIndicator.Reserved, "LTE_ALT1250_SMS_NAI_RESERVED", "Reserved for extension");
            });
        }

        if (LteAlt1250SmsToa.Value)
        {
            SelectedConfigureNumberingPlanIndicator = this.Choice<ConfigureNumberingPlanIndicator>(choice =>
            {
                choice.Prompt("Configure Numbering Plan Indicator");

                choice.Option(ConfigureNumberingPlanIndicator.Unknown, "LTE_ALT1250_SMS_NPI_UNKNOWN", "Unkown");

                choice.Option(ConfigureNumberingPlanIndicator.Isdn, "LTE_ALT1250_SMS_NPI_ISDN", "ISDN/telephone numbering plan");

                choice.Option(ConfigureNumberingPlanIndicator.Data, "LTE_ALT1250_SMS_NPI_DATA", "Data numbering plan");

                choice.Option(ConfigureNumberingPlanIndicator.Telex, "LTE_ALT1250_SMS_NPI_TELEX", "Telex numbering plan");

                choice.Option(ConfigureNumberingPlanIndicator.ServiceCentreSpec, "LTE_ALT1250_SMS_NPI_SERVICE_CENTRE_SPEC", "Service Centre Specific plan");

                choice.Option(ConfigureNumberingPlanIndicator.ServiceCentreSpec2, "LTE_ALT1250_SMS_NPI_SERVICE_CENTRE_SPEC2", "Service Centre Specific plan-2");

                choice.Option(ConfigureNumberingPlanIndicator.National, "LTE_ALT1250_SMS_NPI_NATIONAL", "National numbering plan");

                choice.Option(ConfigureNumberingPlanIndicator.Private, "LTE_ALT1250_SMS_NPI_PRIVATE", "Private numbering plan");

                choice.Option(ConfigureNumberingPlanIndicator.Ermes, "LTE_ALT1250_SMS_NPI_ERMES", "ERMES numbering plan");

                choice.Option(ConfigureNumberingPlanIndicator.Reserved, "LTE_ALT1250_SMS_NPI_RESERVED", "Reserved for extension");
            });
        }
    }
}
