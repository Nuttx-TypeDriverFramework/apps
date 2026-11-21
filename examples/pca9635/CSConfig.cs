using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Pca9635;

internal sealed class Pca9635Menu : Menu
{
    public Config<Tristate> ExamplesPca9635 { get; private set; } = null!;
    public Config<string> ExamplesPca9635Progname { get; private set; } = null!;

    internal Pca9635Menu()
    {
        if (Symbols.Pca9635pw.Value)
        {
            ExamplesPca9635 = this.Config<Tristate>("EXAMPLES_PCA9635")
                .Prompt("PCA9635 PWM LED example")
                .Default(static () => false)
                .Help("Enable the PCA9635 example");
        }

        if (Symbols.ExamplesPca9635.Raw)
        {
            ExamplesPca9635Progname = this.Config<string>("EXAMPLES_PCA9635_PROGNAME")
                .Prompt("Program name")
                .Default("pca9635")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");
        }
    }
}
