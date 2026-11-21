using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Logging.Nxscope;

internal sealed class NxscopeMenu : Menu
{
    public Config<bool> LoggingNxscope { get; private set; } = null!;
    public Config<bool> LoggingNxscopeIntfSerial { get; private set; } = null!;
    public Config<bool> LoggingNxscopeIntfUdp { get; private set; } = null!;
    public Config<bool> LoggingNxscopeIntfDummy { get; private set; } = null!;
    public Config<bool> LoggingNxscopeProtoSer { get; private set; } = null!;
    public Config<bool> LoggingNxscopeDivider { get; private set; } = null!;
    public Config<bool> LoggingNxscopeAckframes { get; private set; } = null!;
    public Config<bool> LoggingNxscopeUsertypes { get; private set; } = null!;
    public Config<bool> LoggingNxscopeCrichannels { get; private set; } = null!;
    public Config<bool> LoggingNxscopeDisablePutlock { get; private set; } = null!;

    internal NxscopeMenu()
    {
        LoggingNxscope = this.Config<bool>("LOGGING_NXSCOPE")
            .Prompt("NxScope interface")
            .Default(false);

        if (LoggingNxscope.Value)
        {
            LoggingNxscopeIntfSerial = this.Config<bool>("LOGGING_NXSCOPE_INTF_SERIAL")
                .Prompt("NxScope serial port interface support")
                .Default(false)
                .Help("For details, see logging/nxscope/nxscope_iserial.c");

            LoggingNxscopeIntfUdp = this.Config<bool>("LOGGING_NXSCOPE_INTF_UDP")
                .Prompt("NxScope UDP interface support")
                .Default(false)
                .Help("For details, see logging/nxscope/nxscope_iudp.c");

            LoggingNxscopeIntfDummy = this.Config<bool>("LOGGING_NXSCOPE_INTF_DUMMY")
                .Prompt("NxScope dummy interface support")
                .Default(false)
                .Help("Useful for debug purposes. For details, see logging/nxscope/nxscope_idummy.c");

            LoggingNxscopeProtoSer = this.Config<bool>("LOGGING_NXSCOPE_PROTO_SER")
                .Prompt("NxScope default serial protocol support")
                .Default(true)
                .Help("For frame details, see logging/nxscope/nxscope_pser.c");

            LoggingNxscopeDivider = this.Config<bool>("LOGGING_NXSCOPE_DIVIDER")
                .Prompt("NxScope support for samples divider")
                .Default(false)
                .Help("This option enables interface that allows you to reduce\nthe rate of samples written to the stream buffer.");

            LoggingNxscopeAckframes = this.Config<bool>("LOGGING_NXSCOPE_ACKFRAMES")
                .Prompt("NxScope support for ACK frames")
                .Default(false)
                .Help("This option enables ACK frames for set requests");

            LoggingNxscopeUsertypes = this.Config<bool>("LOGGING_NXSCOPE_USERTYPES")
                .Prompt("NxScope support for user types")
                .Default(false)
                .Help("This option enables user-defined frames (see enum nxscope_hdr_id_e)");

            LoggingNxscopeCrichannels = this.Config<bool>("LOGGING_NXSCOPE_CRICHANNELS")
                .Prompt("NxScope support for critical channels")
                .Default(false)
                .Help("Enable the support for non-buffered critical channels");

            LoggingNxscopeDisablePutlock = this.Config<bool>("LOGGING_NXSCOPE_DISABLE_PUTLOCK")
                .Prompt("NxScope disable lock in channels put interfaces")
                .Default(false)
                .Help("This option disables lock in channels put interfaces.\nIn that case, the user is responsible for ensuring\nthread-safe operations with nxscope_lock/nxscope_unlock functions.");
        }
    }
}
