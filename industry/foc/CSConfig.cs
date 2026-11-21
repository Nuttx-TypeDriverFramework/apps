using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Industry.Foc;

internal sealed class FocMenu : Menu
{
    public enum FocHallSensorType { Value120deg, Value60deg }
    public Config<bool> IndustryFoc { get; private set; } = null!;
    public Config<bool> IndustryFocDebug { get; private set; } = null!;
    public Config<bool> IndustryFocError { get; private set; } = null!;
    public Config<bool> IndustryFocWarn { get; private set; } = null!;
    public Config<bool> IndustryFocCordic { get; private set; } = null!;
    public Config<string> IndustryFocCordicDevpath { get; private set; } = null!;
    public Config<bool> IndustryFocCordicAngle { get; private set; } = null!;
    public Config<bool> IndustryFocCordicDqsat { get; private set; } = null!;
    public Config<bool> IndustryFocFixed16 { get; private set; } = null!;
    public Config<bool> IndustryFocFloat { get; private set; } = null!;
    public Config<bool> IndustryFocHandlerPrint { get; private set; } = null!;
    public Config<bool> IndustryFocAngleOpenloop { get; private set; } = null!;
    public Config<bool> IndustryFocAngleOsmo { get; private set; } = null!;
    public Config<bool> IndustryFocAngleOnfo { get; private set; } = null!;
    public Config<bool> IndustryFocAngleQenco { get; private set; } = null!;
    public Config<bool> IndustryFocAngleHall { get; private set; } = null!;
    public Choice<FocHallSensorType> SelectedFocHallSensorType { get; private set; } = null!;
    public Config<bool> IndustryFocAngleHallEst { get; private set; } = null!;
    public Config<bool> IndustryFocControlPi { get; private set; } = null!;
    public Config<bool> IndustryFocModulationSvm3 { get; private set; } = null!;
    public Config<bool> IndustryFocFeedforward { get; private set; } = null!;
    public Config<bool> IndustryFocModelPmsm { get; private set; } = null!;
    public Config<bool> IndustryFocHaveModel { get; private set; } = null!;
    public Config<bool> IndustryFocAlign { get; private set; } = null!;
    public Config<bool> IndustryFocAlignDir { get; private set; } = null!;
    public Config<bool> IndustryFocAlignIndex { get; private set; } = null!;
    public Config<bool> IndustryFocIdent { get; private set; } = null!;
    public Config<bool> IndustryFocIdentFlux { get; private set; } = null!;
    public Config<bool> IndustryFocVelocityOdiv { get; private set; } = null!;
    public Config<bool> IndustryFocVelocityOpll { get; private set; } = null!;

