using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Thttpd;

internal sealed class ThttpdMenu : Menu
{
    public enum CgiFileSystem { Nxflat, Binfs }
    public enum TildeMapping { UseTildeMap1, UseTildeMap2, TildeMapNone }
    public Config<bool> NetutilsThttpd { get; private set; } = null!;
    public Config<int> ThttpdNfileDescriptors { get; private set; } = null!;
    public Config<int> ThttpdPort { get; private set; } = null!;
    public Config<Hex> ThttpdIpaddr { get; private set; } = null!;
    public Config<string> ThttpdServerAddress { get; private set; } = null!;
    public Config<string> ThttpdServerSoftware { get; private set; } = null!;
    public Choice<CgiFileSystem> SelectedCgiFileSystem { get; private set; } = null!;
    public Config<string> ThttpdPath { get; private set; } = null!;
    public Config<string> ThttpdCgiPath { get; private set; } = null!;
    public Config<string> ThttpdCgiPattern { get; private set; } = null!;
    public Config<int> ThttpdCgiPriority { get; private set; } = null!;
    public Config<int> ThttpdCgiStacksize { get; private set; } = null!;
    public Config<int> ThttpdCgiBytecount { get; private set; } = null!;
    public Config<int> ThttpdCgiTimelimit { get; private set; } = null!;
    public Config<bool> ThttpdCgidump { get; private set; } = null!;
    public Config<string> ThttpdCharset { get; private set; } = null!;
    public Config<int> ThttpdIobuffersize { get; private set; } = null!;
    public Config<int> ThttpdMinstrsize { get; private set; } = null!;
    public Config<int> ThttpdReallocincr { get; private set; } = null!;
    public Config<int> ThttpdMaxrealloc { get; private set; } = null!;
    public Config<int> ThttpdCgiinbuffersize { get; private set; } = null!;
    public Config<int> ThttpdCgioutbuffersize { get; private set; } = null!;
    public Config<string> ThttpdIndexNames { get; private set; } = null!;
    public Config<bool> ThttpdUseAuthFile { get; private set; } = null!;
    public Config<string> AuthFile { get; private set; } = null!;
    public Config<int> ThttpdListenBacklog { get; private set; } = null!;
    public Config<int> ThttpdLingerMsec { get; private set; } = null!;
    public Config<int> ThttpdOccasionalMsec { get; private set; } = null!;
    public Config<bool> ThttpdMemdebug { get; private set; } = null!;
    public Config<int> ThttpdIdleReadLimitSec { get; private set; } = null!;
    public Config<int> ThttpdIdleSendLimitSec { get; private set; } = null!;
    public Choice<TildeMapping> SelectedTildeMapping { get; private set; } = null!;
    public Config<string> ThttpdTildeMap1 { get; private set; } = null!;
    public Config<string> ThttpdTildeMap2 { get; private set; } = null!;
    public Config<bool> ThttpdGenerateIndices { get; private set; } = null!;
    public Config<bool> ThttpdUseUrlpattern { get; private set; } = null!;
    public Config<string> ThttpdUrlpattern { get; private set; } = null!;

