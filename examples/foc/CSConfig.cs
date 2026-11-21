using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Foc;

internal sealed class FocMenu : Menu
{
    public enum FocModulationSelection { Svm3 }
    public enum FocCurrentControllerSelection { Pi }
    public enum FocMotorControllerType { Sensorless, Sensored }
    public enum FocSensoredSensorSelection { Qenco, Hall }
    public enum FocVelocityControllerSelection { Pi }
    public enum FocAngleObserverSelection { Smo, Nfo }
    public enum FocExampleVelocityObserverSelection { Div, Pll }
    public enum FocNxscopeWorkCaller { Main, Control, Thread }
    public Config<Tristate> ExamplesFoc { get; private set; } = null!;
    public Config<string> ExamplesFocDevpath { get; private set; } = null!;
    public Config<int> ExamplesFocFloatInst { get; private set; } = null!;
    public Config<int> ExamplesFocFixed16Inst { get; private set; } = null!;
    public Config<int> ExamplesFocControlPrio { get; private set; } = null!;
    public Config<int> ExamplesFocControlStacksize { get; private set; } = null!;
    public Config<int> ExamplesFocVerbose { get; private set; } = null!;
    public Config<bool> ExamplesFocPerf { get; private set; } = null!;
    public Config<bool> ExamplesFocControlCritsec { get; private set; } = null!;
    public Config<bool> ExamplesFocPerfLive { get; private set; } = null!;
    public Config<bool> ExamplesFocPerfExit { get; private set; } = null!;
    public Choice<FocModulationSelection> SelectedFocModulationSelection { get; private set; } = null!;
    public Choice<FocCurrentControllerSelection> SelectedFocCurrentControllerSelection { get; private set; } = null!;
    public Config<int> ExamplesFocPwmFreq { get; private set; } = null!;
    public Config<int> ExamplesFocNotifierFreq { get; private set; } = null!;
    public Config<int> ExamplesFocStatePrintFreq { get; private set; } = null!;
    public Config<bool> ExamplesFocStateUseModelPmsm { get; private set; } = null!;
    public Choice<FocMotorControllerType> SelectedFocMotorControllerType { get; private set; } = null!;
    public Config<bool> ExamplesFocRunDisable { get; private set; } = null!;
    public FocMotorPhyMenu MotorPhy { get; private set; } = null!;
    public Choice<FocSensoredSensorSelection> SelectedFocSensoredSensorSelection { get; private set; } = null!;
    public Config<int> ExamplesFocQencoPosmax { get; private set; } = null!;
    public Config<string> ExamplesFocQencoDevpath { get; private set; } = null!;
    public Config<string> ExamplesFocHallDevpath { get; private set; } = null!;
    public Config<bool> ExamplesFocHaveOpenloop { get; private set; } = null!;
    public Config<bool> ExamplesFocHaveTorq { get; private set; } = null!;
    public Config<int> ExamplesFocTorqMax { get; private set; } = null!;
    public Config<bool> ExamplesFocHaveVel { get; private set; } = null!;
    public Config<bool> ExamplesFocHavePos { get; private set; } = null!;
    public Config<bool> ExamplesFocVelobs { get; private set; } = null!;
    public Config<int> ExamplesFocVelctrlFreq { get; private set; } = null!;
    public Config<int> ExamplesFocVelnowFilter { get; private set; } = null!;
    public Config<int> ExamplesFocVelMax { get; private set; } = null!;
    public Choice<FocVelocityControllerSelection> SelectedFocVelocityControllerSelection { get; private set; } = null!;
    public Config<int> ExamplesFocVelctrlPiKp { get; private set; } = null!;
    public Config<int> ExamplesFocVelctrlPiKi { get; private set; } = null!;
    public Config<bool> ExamplesFocAngobs { get; private set; } = null!;
    public Choice<FocAngleObserverSelection> SelectedFocAngleObserverSelection { get; private set; } = null!;
    public Config<int> ExamplesFocAngobsHys { get; private set; } = null!;
    public Config<int> ExamplesFocAngobsThr { get; private set; } = null!;
    public Config<int> ExamplesFocAngobsMergeRatio { get; private set; } = null!;
    public Config<int> ExamplesFocAngobsSmoKslide { get; private set; } = null!;
    public Config<int> ExamplesFocAngobsSmoErrmax { get; private set; } = null!;
    public Config<int> ExamplesFocAngobsNfoGain { get; private set; } = null!;
    public Config<int> ExamplesFocAngobsNfoGainslow { get; private set; } = null!;
    public Config<bool> ExamplesFocVelobs2 { get; private set; } = null!;
    public Choice<FocExampleVelocityObserverSelection> SelectedFocExampleVelocityObserverSelection { get; private set; } = null!;
    public Config<int> ExamplesFocVelobsDivSamples { get; private set; } = null!;
    public Config<int> ExamplesFocVelobsDivFilter { get; private set; } = null!;
    public Config<int> ExamplesFocVelobsPllKp { get; private set; } = null!;
    public Config<int> ExamplesFocVelobsPllKi { get; private set; } = null!;
    public FocUserInputMenu UserInput { get; private set; } = null!;
    public FocControllerParametersMenu ControllerParameters { get; private set; } = null!;
    public Config<bool> ExamplesFocHaveRun { get; private set; } = null!;
    public Config<bool> ExamplesFocNxscope { get; private set; } = null!;
    public Config<bool> ExamplesFocNxscopeSerial { get; private set; } = null!;
    public Config<string> ExamplesFocNxscopeSerialPath { get; private set; } = null!;
    public Config<int> ExamplesFocNxscopeSerialBaud { get; private set; } = null!;
    public Config<int> ExamplesFocNxscopeStreambufLen { get; private set; } = null!;
    public Config<int> ExamplesFocNxscopeRxbufLen { get; private set; } = null!;
    public Config<int> ExamplesFocNxscopeRxpadding { get; private set; } = null!;
    public Config<int> ExamplesFocNxscopeChannels { get; private set; } = null!;
    public Config<int> ExamplesFocNxscopePrescaler { get; private set; } = null!;
    public Config<Hex> ExamplesFocNxscopeCfg { get; private set; } = null!;
    public Config<bool> ExamplesFocNxscopeStart { get; private set; } = null!;
    public Choice<FocNxscopeWorkCaller> SelectedFocNxscopeWorkCaller { get; private set; } = null!;
    public Config<int> ExamplesFocNxscopeWorkPrescaler { get; private set; } = null!;
    public Config<int> ExamplesFocNxscopePrio { get; private set; } = null!;
    public Config<int> ExamplesFocNxscopeStacksize { get; private set; } = null!;

