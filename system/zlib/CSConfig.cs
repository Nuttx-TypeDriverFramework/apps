using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Zlib;

internal sealed class ZlibMenu : Menu
{
    public Config<Tristate> LibZlib { get; private set; } = null!;
    public Config<Tristate> LibZlibTest { get; private set; } = null!;
    public Config<int> LibZlibTestPriority { get; private set; } = null!;
    public Config<int> LibZlibTestStacksize { get; private set; } = null!;
    public Config<bool> UtilsGzip { get; private set; } = null!;
    public Config<string> UtilsGzipProgname { get; private set; } = null!;
    public Config<int> UtilsGzipPriority { get; private set; } = null!;
    public Config<int> UtilsGzipStacksize { get; private set; } = null!;
    public Config<bool> UtilsZip { get; private set; } = null!;
    public Config<string> UtilsZipProgname { get; private set; } = null!;
    public Config<int> UtilsZipPriority { get; private set; } = null!;
    public Config<int> UtilsZipStacksize { get; private set; } = null!;
    public Config<bool> UtilsUnzip { get; private set; } = null!;
    public Config<string> UtilsUnzipProgname { get; private set; } = null!;
    public Config<int> UtilsUnzipPriority { get; private set; } = null!;
    public Config<int> UtilsUnzipStacksize { get; private set; } = null!;
    public Config<int> LibZlibMaxWbits { get; private set; } = null!;
    public Config<int> LibZlibMaxMemLevel { get; private set; } = null!;

    internal ZlibMenu()
    {
        LibZlib = this.Config<Tristate>("LIB_ZLIB")
            .Prompt("zlib data compression library")
            .Default(static () => false);

        if (Symbols.LibZlib.Raw)
        {
            LibZlibTest = this.Config<Tristate>("LIB_ZLIB_TEST")
                .Prompt("zlib test")
                .Default(static () => false)
                .Help("Enable the test for zlib.");

            if (Symbols.LibZlibTest.Raw)
            {
                LibZlibTestPriority = this.Config<int>("LIB_ZLIB_TEST_PRIORITY")
                    .Prompt("Zlib test priority")
                    .Default(100);

                LibZlibTestStacksize = this.Config<int>("LIB_ZLIB_TEST_STACKSIZE")
                    .Prompt("Zlib test stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }

            UtilsGzip = this.Config<bool>("UTILS_GZIP")
                .Prompt("GZIP tool")
                .Default(false)
                .Help("Enable gzip utility");

            if (UtilsGzip.Value)
            {
                UtilsGzipProgname = this.Config<string>("UTILS_GZIP_PROGNAME")
                    .Prompt("Programe Name")
                    .Default("gzip");

                UtilsGzipPriority = this.Config<int>("UTILS_GZIP_PRIORITY")
                    .Prompt("gzip utility priority")
                    .Default(100);

                UtilsGzipStacksize = this.Config<int>("UTILS_GZIP_STACKSIZE")
                    .Prompt("gzip utility statcksize")
                    .Default(32768);
            }

            UtilsZip = this.Config<bool>("UTILS_ZIP")
                .Prompt("ZIP tool")
                .Default(false)
                .Help("Enable zip utility");

            if (UtilsZip.Value)
            {
                UtilsZipProgname = this.Config<string>("UTILS_ZIP_PROGNAME")
                    .Prompt("Programe Name")
                    .Default("zip");

                UtilsZipPriority = this.Config<int>("UTILS_ZIP_PRIORITY")
                    .Prompt("zip utility priority")
                    .Default(100);

                UtilsZipStacksize = this.Config<int>("UTILS_ZIP_STACKSIZE")
                    .Prompt("zip utility statcksize")
                    .Default(32768);
            }

            UtilsUnzip = this.Config<bool>("UTILS_UNZIP")
                .Prompt("UNZIP tool")
                .Default(false)
                .Help("Enable unzip utility");

            if (UtilsUnzip.Value)
            {
                UtilsUnzipProgname = this.Config<string>("UTILS_UNZIP_PROGNAME")
                    .Prompt("Programe Name")
                    .Default("unzip");

                UtilsUnzipPriority = this.Config<int>("UTILS_UNZIP_PRIORITY")
                    .Prompt("unzip utility priority")
                    .Default(100);

                UtilsUnzipStacksize = this.Config<int>("UTILS_UNZIP_STACKSIZE")
                    .Prompt("unzip utility statcksize")
                    .Default(32768);
            }

            LibZlibMaxWbits = this.Config<int>("LIB_ZLIB_MAX_WBITS")
                .Prompt("Zlib max wbits")
                .Default(15)
                .Range(static () => RuleValue.From("8"), static () => RuleValue.From("15"))
                .Help("Default windowBits. memory usage (1 << (windowBits+2)) bytes.");

            LibZlibMaxMemLevel = this.Config<int>("LIB_ZLIB_MAX_MEM_LEVEL")
                .Prompt("Zlib max mem level")
                .Default(8)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("9"))
                .Help("Default memLevel. memory usage (1 << (memLevel+9)) bytes.");
        }
    }
}
