using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Sendmail;

internal sealed class SendmailMenu : Menu
{
    public Config<Tristate> ExamplesSendmail { get; private set; } = null!;
    public Config<bool> ExamplesSendmailNomac { get; private set; } = null!;
    public Config<Hex> ExamplesSendmailIpaddr { get; private set; } = null!;
    public Config<Hex> ExamplesSendmailDripaddr { get; private set; } = null!;
    public Config<Hex> ExamplesSendmailServeraddr { get; private set; } = null!;
    public Config<Hex> ExamplesSendmailNetmask { get; private set; } = null!;
    public Config<int> ExamplesSendmailPort { get; private set; } = null!;
    public Config<string> ExamplesSendmailRecipient { get; private set; } = null!;
    public Config<string> ExamplesSendmailSender { get; private set; } = null!;
    public Config<string> ExamplesSendmailSubject { get; private set; } = null!;
    public Config<string> ExamplesSendmailBody { get; private set; } = null!;

    internal SendmailMenu()
    {
        if (Symbols.NetIpv4.Value)
        {
            if (Symbols.NetTcp.Value)
            {
                ExamplesSendmail = this.Config<Tristate>("EXAMPLES_SENDMAIL")
                    .Prompt("Sendmail example")
                    .Default(static () => false)
                    .Help("Enable the sendmail example");
                if (Symbols.ExamplesSendmail.Raw)
                {
                    Symbols.NetutilsSmtp.Value = true;
                }
            }
        }

        if (Symbols.ExamplesSendmail.Raw)
        {
            ExamplesSendmailNomac = this.Config<bool>("EXAMPLES_SENDMAIL_NOMAC")
                .Prompt("Use Canned MAC Address")
                .Default(false)
                .Help("If the hardware has no MAC address of its own, define this =y to\nprovide a bogus address for testing.");

            ExamplesSendmailIpaddr = this.Config<Hex>("EXAMPLES_SENDMAIL_IPADDR")
                .Prompt("Target IP address")
                .Default(static () => RuleValue.From("0x0a000002"))
                .Help("The target IP address.  Default 10.0.0.2 (0x0a000002)");

            ExamplesSendmailDripaddr = this.Config<Hex>("EXAMPLES_SENDMAIL_DRIPADDR")
                .Prompt("Default Router IP address (Gateway)")
                .Default(static () => RuleValue.From("0x0a000001"))
                .Help("The default router address. Default 10.0.0.1 (0x0a000001)");

            ExamplesSendmailServeraddr = this.Config<Hex>("EXAMPLES_SENDMAIL_SERVERADDR")
                .Prompt("SMTP Server address")
                .Default(static () => RuleValue.From("0x0a000003"))
                .Help("The SMTP Server address. Default 10.0.0.3 (0x0a000003)");

            ExamplesSendmailNetmask = this.Config<Hex>("EXAMPLES_SENDMAIL_NETMASK")
                .Prompt("Network Mask")
                .Default(static () => RuleValue.From("0xffffff00"))
                .Help("The network mask.  Default: 255.255.255.0 (0xffffff00)");

            ExamplesSendmailPort = this.Config<int>("EXAMPLES_SENDMAIL_PORT")
                .Prompt("Server Port")
                .Default(25)
                .Help("The SMTP server's port.  Default 25.");

            ExamplesSendmailRecipient = this.Config<string>("EXAMPLES_SENDMAIL_RECIPIENT")
                .Prompt("Recipient email")
                .Default("Jane Doe <jane.doe@janedoemail.com>");

            ExamplesSendmailSender = this.Config<string>("EXAMPLES_SENDMAIL_SENDER")
                .Prompt("Sender email")
                .Default("John Doe <john.doe@johndoemail.com>");

            ExamplesSendmailSubject = this.Config<string>("EXAMPLES_SENDMAIL_SUBJECT")
                .Prompt("Subject")
                .Default("Test");

            ExamplesSendmailBody = this.Config<string>("EXAMPLES_SENDMAIL_BODY")
                .Prompt("Mail Body")
                .Default("This is a test");
        }
    }
}