    internal FocMenu()
    {
        if (Symbols.MotorFoc.Value)
        {
            if (Symbols.IndustryFoc.Value)
            {
                ExamplesFoc = this.Config<Tristate>("EXAMPLES_FOC", isMenu: true)
                    .Prompt("FOC motor controller example")
                    .Help("Enable the FOC motor controller example.\nAt the moment, this example implements a simple open-loop velocity controller.");
            }
        }

        if (Symbols.ExamplesFoc.Raw)
        {
            ExamplesFocDevpath = this.Config<string>("EXAMPLES_FOC_DEVPATH")
                .Prompt("FOC device path prefix")
                .Default("/dev/foc")
                .Help("The default path to the FOC device without the device minor number.\nDefault: /dev/foc");

            if (Symbols.IndustryFocFloat.Value)
            {
                ExamplesFocFloatInst = this.Config<int>("EXAMPLES_FOC_FLOAT_INST")
                    .Prompt("FOC float instances")
                    .Default(0);
            }

            if (Symbols.IndustryFocFixed16.Value)
            {
                ExamplesFocFixed16Inst = this.Config<int>("EXAMPLES_FOC_FIXED16_INST")
                    .Prompt("FOC fixed16 instances")
                    .Default(0);
            }

            ExamplesFocControlPrio = this.Config<int>("EXAMPLES_FOC_CONTROL_PRIO")
                .Prompt("FOC control thread priority")
                .Default(255);

            ExamplesFocControlStacksize = this.Config<int>("EXAMPLES_FOC_CONTROL_STACKSIZE")
                .Prompt("FOC control thread stack size")
                .Default(4096);

            ExamplesFocVerbose = this.Config<int>("EXAMPLES_FOC_VERBOSE")
                .Prompt("Enable verbose print for app")
                .Default(1)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("2"));

            ExamplesFocPerf = this.Config<bool>("EXAMPLES_FOC_PERF")
                .Prompt("Enable performance meassurements")
                .Default(false);

            if (Symbols.BuildFlat.Value)
            {
                ExamplesFocControlCritsec = this.Config<bool>("EXAMPLES_FOC_CONTROL_CRITSEC")
                    .Prompt("Protect controller thread with critical section")
                    .Default(true)
                    .Help("Protect controller thread with critical section.\n\nIf the controller frequency is high, system timer interrupts will\neventually interrupt the controller function, thereby increasing the\nexecution time. This may lead to skipping the control cycle, which\nnegatively affects the control algorithm.\n\nWith this option enabled, interrupts are disabled for the duration\nof the controller function execution.\n\nThis option uses the kernel internal API directly, which means\nit won't work outside of FLAT build.");
            }

            if (ExamplesFocPerf.Value)
            {
                ExamplesFocPerfLive = this.Config<bool>("EXAMPLES_FOC_PERF_LIVE")
                    .Prompt("Print FOC perf results on each max value change")
                    .Default(false)
                    .Help("With this option perf results are printed every time the maximum value\nchanges. The disadvantage of this method is that printing can directly\naffect the pref result but it gives results in real time.");

                ExamplesFocPerfExit = this.Config<bool>("EXAMPLES_FOC_PERF_EXIT")
                    .Prompt("Print FOC perf results on thread exit")
                    .Default(true)
                    .Help("With this option perf results are printed on control thread exit.");
            }

            SelectedFocModulationSelection = this.Choice<FocModulationSelection>(choice =>
            {
                choice.Prompt("FOC modulation selection");
                choice.Default(FocModulationSelection.Svm3);

                choice.Option(FocModulationSelection.Svm3, "EXAMPLES_FOC_MODULATION_SVM3", "FOC use SVM3");
                if (choice.Is(FocModulationSelection.Svm3))
                {
                    Symbols.IndustryFocModulationSvm3.Value = true;
                }
            });

            SelectedFocCurrentControllerSelection = this.Choice<FocCurrentControllerSelection>(choice =>
            {
                choice.Prompt("FOC current controller selection");
                choice.Default(FocCurrentControllerSelection.Pi);

                choice.Option(FocCurrentControllerSelection.Pi, "EXAMPLES_FOC_CONTROL_PI", "FOC use PI current controller");
                if (choice.Is(FocCurrentControllerSelection.Pi))
                {
                    Symbols.IndustryFocControlPi.Value = true;
                }
            });

            ExamplesFocPwmFreq = this.Config<int>("EXAMPLES_FOC_PWM_FREQ")
                .Prompt("FOC PWM frequency")
                .Default(10000)
                .Help("Select the FOC PWM switching frequency");

            ExamplesFocNotifierFreq = this.Config<int>("EXAMPLES_FOC_NOTIFIER_FREQ")
                .Prompt("FOC notifier frequency")
                .Default(static () => Symbols.ExamplesFocPwmFreq.Raw)
                .Help("Select the FOC notifier frequency");

            if (Symbols.IndustryFocHandlerPrint.Value)
            {
                ExamplesFocStatePrintFreq = this.Config<int>("EXAMPLES_FOC_STATE_PRINT_FREQ")
                    .Prompt("FOC example data printer frequency")
                    .Default(0)
                    .Help("Set 0 to disable FOC data print");
            }

            if (Symbols.IndustryFocModelPmsm.Value)
            {
                ExamplesFocStateUseModelPmsm = this.Config<bool>("EXAMPLES_FOC_STATE_USE_MODEL_PMSM")
                    .Prompt("FOC uses PMSM model")
                    .Default(false)
                    .Help("Use PMSM model instead of real hardware");
            }

            SelectedFocMotorControllerType = this.Choice<FocMotorControllerType>(choice =>
            {
                choice.Prompt("FOC motor controller type");
                choice.Default(FocMotorControllerType.Sensorless);

                choice.Option(FocMotorControllerType.Sensorless, "EXAMPLES_FOC_SENSORLESS", "FOC example sensorless motor controller")
                    .Help("Use sensorless controller, no angle sensor required.");
                if (choice.Is(FocMotorControllerType.Sensorless))
                {
                    Symbols.ExamplesFocAngobs.Value = true;
                }

                choice.Option(FocMotorControllerType.Sensored, "EXAMPLES_FOC_SENSORED", "FOC example sensored motor controller")
                    .Help("Use sensored controller, angle sensor for motor required.");
                if (choice.Is(FocMotorControllerType.Sensored))
                {
                    Symbols.ExamplesFocHaveAlign.Value = true;
                }
            });

            ExamplesFocRunDisable = this.Config<bool>("EXAMPLES_FOC_RUN_DISABLE")
                .Prompt("FOC Disable motor controller")
                .Help("Disable motor controller logic. Requested dq is always [0, 0].\nUseful for testing and benchmarking.");

            MotorPhy = this.Add(new FocMotorPhyMenu());

            if (SelectedFocMotorControllerType.Is(FocMotorControllerType.Sensored))
            {
                SelectedFocSensoredSensorSelection = this.Choice<FocSensoredSensorSelection>(choice =>
                {
                    choice.Prompt("FOC sensored sensor selection");

                    choice.Option(FocSensoredSensorSelection.Qenco, "EXAMPLES_FOC_HAVE_QENCO", "FOC example have qencoder");
                    if (choice.Is(FocSensoredSensorSelection.Qenco))
                    {
                        Symbols.IndustryFocAngleQenco.Value = true;
                    }

                    choice.Option(FocSensoredSensorSelection.Hall, "EXAMPLES_FOC_HAVE_HALL", "FOC example Hall sensor support");
                    if (choice.Is(FocSensoredSensorSelection.Hall))
                    {
                        Symbols.IndustryFocAngleHall.Value = true;
                    }
                });

                if (SelectedFocSensoredSensorSelection.Is(FocSensoredSensorSelection.Qenco))
                {
                    ExamplesFocQencoPosmax = this.Config<int>("EXAMPLES_FOC_QENCO_POSMAX")
                        .Prompt("FOC example qencoder maximum position")
                        .Default(0);

                    ExamplesFocQencoDevpath = this.Config<string>("EXAMPLES_FOC_QENCO_DEVPATH")
                        .Prompt("FOC example qencoder path prefix")
                        .Default("/dev/qe")
                        .Help("The default path to the qenco device without the device minor number.\nDefault: /dev/qe");
                }

                if (SelectedFocSensoredSensorSelection.Is(FocSensoredSensorSelection.Hall))
                {
                    ExamplesFocHallDevpath = this.Config<string>("EXAMPLES_FOC_HALL_DEVPATH")
                        .Prompt("FOC example Hall sensor path prefix")
                        .Default("/dev/hall")
                        .Help("The default path to the Hall device without the device minor number.\nDefault: /dev/hall");
                }
            }

            ExamplesFocHaveOpenloop = this.Config<bool>("EXAMPLES_FOC_HAVE_OPENLOOP")
                .Prompt("FOC example have open-loop controller")
                .Default(() => SelectedFocMotorControllerType.Is(FocMotorControllerType.Sensorless));
            if (Symbols.ExamplesFocHaveOpenloop.Value)
            {
                Symbols.IndustryFocAngleOpenloop.Value = true;
                Symbols.ExamplesFocHaveAlign.Value = true;
            }

            ExamplesFocHaveTorq = this.Config<bool>("EXAMPLES_FOC_HAVE_TORQ")
                .Prompt("FOC example torque controller support")
                .Default(false);

            if (ExamplesFocHaveTorq.Value)
            {
                ExamplesFocTorqMax = this.Config<int>("EXAMPLES_FOC_TORQ_MAX")
                    .Prompt("FOC example torque maximum (x1000)")
                    .Default(1000)
                    .Help("The unit is mini-ampere (1/1000 ampere) for current mode.\nThe unit is mini-volt (1/1000 voltage) for voltage mode.");
            }

            ExamplesFocHaveVel = this.Config<bool>("EXAMPLES_FOC_HAVE_VEL")
                .Prompt("FOC example velocity controller support")
                .Default(() => SelectedFocMotorControllerType.Is(FocMotorControllerType.Sensorless));
            if (Symbols.ExamplesFocHaveVel.Value)
            {
                Symbols.ExamplesFocHaveTorq.Value = true;
            }

            ExamplesFocHavePos = this.Config<bool>("EXAMPLES_FOC_HAVE_POS")
                .Prompt("FOC example position controller support")
                .Default(false);
            if (Symbols.ExamplesFocHavePos.Value)
            {
                Symbols.ExamplesFocHaveVel.Value = true;
            }

            ExamplesFocVelobs = this.Config<bool>("EXAMPLES_FOC_VELOBS")
                .Prompt("FOC example velocity observer support")
                .Default(false);

            if (ExamplesFocHaveVel.Value)
            {
                ExamplesFocVelctrlFreq = this.Config<int>("EXAMPLES_FOC_VELCTRL_FREQ")
                    .Prompt("FOC example velocity controller frequency")
                    .Default(1000);

                ExamplesFocVelnowFilter = this.Config<int>("EXAMPLES_FOC_VELNOW_FILTER")
                    .Prompt("FOC example velocity controller (x1000)")
                    .Default(990);

                ExamplesFocVelMax = this.Config<int>("EXAMPLES_FOC_VEL_MAX")
                    .Prompt("FOC example velocity maximum (x1)")
                    .Default(1000)
                    .Help("The unit is rad/s");

                SelectedFocVelocityControllerSelection = this.Choice<FocVelocityControllerSelection>(choice =>
                {
                    choice.Prompt("FOC velocity controller selection");
                    choice.Default(FocVelocityControllerSelection.Pi);

                    choice.Option(FocVelocityControllerSelection.Pi, "EXAMPLES_FOC_VELCTRL_PI", "FOC velocity PI controller");
                });

                if (SelectedFocVelocityControllerSelection.Is(FocVelocityControllerSelection.Pi))
                {
                    ExamplesFocVelctrlPiKp = this.Config<int>("EXAMPLES_FOC_VELCTRL_PI_KP")
                        .Prompt("FOC velocity PI Kp (1000000x)")
                        .Default(0)
                        .Help("The Kp coefficient used in controller is:\nKp = EXAMPLES_FOC_VELCTRL_PI_KP/1000000");

                    ExamplesFocVelctrlPiKi = this.Config<int>("EXAMPLES_FOC_VELCTRL_PI_KI")
                        .Prompt("FOC velocity PI Ki (1000000x)")
                        .Default(0)
                        .Help("The Ki coefficient used in controller is:\nKi = EXAMPLES_FOC_VELCTRL_PI_KI/1000000");
                }
            }

            ExamplesFocAngobs = this.Config<bool>("EXAMPLES_FOC_ANGOBS")
                .Prompt("FOC example phase angle observer support")
                .Default(false);

            if (ExamplesFocAngobs.Value)
            {
                SelectedFocAngleObserverSelection = this.Choice<FocAngleObserverSelection>(choice =>
                {
                    choice.Prompt("FOC angle observer selection");
                    choice.Default(FocAngleObserverSelection.Nfo);

                    choice.Option(FocAngleObserverSelection.Smo, "EXAMPLES_FOC_ANGOBS_SMO", "FOC angle SMO observer");
                    if (choice.Is(FocAngleObserverSelection.Smo))
                    {
                        Symbols.IndustryFocAngleOsmo.Value = true;
                    }

                    choice.Option(FocAngleObserverSelection.Nfo, "EXAMPLES_FOC_ANGOBS_NFO", "FOC angle NFO observer");
                    if (choice.Is(FocAngleObserverSelection.Nfo))
                    {
                        Symbols.IndustryFocAngleOnfo.Value = true;
                    }
                });
            }

            if (ExamplesFocAngobs.Value)
            {
                ExamplesFocAngobsHys = this.Config<int>("EXAMPLES_FOC_ANGOBS_HYS")
                    .Prompt("FOC angle observer hysteresis [x1]")
                    .Default(0)
                    .Help("Hysteresis added to the observer to open-loop transition.");

                ExamplesFocAngobsThr = this.Config<int>("EXAMPLES_FOC_ANGOBS_THR")
                    .Prompt("FOC angle observer velocity threshold [x1]")
                    .Default(0)
                    .Help("Once the motor reaches this speed, we switch from the open-loop angle\nto the observer angle.");

                ExamplesFocAngobsMergeRatio = this.Config<int>("EXAMPLES_FOC_ANGOBS_MERGE_RATIO")
                    .Prompt("FOC angle observer merge ratio")
                    .Default(50)
                    .Range(static () => RuleValue.From("0"), static () => RuleValue.From("50"))
                    .Help("This parameter determines how quickly we make the transition from the\nopen-loop angle to the observer angle after reaching the observer threshold\nvelocity. The smaler the value, the smoother the transition.\nIf set to 0 - smooth transition is disabled.");
            }

            if (SelectedFocAngleObserverSelection.Is(FocAngleObserverSelection.Smo))
            {
                ExamplesFocAngobsSmoKslide = this.Config<int>("EXAMPLES_FOC_ANGOBS_SMO_KSLIDE")
                    .Prompt("FOC angle SMO observer Kslide (x1000)")
                    .Default(0)
                    .Help("The Kslide coefficient used in observer is:\nKslide = EXAMPLES_FOC_ANGOBS_SMO_KSLIDE/1000");

                ExamplesFocAngobsSmoErrmax = this.Config<int>("EXAMPLES_FOC_ANGOBS_SMO_ERRMAX")
                    .Prompt("FOC angle SMO observer err_max (x1000)")
                    .Default(0)
                    .Help("The err_max coefficient used in observer is:\nerr_max = EXAMPLES_FOC_ANGOBS_SMO_ERRMAX/1000");
            }

            if (SelectedFocAngleObserverSelection.Is(FocAngleObserverSelection.Nfo))
            {
                ExamplesFocAngobsNfoGain = this.Config<int>("EXAMPLES_FOC_ANGOBS_NFO_GAIN")
                    .Prompt("FOC angle NFO observer gain (x1)")
                    .Default(0)
                    .Help("The gain coefficient used in observer at maximum duty cycle.");

                ExamplesFocAngobsNfoGainslow = this.Config<int>("EXAMPLES_FOC_ANGOBS_NFO_GAINSLOW")
                    .Prompt("FOC angle NFO observer gain slow (x1)")
                    .Default(0)
                    .Help("The gain coefficient used in observer at minimum duty cycle.");
            }

            ExamplesFocVelobs2 = this.Config<bool>("EXAMPLES_FOC_VELOBS")
                .Prompt("FOC example velocity observer support")
                .Default(false);

            if (Symbols.ExamplesFocVelobs.Value)
            {
                SelectedFocExampleVelocityObserverSelection = this.Choice<FocExampleVelocityObserverSelection>(choice =>
                {
                    choice.Prompt("FOC example velocity observer selection");
                    choice.Default(FocExampleVelocityObserverSelection.Div);

                    choice.Option(FocExampleVelocityObserverSelection.Div, "EXAMPLES_FOC_VELOBS_DIV", "FOC velocity DIV observer");
                    if (choice.Is(FocExampleVelocityObserverSelection.Div))
                    {
                        Symbols.IndustryFocVelocityOdiv.Value = true;
                    }

                    choice.Option(FocExampleVelocityObserverSelection.Pll, "EXAMPLES_FOC_VELOBS_PLL", "FOC velocity PLL observer");
                    if (choice.Is(FocExampleVelocityObserverSelection.Pll))
                    {
                        Symbols.IndustryFocVelocityOpll.Value = true;
                    }
                });

                if (SelectedFocExampleVelocityObserverSelection.Is(FocExampleVelocityObserverSelection.Div))
                {
                    ExamplesFocVelobsDivSamples = this.Config<int>("EXAMPLES_FOC_VELOBS_DIV_SAMPLES")
                        .Prompt("FOC velocity DIV observer samples")
                        .Default(10);

                    ExamplesFocVelobsDivFilter = this.Config<int>("EXAMPLES_FOC_VELOBS_DIV_FILTER")
                        .Prompt("FOC velocity DIV observer filter (x1000)")
                        .Default(990);
                }

                if (SelectedFocExampleVelocityObserverSelection.Is(FocExampleVelocityObserverSelection.Pll))
                {
                    ExamplesFocVelobsPllKp = this.Config<int>("EXAMPLES_FOC_VELOBS_PLL_KP")
                        .Prompt("FOC velocity PLL observer Kp (x1)")
                        .Default(0);

                    ExamplesFocVelobsPllKi = this.Config<int>("EXAMPLES_FOC_VELOBS_PLL_KI")
                        .Prompt("FOC velocity PLL observer Ki (x1)")
                        .Default(0);
                }
            }

            UserInput = this.Add(new FocUserInputMenu());

            ControllerParameters = this.Add(new FocControllerParametersMenu());

            ExamplesFocHaveRun = this.Config<bool>("EXAMPLES_FOC_HAVE_RUN")
                .Default(() => !ExamplesFocRunDisable.Value);

            if (Symbols.LoggingNxscope.Value)
            {
                ExamplesFocNxscope = this.Config<bool>("EXAMPLES_FOC_NXSCOPE")
                    .Prompt("FOC nxscope support")
                    .Default(false)
                    .Help("This option enables a controller real-time data capture with\nthe NxScope library.");
                if (Symbols.ExamplesFocNxscope.Value)
                {
                    Symbols.LoggingNxscopeDisablePutlock.Value = true;
                }
            }

            if (ExamplesFocNxscope.Value)
            {
                ExamplesFocNxscopeSerial = this.Config<bool>("EXAMPLES_FOC_NXSCOPE_SERIAL")
                    .Prompt("FOC nxscope on serial port")
                    .Default(true);
                if (Symbols.ExamplesFocNxscopeSerial.Value)
                {
                    Symbols.LoggingNxscopeIntfSerial.Value = true;
                }

                if (ExamplesFocNxscopeSerial.Value)
                {
                    ExamplesFocNxscopeSerialPath = this.Config<string>("EXAMPLES_FOC_NXSCOPE_SERIAL_PATH")
                        .Prompt("FOC nxscope serial path")
                        .Default("/dev/ttyS0");

                    ExamplesFocNxscopeSerialBaud = this.Config<int>("EXAMPLES_FOC_NXSCOPE_SERIAL_BAUD")
                        .Prompt("FOC nxscope serial baud")
                        .Default(115200);
                }

                ExamplesFocNxscopeStreambufLen = this.Config<int>("EXAMPLES_FOC_NXSCOPE_STREAMBUF_LEN")
                    .Prompt("FOC nxscope stream buffer length")
                    .Default(512);

                ExamplesFocNxscopeRxbufLen = this.Config<int>("EXAMPLES_FOC_NXSCOPE_RXBUF_LEN")
                    .Prompt("FOC nxscope RX buffer length")
                    .Default(64);

                ExamplesFocNxscopeRxpadding = this.Config<int>("EXAMPLES_FOC_NXSCOPE_RXPADDING")
                    .Prompt("FOC nxscope RX padding")
                    .Default(0);

                ExamplesFocNxscopeChannels = this.Config<int>("EXAMPLES_FOC_NXSCOPE_CHANNELS")
                    .Prompt("FOC nxscope channels")
                    .Default(0);

                ExamplesFocNxscopePrescaler = this.Config<int>("EXAMPLES_FOC_NXSCOPE_PRESCALER")
                    .Prompt("FOC nxscope prescaler")
                    .Default(1)
                    .Help("This option allows you to reduce the frequency of adding samples to\nthe NxScope buffer.");

                ExamplesFocNxscopeCfg = this.Config<Hex>("EXAMPLES_FOC_NXSCOPE_CFG")
                    .Prompt("FOC nxscope configuration")
                    .Default(static () => RuleValue.From("0x00000000"))
                    .Help("Each bit defines the controller state variable that can be captured.\nLook at foc_nxscope.h for bits definitions.");

                ExamplesFocNxscopeStart = this.Config<bool>("EXAMPLES_FOC_NXSCOPE_START")
                    .Prompt("FOC nxscope start frame sync")
                    .Default(false)
                    .Help("If this option is set, the controller will be waiting for the start\nframe from a NxScope master device. This allows us to capture\ncontroller data from the very beginning of its operation.");

                SelectedFocNxscopeWorkCaller = this.Choice<FocNxscopeWorkCaller>(choice =>
                {
                    choice.Prompt("FOC nxscope work caller");
                    choice.Default(FocNxscopeWorkCaller.Main);

                    choice.Option(FocNxscopeWorkCaller.Main, "EXAMPLES_FOC_NXSCOPE_MAIN", "FOC nxscope uses foc_main()")
                        .Help("Use foc_main() for NxScope communication.");

                    choice.Option(FocNxscopeWorkCaller.Control, "EXAMPLES_FOC_NXSCOPE_CONTROL", "FOC nxscope uses control thread")
                        .Help("Use control thread for NxScope communication.\nWith this option enabled you should limit the number of nxscope channels.\nOtherwise, handling incoming nxscope data may significantly delay the control\nloop, and consequently, the control cycle may be missed.");

                    choice.Option(FocNxscopeWorkCaller.Thread, "EXAMPLES_FOC_NXSCOPE_THREAD", "FOC nxscope uses separate thread")
                        .Help("Use a separate thread for NxScope communication.");
                });

                if (SelectedFocNxscopeWorkCaller.Is(FocNxscopeWorkCaller.Control))
                {
                    ExamplesFocNxscopeWorkPrescaler = this.Config<int>("EXAMPLES_FOC_NXSCOPE_WORK_PRESCALER")
                        .Prompt("FOC nxscope work prescaler")
                        .Default(10)
                        .Help("This option allows you to reduce the frequency of calling nxscope worker.");
                }

                if (SelectedFocNxscopeWorkCaller.Is(FocNxscopeWorkCaller.Thread))
                {
                    ExamplesFocNxscopePrio = this.Config<int>("EXAMPLES_FOC_NXSCOPE_PRIO")
                        .Prompt("FOC nxscope thread priority")
                        .Default(100);

                    ExamplesFocNxscopeStacksize = this.Config<int>("EXAMPLES_FOC_NXSCOPE_STACKSIZE")
                        .Prompt("FOC nxscope thread stack size")
                        .Default(2048);
                }
            }
        }
    }
}

