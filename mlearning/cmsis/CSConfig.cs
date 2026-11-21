using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Mlearning.Cmsis;

internal sealed class CmsisMenu : Menu
{
    public Config<bool> Cmsis { get; private set; } = null!;
    public Config<string> CmsisVer { get; private set; } = null!;
    public Config<bool> CmsisDsp { get; private set; } = null!;
    public Config<bool> CmsisDspArmMathMatrixCheck { get; private set; } = null!;
    public Config<bool> CmsisDspArmMathRounding { get; private set; } = null!;
    public Config<bool> CmsisNn { get; private set; } = null!;

    internal CmsisMenu()
    {
        Cmsis = this.Config<bool>("CMSIS")
            .Prompt("CMSIS Libraries")
            .Default(false)
            .Help("Enable CMSIS Libraries.\nThe Cortex Microcontroller Software Interface Standard (CMSIS) is provided\nfrom https://github.com/ARM-software/CMSIS_5 and licensed under Apache-2.0.\nFor details, see http://arm-software.github.io/CMSIS_5/General/html/index.html.");

        if (Cmsis.Value)
        {
            CmsisVer = this.Config<string>("CMSIS_VER")
                .Prompt("Default CMSIS version")
                .Default("5.8.0");

            CmsisDsp = this.Config<bool>("CMSIS_DSP")
                .Prompt("CMSIS DSP")
                .Default(true)
                .Help("Enable CMSIS-DSP: Fast implementation of digital signal processing.");

            if (CmsisDsp.Value)
            {
                CmsisDspArmMathMatrixCheck = this.Config<bool>("CMSIS_DSP_ARM_MATH_MATRIX_CHECK")
                    .Prompt("CMSIS DSP MATH MATRIX CHECK")
                    .Default(false)
                    .Help("Enable checking on the input and output sizes of matrices");

                CmsisDspArmMathRounding = this.Config<bool>("CMSIS_DSP_ARM_MATH_ROUNDING")
                    .Prompt("CMSIS DSP MATH ROUNDING")
                    .Default(false)
                    .Help("Enable rounding on support functions");
            }

            if (CmsisDsp.Value)
            {
                CmsisNn = this.Config<bool>("CMSIS_NN")
                    .Prompt("CMSIS NN")
                    .Default(true)
                    .Help("Enable CMSIS-NN: Efficient neural network kernels.");
            }
        }
    }
}
