using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Mlx90614;

internal sealed class Mlx90614Menu : Menu
{
    public Config<Tristate> ExamplesMlx90614 { get; private set; } = null!;
    public Config<string> ExamplesMlx90614Progname { get; private set; } = null!;

    internal Mlx90614Menu()
    {
        ExamplesMlx90614 = this.Config<Tristate>("EXAMPLES_MLX90614")
            .Prompt("MLX90614 Test Example")
            .Default(static () => false)
            .Help("Enable the MLX90614 example");
        if (Symbols.ExamplesMlx90614.Raw)
        {
            Symbols.LibcFloatingpoint.Value = true;
        }

        if (Symbols.ExamplesMlx90614.Raw)
        {
            ExamplesMlx90614Progname = this.Config<string>("EXAMPLES_MLX90614_PROGNAME")
                .Prompt("Program name")
                .Default("MLX90614 Test Example")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");
        }
    }
}