internal sealed class FocMotorPhyMenu : Menu
{
    public Config<int> ExamplesFocMotorPoles { get; private set; } = null!;
    public Config<int> ExamplesFocMotorRes { get; private set; } = null!;
    public Config<int> ExamplesFocMotorInd { get; private set; } = null!;
    public Config<int> ExamplesFocMotorFluxlink { get; private set; } = null!;

    internal FocMotorPhyMenu() : base("Motor phy")
    {
        ExamplesFocMotorPoles = this.Config<int>("EXAMPLES_FOC_MOTOR_POLES")
            .Prompt("FOC example motor poles pairs")
            .Default(0);

        ExamplesFocMotorRes = this.Config<int>("EXAMPLES_FOC_MOTOR_RES")
            .Prompt("FOC example motor phase resistance (x1000000)")
            .Default(0)
            .Help("The unit is micro-ohm (1/1000000 ohm).");

        ExamplesFocMotorInd = this.Config<int>("EXAMPLES_FOC_MOTOR_IND")
            .Prompt("FOC example motor phase inductance (x1000000)")
            .Default(0)
            .Help("The unit is micro micro-henry (1/1000000 henry).");

        ExamplesFocMotorFluxlink = this.Config<int>("EXAMPLES_FOC_MOTOR_FLUXLINK")
            .Prompt("FOC example motor flux linkage (x1000000)")
            .Default(0)
            .Help("The unit is micro-Vs (1/1000000 Vs).\nFlux linkage can be obtained from the formula:\nlambda_pm = (1 / sqrt(3)) * (60 / 2*PI) * (Ke / P) [Vs]\nwhere:\nKe - motor voltage constant Ke [V/rpm]\nP - motor pole pairs");
    }
}