    internal ThttpdMenu()
    {
        if (Symbols.Nxflat.Value || Symbols.FsBinfs.Value)
        {
            NetutilsThttpd = this.Config<bool>("NETUTILS_THTTPD")
                .Prompt("THTTPD webserver")
                .Default(false)
                .Help("Enable support for the THTTPD webservert.");
        }

        if (NetutilsThttpd.Value)
        {
            ThttpdNfileDescriptors = this.Config<int>("THTTPD_NFILE_DESCRIPTORS")
                .Prompt("the maximum number of file descriptors for thttpd webserver")
                .Default(16)
                .Help("The maximum number of file descriptors for thttpd webserver. This is\nused during CGI application execution to close all file descriptors\nafter stdin, stdout and stderr up to and including this value (with\nthe exception of file descriptor for the open network socket).");

            ThttpdPort = this.Config<int>("THTTPD_PORT")
                .Prompt("THTTPD port number")
                .Default(80)
                .Help("THTTPD Server port number.  Default: 80");

            ThttpdIpaddr = this.Config<Hex>("THTTPD_IPADDR")
                .Prompt("THTTPD IP address")
                .Default(static () => RuleValue.From("0x0a000002"))
                .Help("Server IP address (no host name).  Default: 0x0a000002\n\nThis is a 32-bit integer value in host order.  So, as an example,\nthe default value of 0x0a000002 would correspond to 10.0.0.2.");

            ThttpdServerAddress = this.Config<string>("THTTPD_SERVER_ADDRESS")
                .Prompt("Reported server URL")
                .Default("http://www.nuttx.org")
                .Help("SERVER_ADDRESS: response, Default: \"http://www.nuttx.org\"");

            ThttpdServerSoftware = this.Config<string>("THTTPD_SERVER_SOFTWARE")
                .Prompt("Reported server software string")
                .Default("thttpd/2.25b 29dec2003-NuttX")
                .Help("SERVER_SOFTWARE: response, Default: \"thttpd/2.25b 29dec2003-NuttX\"");

            SelectedCgiFileSystem = this.Choice<CgiFileSystem>(choice =>
            {
                choice.Prompt("CGI file system");
                choice.Default(CgiFileSystem.Nxflat, when: static () => Symbols.Nxflat.Value && !Symbols.FsBinfs.Value);
                choice.Default(CgiFileSystem.Binfs, when: static () => !Symbols.Nxflat.Value && Symbols.FsBinfs.Value);

                if (Symbols.Nxflat.Value)
                {
                    choice.Option(CgiFileSystem.Nxflat, "THTTPD_NXFLAT", "NXFLAT");
                }

                if (Symbols.FsBinfs.Value)
                {
                    choice.Option(CgiFileSystem.Binfs, "THTTPD_BINFS", "binfs");
                }
            });

            ThttpdPath = this.Config<string>("THTTPD_PATH")
                .Prompt("Path to the server content")
                .Default("/mnt/www")
                .Help("Server working directory.  Default: \"/mnt/www\"");

            ThttpdCgiPath = this.Config<string>("THTTPD_CGI_PATH")
                .Prompt("Path to CGI content")
                .Default("/mnt/www/cgi-bin")
                .Help("Path to CGI executables.  Default: \"/mnt/www/cgi-bin\"");

            ThttpdCgiPattern = this.Config<string>("THTTPD_CGI_PATTERN")
                .Prompt("CGI match pattern")
                .Default("/mnt/www/cgi-bin/*")
                .Help("Only CGI programs matching this pattern will be executed.  In\nfact, if this value is not defined then no CGI logic will be built.\nDefault: \"/mnt/www/cgi-bin/*\"");

            ThttpdCgiPriority = this.Config<int>("THTTPD_CGI_PRIORITY")
                .Prompt("CGI child priority")
                .Default(100)
                .Help("Provides the priority of CGI child tasks.  Default: 50");

            ThttpdCgiStacksize = this.Config<int>("THTTPD_CGI_STACKSIZE")
                .Prompt("CGI child stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("Provides the default stack size of CGI child task (will be overridden\nby the stack size in the NXFLAT header)");

            ThttpdCgiBytecount = this.Config<int>("THTTPD_CGI_BYTECOUNT")
                .Prompt("Byte output limit")
                .Default(200000)
                .Help("Byte output limit for CGI tasks.  Default: 200000");

            ThttpdCgiTimelimit = this.Config<int>("THTTPD_CGI_TIMELIMIT")
                .Prompt("CGI time limit")
                .Default(0)
                .Help("How many seconds to allow CGI programs to run before killing them.\nDefault: 0 (no time limit)");

            ThttpdCgidump = this.Config<bool>("THTTPD_CGIDUMP")
                .Prompt("Output Interposed CGI strings to stderr")
                .Default(false)
                .Help("Enabling this will copy sent to and received from CGI tasks\nto the stderr device.");

            ThttpdCharset = this.Config<string>("THTTPD_CHARSET")
                .Prompt("Default character set")
                .Default("iso-8859-1")
                .Help("The default character set name to use with text MIME types.\nDefault: \"iso-8859-1\"");

            ThttpdIobuffersize = this.Config<int>("THTTPD_IOBUFFERSIZE")
                .Prompt("Initial I/O buffer size")
                .Default(256)
                .Help("Initial I/O buffer size.  Default: 256");

            ThttpdMinstrsize = this.Config<int>("THTTPD_MINSTRSIZE")
                .Prompt("Minimum string size")
                .Default(64)
                .Help("Minimum string size.  Default: 64");

            ThttpdReallocincr = this.Config<int>("THTTPD_REALLOCINCR")
                .Prompt("String reallocation increment")
                .Default(64)
                .Help("String reallocation increment.  Default: 64");

            ThttpdMaxrealloc = this.Config<int>("THTTPD_MAXREALLOC")
                .Prompt("Maximum string reallocation size")
                .Default(4096)
                .Help("Maximum string reallocation size.  Default: 4096");

            ThttpdCgiinbuffersize = this.Config<int>("THTTPD_CGIINBUFFERSIZE")
                .Prompt("CGI interpose input buffer size")
                .Default(512)
                .Help("CGI interpose input buffer size.  Default: 512");

            ThttpdCgioutbuffersize = this.Config<int>("THTTPD_CGIOUTBUFFERSIZE")
                .Prompt("CGI interpose output buffer size")
                .Default(512)
                .Help("CGI interpose output buffer size.  Default: 512");

            ThttpdIndexNames = this.Config<string>("THTTPD_INDEX_NAMES")
                .Prompt("Index file name list")
                .Default("\"index.html\", \"index.htm\", \"index.cgi\"")
                .Help("A list of index filenames to check. The files are searched for\nin this order.  Default: \"\\\"index.html\\\", \\\"index.htm\\\", \\\"index.cgi\\\"\"");

            ThttpdUseAuthFile = this.Config<bool>("THTTPD_USE_AUTH_FILE")
                .Prompt("Use authentication file")
                .Default(false)
                .Help("Select to define an authentication file that thttpd will check in\nthe local directory before every fetch. If the file exists then\nauthentication is done, otherwise the fetch proceeds as usual. If\nyou leave this undefined then thttpd will not implement\nauthentication at all and will not check for auth files, which saves\na bit of CPU time.");

            if (ThttpdUseAuthFile.Value)
            {
                AuthFile = this.Config<string>("AUTH_FILE")
                    .Prompt("Authorization file")
                    .Default(".htpasswd")
                    .Help("The file to use for authentication. thttpd checks for this file in\nthe local directory before every fetch. If the file exists then\nauthentication is done, otherwise the fetch proceeds as usual. A\ntypical value is \".htpasswd\"");
            }

            ThttpdListenBacklog = this.Config<int>("THTTPD_LISTEN_BACKLOG")
                .Prompt("Listen backlog")
                .Default(8)
                .Help("The listen() backlog queue length.  Default: 8");

            ThttpdLingerMsec = this.Config<int>("THTTPD_LINGER_MSEC")
                .Prompt("Linger time (msec)")
                .Default(500)
                .Help("How many milliseconds to leave a connection open while doing a lingering\nclose.  Default: 500");

            ThttpdOccasionalMsec = this.Config<int>("THTTPD_OCCASIONAL_MSEC")
                .Prompt("Occasional clean-up time (msec)")
                .Default(120)
                .Help("How often to run the occasional cleanup job in milliseconds.\nDefault: 120 (2 minutes)");

            if (Symbols.DebugFeatures.Value && Symbols.DebugNet.Value)
            {
                ThttpdMemdebug = this.Config<bool>("THTTPD_MEMDEBUG")
                    .Prompt("Enable memory debug")
                    .Default(false)
                    .Help("Enable THTTPD memory usage debug output.  Default: n");
            }

            ThttpdIdleReadLimitSec = this.Config<int>("THTTPD_IDLE_READ_LIMIT_SEC")
                .Prompt("Idle read time limit (sec)")
                .Default(300)
                .Help("How many seconds to allow for reading the initial request on a new connection.\nDefault: 300");

            ThttpdIdleSendLimitSec = this.Config<int>("THTTPD_IDLE_SEND_LIMIT_SEC")
                .Prompt("Idle send time limit (sec)")
                .Default(300)
                .Help("How many seconds before an idle connection gets closed.\nDefault: 300");

            SelectedTildeMapping = this.Choice<TildeMapping>(choice =>
            {
                choice.Prompt("Tilde Mapping");
                choice.Default(TildeMapping.TildeMapNone);
                choice.Help("Tilde mapping. Many URLs use ~username to indicate a user's home\ndirectory. thttpd provides two options for mapping this construct to\nan actual filename.\n\n1) Map ~username to <prefix>/username. This is the recommended\nchoice. Each user gets a subdirectory in the main web tree, and\nthe tilde construct points there.\n\nThe prefix could be something like \"users\", or it could be empty.\n\n2) Map ~username to <user's homedir>/<postfix>. The postfix would be\nthe name of a subdirectory off of the user's actual home dir,\nsomething like \"public_html\".\n\n3) Neither.  You can also leave both options undefined, and thttpd\nwill not do anything special about tildes. Enabling both options\nis an error.\n\nTypical values, if they're defined, are \"users\" for THTTPD_TILDE_MAP1\nand \"public_html\" for THTTPD_TILDE_MAP2.");

                choice.Option(TildeMapping.UseTildeMap1, "THTTPD_USE_TILDE_MAP1", "Tilde mapping 1")
                    .Help("Tilde mapping. Many URLs use ~username to indicate a user's home\ndirectory. thttpd provides two options for mapping this construct to\nan actual filename.  Choose this option for the first mapping:\n\n1) Map ~username to <prefix>/username. This is the recommended\nchoice. Each user gets a subdirectory in the main web tree, and\nthe tilde construct points there.\n\nThe prefix could be something like \"users\", or it could be empty.");

                choice.Option(TildeMapping.UseTildeMap2, "THTTPD_USE_TILDE_MAP2", "Tilde mapping 2")
                    .Help("Tilde mapping. Many URLs use ~username to indicate a user's home\ndirectory. thttpd provides two options for mapping this construct to\nan actual filename.  Choose this option for the second mapping:\n\n2) Map ~username to <user's homedir>/<postfix>. The postfix would be\nthe name of a subdirectory off of the user's actual home dir,\nsomething like \"public_html\".\n\nThe typical value THTTPD_TILDE_MAP2 is \"public_html\".");

                choice.Option(TildeMapping.TildeMapNone, "THTTPD_TILDE_MAP_NONE", "No tilde mapping")
                    .Help("Tilde mapping. Many URLs use ~username to indicate a user's home\ndirectory. thttpd provides two options for mapping this construct to\nan actual filename.  Choose this option to omit tilde mapping: thttpd\nwill not do anything special about tildes.");
            });

            if (SelectedTildeMapping.Is(TildeMapping.UseTildeMap1))
            {
                ThttpdTildeMap1 = this.Config<string>("THTTPD_TILDE_MAP1")
                    .Prompt("Tilde mapping 1")
                    .Default("user")
                    .Help("Tilde mapping. Many URLs use ~username to indicate a user's home\ndirectory. thttpd provides two options for mapping this construct to\nan actual filename.  Choose this option defines the <prefix> string\nfor the first mapping:\n\n1) Map ~username to <prefix>/username. This is the recommended\nchoice. Each user gets a subdirectory in the main web tree, and\nthe tilde construct points there.\n\nThe prefix could be something like \"users\", or it could be empty.");
            }

            if (SelectedTildeMapping.Is(TildeMapping.UseTildeMap2))
            {
                ThttpdTildeMap2 = this.Config<string>("THTTPD_TILDE_MAP2")
                    .Prompt("Tilde mapping 2")
                    .Default("public_html")
                    .Help("Tilde mapping. Many URLs use ~username to indicate a user's home\ndirectory. thttpd provides two options for mapping this construct to\nan actual filename.  Choose this option defines the <postfix> string\nfor the second mapping:\n\n2) Map ~username to <user's homedir>/<postfix>. The postfix would be\nthe name of a subdirectory off of the user's actual home dir,\nsomething like \"public_html\".\n\nThe typical value THTTPD_TILDE_MAP2 is \"public_html\".");
            }

            ThttpdGenerateIndices = this.Config<bool>("THTTPD_GENERATE_INDICES")
                .Prompt("Generate name indices")
                .Default(false);

            ThttpdUseUrlpattern = this.Config<bool>("THTTPD_USE_URLPATTERN")
                .Prompt("Use URL pattern")
                .Default(false)
                .Help("Select to define a URL pattern that will be used to match and verify\nreferrers.");

            if (ThttpdUseUrlpattern.Value)
            {
                ThttpdUrlpattern = this.Config<string>("THTTPD_URLPATTERN")
                    .Prompt("URL pattern")
                    .Default("")
                    .Help("This string defines the UARL pattern that will be used to match and\nverify referrers.");
            }
        }
    }
}
