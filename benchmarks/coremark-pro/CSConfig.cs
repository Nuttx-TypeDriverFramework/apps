using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.CoremarkPro;

internal sealed class CoremarkProMenu : Menu
{
    public enum CoremarkProFpTestCaseConfiguration { RadixTest, LoopsAllMidTest, NnetTest, Parser125k }
    public Config<Tristate> BenchmarkCoremarkPro { get; private set; } = null!;
    public Config<int> BenchmarkCoremarkProStacksize { get; private set; } = null!;
    public Config<int> BenchmarkCoremarkProPriority { get; private set; } = null!;
    public Config<bool> BenchmarkCoremarkProUseSingleContext { get; private set; } = null!;
    public Config<bool> BenchmarkCoremarkProSmp { get; private set; } = null!;
    public Config<bool> BenchmarkCoremarkPro64bit { get; private set; } = null!;
    public Config<bool> BenchmarkCoremarkProUseFp64 { get; private set; } = null!;
    public Config<bool> BenchmarkCoremarkProCoreTest { get; private set; } = null!;
    public Config<bool> BenchmarkCoremarkProCjpegTest { get; private set; } = null!;
    public Config<bool> BenchmarkCoremarkProLinearAlgMidTest { get; private set; } = null!;
    public Config<bool> BenchmarkCoremarkProShaTest { get; private set; } = null!;
    public Config<bool> BenchmarkCoremarkProZipTest { get; private set; } = null!;
    public Choice<CoremarkProFpTestCaseConfiguration> SelectedCoremarkProFpTestCaseConfiguration { get; private set; } = null!;

    internal CoremarkProMenu()
    {
        if (Symbols.LibcFloatingpoint.Value)
        {
            BenchmarkCoremarkPro = this.Config<Tristate>("BENCHMARK_COREMARK_PRO", isMenu: true)
                .Prompt("Coremark Pro Benchmark")
                .Default(static () => false);
        }

        if (Symbols.BenchmarkCoremarkPro.Raw)
        {
            BenchmarkCoremarkProStacksize = this.Config<int>("BENCHMARK_COREMARK_PRO_STACKSIZE")
                .Prompt("Coremark Pro stack size")
                .Default(131072);

            BenchmarkCoremarkProPriority = this.Config<int>("BENCHMARK_COREMARK_PRO_PRIORITY")
                .Prompt("Coremark Pro priority")
                .Default(100);

            BenchmarkCoremarkProUseSingleContext = this.Config<bool>("BENCHMARK_COREMARK_PRO_USE_SINGLE_CONTEXT")
                .Prompt("use single context")
                .Default(false);

            if (Symbols.Smp.Value && !BenchmarkCoremarkProUseSingleContext.Value)
            {
                BenchmarkCoremarkProSmp = this.Config<bool>("BENCHMARK_COREMARK_PRO_SMP")
                    .Prompt("Relevant configurations in case of SMP")
                    .Default(false);
            }

            BenchmarkCoremarkPro64bit = this.Config<bool>("BENCHMARK_COREMARK_PRO_64BIT")
                .Prompt("Running on 64-bit operating systems")
                .Default(false);

            BenchmarkCoremarkProUseFp64 = this.Config<bool>("BENCHMARK_COREMARK_PRO_USE_FP64")
                .Prompt("USE FP64 Data for Test")
                .Default(false);

            BenchmarkCoremarkProCoreTest = this.Config<bool>("BENCHMARK_COREMARK_PRO_CORE_TEST")
                .Prompt("Core Test")
                .Default(false);

            BenchmarkCoremarkProCjpegTest = this.Config<bool>("BENCHMARK_COREMARK_PRO_CJPEG_TEST")
                .Prompt("cjpeg-rose7-preset")
                .Default(false)
                .Help("Before using this case, place the files in coremark-pro/benchmarks/libbmp\nand coremark-pro/benchmarks/libjpeg in /data/libbmp and /data/libjpeg\nrespectively");

            BenchmarkCoremarkProLinearAlgMidTest = this.Config<bool>("BENCHMARK_COREMARK_PRO_LINEAR_ALG_MID_TEST")
                .Prompt("Linear_alg_mid TEST")
                .Default(false);

            BenchmarkCoremarkProShaTest = this.Config<bool>("BENCHMARK_COREMARK_PRO_SHA_TEST")
                .Prompt("SHA Test")
                .Default(false);

            if (Symbols.LibZlib.Raw)
            {
                BenchmarkCoremarkProZipTest = this.Config<bool>("BENCHMARK_COREMARK_PRO_ZIP_TEST")
                    .Prompt("Zip Test")
                    .Default(false);
            }

            SelectedCoremarkProFpTestCaseConfiguration = this.Choice<CoremarkProFpTestCaseConfiguration>(choice =>
            {
                choice.Prompt("Coremark Pro FP Test Case configuration");
                choice.Default(CoremarkProFpTestCaseConfiguration.RadixTest);

                choice.Option(CoremarkProFpTestCaseConfiguration.RadixTest, "BENCHMARK_COREMARK_PRO_RADIX_TEST", "Radix Test");

                choice.Option(CoremarkProFpTestCaseConfiguration.LoopsAllMidTest, "BENCHMARK_COREMARK_PRO_LOOPS_ALL_MID_TEST", "Loops-all-mid test");

                choice.Option(CoremarkProFpTestCaseConfiguration.NnetTest, "BENCHMARK_COREMARK_PRO_NNET_TEST", "Nnet Test");

                choice.Option(CoremarkProFpTestCaseConfiguration.Parser125k, "BENCHMARK_COREMARK_PRO_PARSER_125K", "Parser 125K Test");
            });
        }
    }
}