internal sealed class FocUserInputMenu : Menu
{
    public enum FocVbusSource { Const, Adc }
    public enum FocSetpointSource { Const, Adc, Char }
    public Config<bool> ExamplesFocHaveAdc { get; private set; } = null!;
    public Choice<FocVbusSource> SelectedFocVbusSource { get; private set; } = null!;
    public Config<int> ExamplesFocVbusConstValue { get; private set; } = null!;
    public Config<string> ExamplesFocAdcDevpath { get; private set; } = null!;
    public Config<int> ExamplesFocAdcVref { get; private set; } = null!;
    public Config<int> ExamplesFocAdcMax { get; private set; } = null!;
    public Config<int> ExamplesFocVbusScale { get; private set; } = null!;
    public Choice<FocSetpointSource> SelectedFocSetpointSource { get; private set; } = null!;
    public Config<bool> ExamplesFocHaveSetpointVar { get; private set; } = null!;
    public Config<int> ExamplesFocSetpointConstValue { get; private set; } = null!;
    public Config<int> ExamplesFocSetpointMax { get; private set; } = null!;
    public Config<int> ExamplesFocTimeDefault { get; private set; } = null!;
    public Config<int> ExamplesFocStateInit { get; private set; } = null!;
    public Config<bool> ExamplesFocHaveButton { get; private set; } = null!;
    public Config<string> ExamplesFocButtonDevpath { get; private set; } = null!;
    public Config<bool> ExamplesFocHaveCharctrl { get; private set; } = null!;
    public Config<int> ExamplesFocCharSetpointStep { get; private set; } = null!;