    internal FocMenu()
    {
        if (Symbols.MotorFoc.Value)
        {
            IndustryFoc = this.Config<bool>("INDUSTRY_FOC")
                .Prompt("FOC Library")
                .Default(false)
                .Help("Enable or disable the FOC Library");
            if (Symbols.IndustryFoc.Value)
            {
                Symbols.Libdsp.Value = true;
            }
        }

        if (IndustryFoc.Value)
        {
            IndustryFocDebug = this.Config<bool>("INDUSTRY_FOC_DEBUG")
                .Prompt("Enable FOCLIB debug log")
                .Default(false);

            IndustryFocError = this.Config<bool>("INDUSTRY_FOC_ERROR")
                .Prompt("Enable FOCLIB error log")
                .Default(false);

            IndustryFocWarn = this.Config<bool>("INDUSTRY_FOC_WARN")
                .Prompt("Enable FOCLIB warn log")
                .Default(false);

            if (Symbols.MathCordic.Value)
            {
                IndustryFocCordic = this.Config<bool>("INDUSTRY_FOC_CORDIC")
                    .Prompt("Enable CORDIC support")
                    .Default(false)
                    .Help("Enable support for CORDIC hardware acceleration");
            }

            if (IndustryFocCordic.Value)
            {
                IndustryFocCordicDevpath = this.Config<string>("INDUSTRY_FOC_CORDIC_DEVPATH")
                    .Prompt("CORDIC device path")
                    .Default("/dev/cordic0");

                IndustryFocCordicAngle = this.Config<bool>("INDUSTRY_FOC_CORDIC_ANGLE")
                    .Prompt("Enable CORDIC for phase angle")
                    .Default(false);

                IndustryFocCordicDqsat = this.Config<bool>("INDUSTRY_FOC_CORDIC_DQSAT")
                    .Prompt("Enable CORDIC for dq saturation")
                    .Default(false);
            }

            IndustryFocFixed16 = this.Config<bool>("INDUSTRY_FOC_FIXED16")
                .Prompt("Enable support for fixed16")
                .Default(false)
                .Help("Enable support for FOC fixed16 calculations");

            IndustryFocFloat = this.Config<bool>("INDUSTRY_FOC_FLOAT")
                .Prompt("Enable support for float")
                .Default(false)
                .Help("Enable support for FOC float calculations");

            IndustryFocHandlerPrint = this.Config<bool>("INDUSTRY_FOC_HANDLER_PRINT")
                .Prompt("FOC handler state printer")
                .Default(false)
                .Help("Enable support for FOC handler state printer");

            IndustryFocAngleOpenloop = this.Config<bool>("INDUSTRY_FOC_ANGLE_OPENLOOP")
                .Prompt("FOC angle open-loop handler")
                .Default(true)
                .Help("Enable support for open-loop angle handler");

            IndustryFocAngleOsmo = this.Config<bool>("INDUSTRY_FOC_ANGLE_OSMO")
                .Prompt("Enable slidmode angle observer")
                .Default(false)
                .Help("Enable support for SMO observer handler");

            IndustryFocAngleOnfo = this.Config<bool>("INDUSTRY_FOC_ANGLE_ONFO")
                .Prompt("Enable fluxlink angle observer")
                .Default(false)
                .Help("Enable support for NFO observer handler");

            if (Symbols.SensorsQencoder.Value)
            {
                IndustryFocAngleQenco = this.Config<bool>("INDUSTRY_FOC_ANGLE_QENCO")
                    .Prompt("FOC angle quadrature encoder handler")
                    .Default(false)
                    .Help("Enable support for quadrature encoder angle handler");
            }

            if (Symbols.SensorsHall3phase.Value)
            {
                IndustryFocAngleHall = this.Config<bool>("INDUSTRY_FOC_ANGLE_HALL")
                    .Prompt("FOC angle 3-phase hall handler")
                    .Default(false)
                    .Help("Enable support for 3-phase hall sensor angle handler");
            }

            if (IndustryFocAngleHall.Value)
            {
                SelectedFocHallSensorType = this.Choice<FocHallSensorType>(choice =>
                {
                    choice.Prompt("FOC Hall sensor type");
                    choice.Default(FocHallSensorType.Value120deg);

                    choice.Option(FocHallSensorType.Value120deg, "INDUSTRY_FOC_ANGLE_HALL_120DEG", "Hall sensor 120 deg");

                    choice.Option(FocHallSensorType.Value60deg, "INDUSTRY_FOC_ANGLE_HALL_60DEG", "Hall sensor 60 deg (not tested)");
                });

                IndustryFocAngleHallEst = this.Config<bool>("INDUSTRY_FOC_ANGLE_HALL_EST")
                    .Prompt("FOC Hall angle estimation")
                    .Default(false);
            }

            IndustryFocControlPi = this.Config<bool>("INDUSTRY_FOC_CONTROL_PI")
                .Prompt("FOC PI controller")
                .Default(true)
                .Help("Enable support for classic FOC PI controller");

            IndustryFocModulationSvm3 = this.Config<bool>("INDUSTRY_FOC_MODULATION_SVM3")
                .Prompt("FOC SVM3 modulation")
                .Default(true)
                .Help("Enable support for FOC 3-phase space vector modulation");

            IndustryFocFeedforward = this.Config<bool>("INDUSTRY_FOC_FEEDFORWARD")
                .Prompt("FOC current controller feedforward compensation")
                .Default(false)
                .Help("Enable support for current controller feed forward compensation");

            IndustryFocModelPmsm = this.Config<bool>("INDUSTRY_FOC_MODEL_PMSM")
                .Prompt("FOC PMSM model support")
                .Default(false)
                .Help("Enable support for PMSM model");
            if (Symbols.IndustryFocModelPmsm.Value)
            {
                Symbols.IndustryFocHaveModel.Value = true;
            }

            IndustryFocHaveModel = this.Config<bool>("INDUSTRY_FOC_HAVE_MODEL")
                .Default(false);

            IndustryFocAlign = this.Config<bool>("INDUSTRY_FOC_ALIGN")
                .Prompt("FOC sensor alignment routine")
                .Default(false)
                .Help("Enable support for angle sensor alignment routine (zero offset + direction)");

            if (IndustryFocAlign.Value)
            {
                IndustryFocAlignDir = this.Config<bool>("INDUSTRY_FOC_ALIGN_DIR")
                    .Prompt("FOC alignment direction support")
                    .Default(false)
                    .Help("Enable support for sensor direction alignment");

                IndustryFocAlignIndex = this.Config<bool>("INDUSTRY_FOC_ALIGN_INDEX")
                    .Prompt("FOC alignment index search support")
                    .Default(false)
                    .Help("Enable support for sensor alignment index search");
            }

            IndustryFocIdent = this.Config<bool>("INDUSTRY_FOC_IDENT")
                .Prompt("FOC motor identification routine")
                .Default(false)
                .Help("Enable support for motor identification routine (phase resistance and phase inductance)");

            if (IndustryFocIdent.Value)
            {
                IndustryFocIdentFlux = this.Config<bool>("INDUSTRY_FOC_IDENT_FLUX")
                    .Prompt("FOC flux linkage identification support")
                    .Default(false)
                    .Help("Enable support for flux linkage identification");
            }

            IndustryFocVelocityOdiv = this.Config<bool>("INDUSTRY_FOC_VELOCITY_ODIV")
                .Prompt("FOC velocity DIV observer")
                .Default(false)
                .Help("Enable support for the velocity DIV observer");

            IndustryFocVelocityOpll = this.Config<bool>("INDUSTRY_FOC_VELOCITY_OPLL")
                .Prompt("FOC velocity PLL observer")
                .Default(false)
                .Help("Enable support for the velocity PLL observer");
        }
    }
}
