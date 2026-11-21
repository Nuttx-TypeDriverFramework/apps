using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.I2schar;

internal sealed class I2scharMenu : Menu
{
    public Config<Tristate> ExamplesI2schar { get; private set; } = null!;
    public Config<string> ExamplesI2scharDevpath { get; private set; } = null!;
    public Config<bool> ExamplesI2scharTx { get; private set; } = null!;
    public Config<int> ExamplesI2scharTxbuffers { get; private set; } = null!;
    public Config<int> ExamplesI2scharTxstacksize { get; private set; } = null!;
    public Config<bool> ExamplesI2scharRx { get; private set; } = null!;
    public Config<int> ExamplesI2scharRxbuffers { get; private set; } = null!;
    public Config<int> ExamplesI2scharRxstacksize { get; private set; } = null!;
    public Config<int> ExamplesI2scharBufsize { get; private set; } = null!;
    public Config<bool> ExamplesI2scharDevinit { get; private set; } = null!;

    internal I2scharMenu()
    {
        if (Symbols.I2s.Value && Symbols.Audio.Value && Symbols.DriversAudio.Value && Symbols.AudioI2schar.Value)
        {
            ExamplesI2schar = this.Config<Tristate>("EXAMPLES_I2SCHAR")
                .Prompt("I2S character driver test")
                .Default(static () => false)
                .Help("Enable the I2S character driver test");
        }

        if (Symbols.ExamplesI2schar.Raw)
        {
            ExamplesI2scharDevpath = this.Config<string>("EXAMPLES_I2SCHAR_DEVPATH")
                .Prompt("I2S character device path")
                .Default("/dev/i2schar0")
                .Help("The default path to the I2S character device. Default: /dev/i2schar0");

            ExamplesI2scharTx = this.Config<bool>("EXAMPLES_I2SCHAR_TX")
                .Prompt("Use I2S transmitter")
                .Default(false)
                .Help("This should be set if the I2S device supports a transmitter.");

            if (ExamplesI2scharTx.Value)
            {
                ExamplesI2scharTxbuffers = this.Config<int>("EXAMPLES_I2SCHAR_TXBUFFERS")
                    .Prompt("Number of TX buffers")
                    .Default(4)
                    .Help("This is the default number of audio buffers to send before the TX\ntransfers terminate.  When both TX and RX transfers terminate, the\ntask exits (and, if an NSH builtin, the i2schar command returns).\nThis number can be changed from the NSH command line.");

                ExamplesI2scharTxstacksize = this.Config<int>("EXAMPLES_I2SCHAR_TXSTACKSIZE")
                    .Prompt("Transmitter thread stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                    .Help("This is the stack size to use when starting the transmitter thread.");
            }

            ExamplesI2scharRx = this.Config<bool>("EXAMPLES_I2SCHAR_RX")
                .Prompt("Use I2S receiver")
                .Default(false)
                .Help("This should be set if the I2S device supports a receiver.");

            if (ExamplesI2scharRx.Value)
            {
                ExamplesI2scharRxbuffers = this.Config<int>("EXAMPLES_I2SCHAR_RXBUFFERS")
                    .Prompt("Number of RX buffers")
                    .Default(4)
                    .Help("This is the default number of audio buffers to receive before the RX\ntransfers terminate.  When both TX and RX transfers terminate, the\ntask exits (and, if an NSH builtin, the i2schar command returns).\nThis number can be changed from the NSH command line.");

                ExamplesI2scharRxstacksize = this.Config<int>("EXAMPLES_I2SCHAR_RXSTACKSIZE")
                    .Prompt("Receiver thread stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                    .Help("This is the stack size to use when starting the receiver thread.");
            }

            ExamplesI2scharBufsize = this.Config<int>("EXAMPLES_I2SCHAR_BUFSIZE")
                .Prompt("Audio payload size")
                .Default(256)
                .Help("The size of the data payload in one audio buffer in bytes.  Applies\nto both TX and RX audio buffers.");

            if (Symbols.BuildFlat.Value)
            {
                ExamplesI2scharDevinit = this.Config<bool>("EXAMPLES_I2SCHAR_DEVINIT")
                    .Prompt("Architecture-specific device initialization")
                    .Default(false)
                    .Help("Define if architecture-specific I2S device initialize is available.\nIf defined, the platform specific code must provide a function\ni2schar_devinit() that will be called each time that this test\nexecutes.  Not available in the kernel build mode.");
            }
        }
    }
}