    internal FocUserInputMenu() : base("FOC user input")
    {
        ExamplesFocHaveAdc = this.Config<bool>("EXAMPLES_FOC_HAVE_ADC")
            .Default(false);

        SelectedFocVbusSource = this.Choice<FocVbusSource>(choice =>
        {
            choice.Prompt("FOC VBUS source");
            choice.Default(FocVbusSource.Const);

            choice.Option(FocVbusSource.Const, "EXAMPLES_FOC_VBUS_CONST", "Use hardcoded constant VBUS value");

            if (Symbols.Adc.Value)
            {
                choice.Option(FocVbusSource.Adc, "EXAMPLES_FOC_VBUS_ADC", "Use VBUS provided by ADC interface");
                if (choice.Is(FocVbusSource.Adc))
                {
                    Symbols.ExamplesFocHaveAdc.Value = true;
                }
            }
        });

        if (SelectedFocVbusSource.Is(FocVbusSource.Const))
        {
            ExamplesFocVbusConstValue = this.Config<int>("EXAMPLES_FOC_VBUS_CONST_VALUE")
                .Prompt("FOC VBUS constant value")
                .Default(12000);
        }

        if (ExamplesFocHaveAdc.Value)
        {
            ExamplesFocAdcDevpath = this.Config<string>("EXAMPLES_FOC_ADC_DEVPATH")
                .Prompt("FOC ADC interface path")
                .Default("/dev/adc0");

            ExamplesFocAdcVref = this.Config<int>("EXAMPLES_FOC_ADC_VREF")
                .Prompt("FOC ADC reference voltage [x1000]")
                .Default(0);

            ExamplesFocAdcMax = this.Config<int>("EXAMPLES_FOC_ADC_MAX")
                .Prompt("FOC ADC aux maximum sample value")
                .Default(0);
        }

        if (SelectedFocVbusSource.Is(FocVbusSource.Adc))
        {
            ExamplesFocVbusScale = this.Config<int>("EXAMPLES_FOC_VBUS_SCALE")
                .Prompt("FOC VBUS SCALE scale [x1000]")
                .Default(0);
        }

        SelectedFocSetpointSource = this.Choice<FocSetpointSource>(choice =>
        {
            choice.Prompt("FOC setpoint source");
            choice.Default(FocSetpointSource.Const);

            choice.Option(FocSetpointSource.Const, "EXAMPLES_FOC_SETPOINT_CONST", "Use hardcoded constant setpiont value");

            if (Symbols.Adc.Value)
            {
                choice.Option(FocSetpointSource.Adc, "EXAMPLES_FOC_SETPOINT_ADC", "Use ADC to control setpoint");
                if (choice.Is(FocSetpointSource.Adc))
                {
                    Symbols.ExamplesFocHaveAdc.Value = true;
                    Symbols.ExamplesFocHaveSetpointVar.Value = true;
                }
            }

            choice.Option(FocSetpointSource.Char, "EXAMPLES_FOC_SETPOINT_CHAR", "Use character interface to control setpoint");
            if (choice.Is(FocSetpointSource.Char))
            {
                Symbols.ExamplesFocHaveCharctrl.Value = true;
                Symbols.ExamplesFocHaveSetpointVar.Value = true;
            }
        });

        ExamplesFocHaveSetpointVar = this.Config<bool>("EXAMPLES_FOC_HAVE_SETPOINT_VAR")
            .Default(false);

        if (SelectedFocSetpointSource.Is(FocSetpointSource.Const))
        {
            ExamplesFocSetpointConstValue = this.Config<int>("EXAMPLES_FOC_SETPOINT_CONST_VALUE")
                .Prompt("FOC hardoced setpoint value")
                .Default(0);
        }

        if (ExamplesFocHaveSetpointVar.Value)
        {
            ExamplesFocSetpointMax = this.Config<int>("EXAMPLES_FOC_SETPOINT_MAX")
                .Prompt("FOC maximum setpoint [x1000]")
                .Default(0);
        }

        ExamplesFocTimeDefault = this.Config<int>("EXAMPLES_FOC_TIME_DEFAULT")
            .Prompt("FOC run time default (sec)")
            .Default(10);

        ExamplesFocStateInit = this.Config<int>("EXAMPLES_FOC_STATE_INIT")
            .Prompt("FOC motor controller state init")
            .Default(1)
            .Range(static () => RuleValue.From("1"), static () => RuleValue.From("4"))
            .Help("1 - motor FREE (no current)\n2 - motor STOP (active break)\n3 - motor moves in CW direction\n4 - motor moves in CCW direction");

        ExamplesFocHaveButton = this.Config<bool>("EXAMPLES_FOC_HAVE_BUTTON")
            .Prompt("FOC button support")
            .Default(false)
            .Help("The button is used to change the motor controller state");

        if (ExamplesFocHaveButton.Value)
        {
            if (Symbols.InputButtons.Value)
            {
                ExamplesFocButtonDevpath = this.Config<string>("EXAMPLES_FOC_BUTTON_DEVPATH")
                    .Prompt("FOC button device path")
                    .Default("/dev/buttons");
            }
        }

        ExamplesFocHaveCharctrl = this.Config<bool>("EXAMPLES_FOC_HAVE_CHARCTRL")
            .Prompt("FOC character control interface support")
            .Default(false)
            .Help("Use simple character commands to interact with the app");

        if (ExamplesFocHaveCharctrl.Value)
        {
            ExamplesFocCharSetpointStep = this.Config<int>("EXAMPLES_FOC_CHAR_SETPOINT_STEP")
                .Prompt("FOC character control setpoint step [x1000]")
                .Default(0);
        }
    }
}

