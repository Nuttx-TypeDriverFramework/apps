using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Tee.OpteeClient;

internal sealed class OpteeClientMenu : Menu
{
    public Config<bool> Libteec { get; private set; } = null!;
    public Config<string> OpteeClientVersion { get; private set; } = null!;
    public Config<bool> OpteeSupplicant { get; private set; } = null!;
    public Config<string> OpteeSupplicantProgname { get; private set; } = null!;
    public Config<int> OpteeSupplicantPriority { get; private set; } = null!;
    public Config<int> OpteeSupplicantStacksize { get; private set; } = null!;
    public Config<int> OpteeSupplicantLogLevel { get; private set; } = null!;

    internal OpteeClientMenu()
    {
        Libteec = this.Config<bool>("LIBTEEC")
            .Prompt("TEE client library (libteec)")
            .Default(false)
            .Help("Enable libteec from https://github.com/OP-TEE/optee_client. This\nis OP-TEE project's implementation of GlobalPlatform's TEE client\nAPI specification v1.0 (GPD_SPE_007):\n https://globalplatform.org/specs-library/?filter-committee=tee\nThe TEE Client API describes and defines how a client running in\na rich operating environment (REE, in this case NuttX) should\ncommunicate with the Trusted Execution Environment (TEE) and its\nTrusted Applications (TAs). The library provides a\nwell-established and easy-to-use interface abstracting away much\nof the details of the underlying subsystems. For more information\nplease refer to:\nhttps://optee.readthedocs.io/en/latest/architecture/globalplatform_api.html#tee-client-api");

        if (Libteec.Value)
        {
            OpteeClientVersion = this.Config<string>("OPTEE_CLIENT_VERSION")
                .Prompt("optee_client version (4.6.0)")
                .Default("4.6.0");
        }

        if (Libteec.Value)
        {
            OpteeSupplicant = this.Config<bool>("OPTEE_SUPPLICANT")
                .Prompt("OP-TEE supplicant")
                .Default(false)
                .Help("Enable OP-TEE supplicant from https://github.com/OP-TEE/optee_client.");
        }

        if (OpteeSupplicant.Value)
        {
            OpteeSupplicantProgname = this.Config<string>("OPTEE_SUPPLICANT_PROGNAME")
                .Prompt("Program name")
                .Default("optee_supplicant")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            OpteeSupplicantPriority = this.Config<int>("OPTEE_SUPPLICANT_PRIORITY")
                .Prompt("OP-TEE supplicant task priority")
                .Default(100);

            OpteeSupplicantStacksize = this.Config<int>("OPTEE_SUPPLICANT_STACKSIZE")
                .Prompt("OP-TEE supplicant stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            OpteeSupplicantLogLevel = this.Config<int>("OPTEE_SUPPLICANT_LOG_LEVEL")
                .Prompt("Log level for the supplicant (0\u20114)")
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("4"))
                .Default(0);
        }
    }
}
