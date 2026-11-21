using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Adcscope;

internal sealed class AdcscopeMenu : Menu
{
    public enum AdcscopeDataType { Int16, Int32 }
    public Config<bool> SystemAdcscope { get; private set; } = null!;
    public Config<string> SystemAdcscopeProgname { get; private set; } = null!;
    public Config<int> SystemAdcscopePriority { get; private set; } = null!;
    public Config<int> SystemAdcscopeStacksize { get; private set; } = null!;
    public Config<string> SystemAdcscopeSerialPath { get; private set; } = null!;
    public Config<int> SystemAdcscopeSerialBaud { get; private set; } = null!;
    public Config<bool> SystemAdcscopeCdcacm { get; private set; } = null!;
    public Config<bool> SystemAdcscopeForceEnable { get; private set; } = null!;
    public Config<int> SystemAdcscopeStreambufLen { get; private set; } = null!;
    public Config<int> SystemAdcscopeRxbufLen { get; private set; } = null!;
    public Config<int> SystemAdcscopeRxPadding { get; private set; } = null!;
    public Config<int> SystemAdcscopeMainInterval { get; private set; } = null!;
    public Config<int> SystemAdcscopeFetchInterval { get; private set; } = null!;
    public Config<string> SystemAdcscopeAdcPath { get; private set; } = null!;
    public Config<int> SystemAdcscopeAdcbufLen { get; private set; } = null!;
    public Config<bool> SystemAdcscopeSwtrig { get; private set; } = null!;
    public Choice<AdcscopeDataType> SelectedAdcscopeDataType { get; private set; } = null!;

    internal AdcscopeMenu()
    {
        if (Symbols.Adc.Value && Symbols.LoggingNxscope.Value)
        {
            SystemAdcscope = this.Config<bool>("SYSTEM_ADCSCOPE", isMenu: true)
                .Prompt("NxScope ADC stream app")
                .Default(false);
        }

        if (SystemAdcscope.Value)
        {
            SystemAdcscopeProgname = this.Config<string>("SYSTEM_ADCSCOPE_PROGNAME")
                .Prompt("Program name")
                .Default("adcscope");

            SystemAdcscopePriority = this.Config<int>("SYSTEM_ADCSCOPE_PRIORITY")
                .Prompt("adcscope task priority")
                .Default(100);

            SystemAdcscopeStacksize = this.Config<int>("SYSTEM_ADCSCOPE_STACKSIZE")
                .Prompt("adcscope stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SystemAdcscopeSerialPath = this.Config<string>("SYSTEM_ADCSCOPE_SERIAL_PATH")
                .Prompt("adcscope serial device path")
                .Default("/dev/ttyUSB0");

            SystemAdcscopeSerialBaud = this.Config<int>("SYSTEM_ADCSCOPE_SERIAL_BAUD")
                .Prompt("adcscope serial baud")
                .Default(115200)
                .Help("Ignored if set to 0 (for example for RTT interface)");

            if (Symbols.Cdcacm.Value)
            {
                SystemAdcscopeCdcacm = this.Config<bool>("SYSTEM_ADCSCOPE_CDCACM")
                    .Prompt("adcscope CDCACM device support")
                    .Default(false);
            }

            SystemAdcscopeForceEnable = this.Config<bool>("SYSTEM_ADCSCOPE_FORCE_ENABLE")
                .Prompt("adcscope force enable")
                .Default(false);

            SystemAdcscopeStreambufLen = this.Config<int>("SYSTEM_ADCSCOPE_STREAMBUF_LEN")
                .Prompt("adcscope stream buffer length")
                .Default(512);

            SystemAdcscopeRxbufLen = this.Config<int>("SYSTEM_ADCSCOPE_RXBUF_LEN")
                .Prompt("adcscope RX buffer length")
                .Default(32);

            SystemAdcscopeRxPadding = this.Config<int>("SYSTEM_ADCSCOPE_RX_PADDING")
                .Prompt("adcscope RX padding")
                .Default(0)
                .Help("This value is returned by NxScope protocol to the client and can\nbe used to optimize RX transfers when the target supports DMA transfers.\nIn this case this value should be equal to the DMA RX buffer length.");

            SystemAdcscopeMainInterval = this.Config<int>("SYSTEM_ADCSCOPE_MAIN_INTERVAL")
                .Prompt("adcscope main interval (microseconds)")
                .Default(100000)
                .Help("This value is responsible for the frequency at which stream\nframes will be sent and incoming frames will be received.");

            SystemAdcscopeFetchInterval = this.Config<int>("SYSTEM_ADCSCOPE_FETCH_INTERVAL")
                .Prompt("adcscope fetch interval (microseconds)")
                .Default(1000)
                .Help("This value is responsible for the frequency at which the ADC\nsamples are read. If set to 0, then samples are read at maximum rate.");

            SystemAdcscopeAdcPath = this.Config<string>("SYSTEM_ADCSCOPE_ADC_PATH")
                .Prompt("adcscope ADC device path")
                .Default("/dev/adc0");

            SystemAdcscopeAdcbufLen = this.Config<int>("SYSTEM_ADCSCOPE_ADCBUF_LEN")
                .Prompt("adcscope buffer length")
                .Default(static () => Symbols.AdcFifosize.Raw)
                .Help("The number of samples in the buffer used to read from the ADC device.\nThis is the maximum number of samples that can be read from the ADC\ndevice during one read() operation.");

            SystemAdcscopeSwtrig = this.Config<bool>("SYSTEM_ADCSCOPE_SWTRIG")
                .Prompt("adcscope uses software trigger")
                .Default(false)
                .Help("When this option is set, all read() operations on the ADC device will\nbe preceded by an ioctl(ANIOC_TRIGGER) call.");

            SelectedAdcscopeDataType = this.Choice<AdcscopeDataType>(choice =>
            {
                choice.Prompt("adcscope data type");
                choice.Default(AdcscopeDataType.Int16);

                choice.Option(AdcscopeDataType.Int16, "SYSTEM_ADCSCOPE_INT16", "pack ADC data as int16_t")
                    .Help("NxScope send ADC samples as int16_t data.");

                choice.Option(AdcscopeDataType.Int32, "SYSTEM_ADCSCOPE_INT32", "pack ADC data as int32_t")
                    .Help("NxScope send ADC samples as int32_t data.");
            });
        }
    }
}