internal sealed class FocControllerParametersMenu : Menu
{
    public Config<int> ExamplesFocFmode { get; private set; } = null!;
    public Config<int> ExamplesFocMmode { get; private set; } = null!;
    public Config<int> ExamplesFocStopCurrent { get; private set; } = null!;
    public Config<int> ExamplesFocOpenloopQ { get; private set; } = null!;
    public Config<bool> ExamplesFocFeedforward { get; private set; } = null!;
    public Config<int> ExamplesFocIdqKp { get; private set; } = null!;
    public Config<int> ExamplesFocIdqKi { get; private set; } = null!;
    public Config<int> ExamplesFocRampThr { get; private set; } = null!;
    public Config<int> ExamplesFocRampAcc { get; private set; } = null!;
    public Config<int> ExamplesFocRampDec { get; private set; } = null!;
    public Config<bool> ExamplesFocHaveAlign { get; private set; } = null!;
    public Config<int> ExamplesFocAlignVolt { get; private set; } = null!;
    public Config<int> ExamplesFocAlignSec { get; private set; } = null!;
    public Config<bool> ExamplesFocHaveIdent { get; private set; } = null!;
    public Config<int> ExamplesFocIdentResCurrent { get; private set; } = null!;
    public Config<int> ExamplesFocIdentResKi { get; private set; } = null!;
    public Config<int> ExamplesFocIdentIndVoltage { get; private set; } = null!;
    public Config<int> ExamplesFocIdentResSec { get; private set; } = null!;
    public Config<int> ExamplesFocIdentIndSec { get; private set; } = null!;
    public Config<int> ExamplesFocIdentIdle { get; private set; } = null!;

    internal FocControllerParametersMenu() : base("FOC controller parameters")
    {
        ExamplesFocFmode = this.Config<int>("EXAMPLES_FOC_FMODE")
            .Prompt("FOC control mode")
            .Default(2)
            .Range(static () => RuleValue.From("1"), static () => RuleValue.From("3"))
            .Help("1 - IDLE mode\n2 - voltage mode (default)\n3 - current mode");

        ExamplesFocMmode = this.Config<int>("EXAMPLES_FOC_MMODE")
            .Prompt("Motor control mode")
            .Default(2)
            .Range(static () => RuleValue.From("1"), static () => RuleValue.From("5"))
            .Help("1 - torque control\n2 - velocity control\n3 - position control\n4 - align only\n5 - ident only");

        ExamplesFocStopCurrent = this.Config<int>("EXAMPLES_FOC_STOP_CURRENT")
            .Prompt("FOC stop state Q voltage/current [x1000]")
            .Default(0)
            .Help("This current or voltage will be forced on the motor Q axis when\nthe application is in active break state.");

        if (Symbols.ExamplesFocHaveOpenloop.Value)
        {
            ExamplesFocOpenloopQ = this.Config<int>("EXAMPLES_FOC_OPENLOOP_Q")
                .Prompt("FOC open-loop Vq/Iq setting [x1000]")
                .Default(200);
        }

        ExamplesFocFeedforward = this.Config<bool>("EXAMPLES_FOC_FEEDFORWARD")
            .Prompt("FOC use feedforward compensation for current controller")
            .Default(false)
            .Help("This option enables feed-forward compensation for PI current controller\nwhich can help achieve better performace of FOC. This option is not\nrecomended for sensorless operations and for current controllers that\nalready has high update frequency.");
        if (Symbols.ExamplesFocFeedforward.Value)
        {
            Symbols.IndustryFocFeedforward.Value = true;
        }

        if (Symbols.ExamplesFocControlPi.Value)
        {
            ExamplesFocIdqKp = this.Config<int>("EXAMPLES_FOC_IDQ_KP")
                .Prompt("FOC PI controller Kp gain [x1000]")
                .Default(0)
                .Help("It is set to 0 by default and must be properly configured by the user!\nThe value of Kp and Ki depends on the controlled motor parameters.\nFor more instructions see README.md for this example.");

            ExamplesFocIdqKi = this.Config<int>("EXAMPLES_FOC_IDQ_KI")
                .Prompt("FOC PI controller Ki gain [x1000]")
                .Default(0)
                .Help("It is set to 0 by default and must be properly configured by the user!\nThe value of Kp and Ki depends on the controlled motor parameters.\nFor more instructions see README.md for this example.");
        }

        ExamplesFocRampThr = this.Config<int>("EXAMPLES_FOC_RAMP_THR")
            .Prompt("FOC velocity ramp threshold [x1]")
            .Default(0);

        ExamplesFocRampAcc = this.Config<int>("EXAMPLES_FOC_RAMP_ACC")
            .Prompt("FOC velocity ramp acc [x1]")
            .Default(0);

        ExamplesFocRampDec = this.Config<int>("EXAMPLES_FOC_RAMP_DEC")
            .Prompt("FOC velocity ramp dec [x1]")
            .Default(0);

        ExamplesFocHaveAlign = this.Config<bool>("EXAMPLES_FOC_HAVE_ALIGN")
            .Prompt("FOC example motor alignment support")
            .Default(false);
        if (Symbols.ExamplesFocHaveAlign.Value)
        {
            Symbols.IndustryFocAlign.Value = true;
        }

        if (ExamplesFocHaveAlign.Value)
        {
            ExamplesFocAlignVolt = this.Config<int>("EXAMPLES_FOC_ALIGN_VOLT")
                .Prompt("FOC example motor alignment voltage (x1000)")
                .Default(0);

            ExamplesFocAlignSec = this.Config<int>("EXAMPLES_FOC_ALIGN_SEC")
                .Prompt("FOC example motor alignment time (x1000)")
                .Default(0);
        }

        ExamplesFocHaveIdent = this.Config<bool>("EXAMPLES_FOC_HAVE_IDENT")
            .Prompt("FOC example motor identification support")
            .Default(false);
        if (Symbols.ExamplesFocHaveIdent.Value)
        {
            Symbols.IndustryFocIdent.Value = true;
        }

        if (ExamplesFocHaveIdent.Value)
        {
            ExamplesFocIdentResCurrent = this.Config<int>("EXAMPLES_FOC_IDENT_RES_CURRENT")
                .Prompt("FOC motor ident resistance current (x1000)")
                .Default(0);

            ExamplesFocIdentResKi = this.Config<int>("EXAMPLES_FOC_IDENT_RES_KI")
                .Prompt("FOC motor ident resistance Ki (x1000)")
                .Default(50);

            ExamplesFocIdentIndVoltage = this.Config<int>("EXAMPLES_FOC_IDENT_IND_VOLTAGE")
                .Prompt("FOC motor ident inductance voltage (x1000)")
                .Default(0);

            ExamplesFocIdentResSec = this.Config<int>("EXAMPLES_FOC_IDENT_RES_SEC")
                .Prompt("FOC motor ident resistance time in sec (x1000)")
                .Default(0);

            ExamplesFocIdentIndSec = this.Config<int>("EXAMPLES_FOC_IDENT_IND_SEC")
                .Prompt("FOC motor ident inductance time in sec (x1000)")
                .Default(0);

            ExamplesFocIdentIdle = this.Config<int>("EXAMPLES_FOC_IDENT_IDLE")
                .Prompt("FOC motor ident idle steps")
                .Default(100);
        }
    }
}
