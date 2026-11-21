using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Webserver;

internal sealed class WebserverMenu : Menu
{
    public enum FileTransferMethod { Classic, Mmap, Sendfile }
    public Config<bool> NetutilsWebserver { get; private set; } = null!;
    public Config<bool> NetutilsHttpdSingleconnect { get; private set; } = null!;
    public Config<bool> NetutilsHttpdScriptDisable { get; private set; } = null!;
    public Config<bool> NetutilsHttpdEnableChunkedEncoding { get; private set; } = null!;
    public Config<int> NetutilsHttpdMaxpath { get; private set; } = null!;
    public Config<bool> NetutilsHttpdCgipath { get; private set; } = null!;
    public Config<string> NetutilsHttpdErrpath { get; private set; } = null!;
    public Config<bool> NetutilsHttpdServerheaderDisable { get; private set; } = null!;
    public Config<int> NetutilsHttpdTimeout { get; private set; } = null!;
    public Choice<FileTransferMethod> SelectedFileTransferMethod { get; private set; } = null!;
    public Config<string> NetutilsHttpdPath { get; private set; } = null!;
    public Config<bool> NetutilsHttpdKeepaliveDisable { get; private set; } = null!;
    public Config<bool> NetutilsHttpdfilestats { get; private set; } = null!;
    public Config<bool> NetutilsHttpdfsstats { get; private set; } = null!;
    public Config<bool> NetutilsHttpdnetstats { get; private set; } = null!;
    public Config<bool> NetutilsHttpdDirlist { get; private set; } = null!;

    internal WebserverMenu()
    {
        if (Symbols.NetTcp.Value)
        {
            NetutilsWebserver = this.Config<bool>("NETUTILS_WEBSERVER")
                .Prompt("uIP web server")
                .Default(false)
                .Help("Enable support for the uIP web server.  This tiny web server was\nfrom uIP 1.0, but has undergone many changes.  It is, however,\nstill referred to as the \"uIP\" web server.");
        }

        if (NetutilsWebserver.Value)
        {
            NetutilsHttpdSingleconnect = this.Config<bool>("NETUTILS_HTTPD_SINGLECONNECT")
                .Prompt("Single Connection")
                .Default(static () => Symbols.DisablePthread.Value)
                .Help("By default, the uIP web server will create a new, independent thread\nfor each connection.  This can, however, use a lot of stack space\nif there are many connections and that can be a problem is RAM is\nlimited.  If this option is selected, then a single thread will\nservice all HTTP requests and, in this case, only a single connection\nat a time is supported at a time.");

            NetutilsHttpdScriptDisable = this.Config<bool>("NETUTILS_HTTPD_SCRIPT_DISABLE")
                .Prompt("Disable %! scripting")
                .Default(static () => Symbols.NetutilsHttpdSendfile.Value)
                .Help("This option, if selected, will elide the %! scripting");

            NetutilsHttpdEnableChunkedEncoding = this.Config<bool>("NETUTILS_HTTPD_ENABLE_CHUNKED_ENCODING")
                .Prompt("Enable HTTP chunked encoding")
                .Default(() => !NetutilsHttpdScriptDisable.Value)
                .Help("This option, if selected, will cause transmissions of blocks of\ninitially unknown size (e.g. dynamic content creation) to be sent\nusing \"Transfer-Encoding: chunked\".");

            NetutilsHttpdMaxpath = this.Config<int>("NETUTILS_HTTPD_MAXPATH")
                .Prompt("Maximum size of a path")
                .Default(64)
                .Help("This is the maximum size of a PATH used in the web server.  This setting\nis the logically the same as the PATH_MAX setting that (and in fact, if\nnot defined, the MAX_PATH setting will be used).  This setting allows\nmore conservative memory allocation.");

            NetutilsHttpdCgipath = this.Config<bool>("NETUTILS_HTTPD_CGIPATH")
                .Prompt("URL/CGI function mapping")
                .Default(false)
                .Help("This option enables mappings from URLs to call CGI functions.  The\neffect is that the existing httpd_cgi_register() interface can be\nused thus:\n\nconst static struct httpd_cgi_call a[] = {\n        { NULL, \"/abc\", cgi_abc },\n        { NULL, \"/xyz\", cgi_xyz }\n};\n\nfor (i = 0; i < nitems(a); i++) {\n        httpd_cgi_register(&a[i]);\n}\n\nWhere (under NETUTILS_HTTPD_CGIPATH) the \"/xyz\" is a URL path,\nrather than a %! xyz style call in the existing manner.\n\nThis is useful when NETUTILS_HTTPD_SCRIPT_DISABLE is defined.\n\nIn other words, this provides a way to get your CGI functions called\nwithout needing the scripting language. I'm using this to provide a\nREST style interface over HTTP, where my CGI handlers just return a\nHTTP status code with a content length of 0.");

            NetutilsHttpdErrpath = this.Config<string>("NETUTILS_HTTPD_ERRPATH")
                .Prompt("Error Path")
                .Default("")
                .Help("Path used in error return packets.");

            NetutilsHttpdServerheaderDisable = this.Config<bool>("NETUTILS_HTTPD_SERVERHEADER_DISABLE")
                .Prompt("Disabled the SERVER header")
                .Default(false)
                .Help("This option, if selected, will elide the Server\\: header");

            if (Symbols.NetSockopts.Value)
            {
                NetutilsHttpdTimeout = this.Config<int>("NETUTILS_HTTPD_TIMEOUT")
                    .Prompt("Receive Timeout (sec)")
                    .Default(0)
                    .Help("Receive timeout setting (in seconds).  A timeout value of zero\ndisables the timeout.  An HTTP 408 error is generated if the timeout\nexpires.  This option depends on support for socket options (sockopts).");
            }

            SelectedFileTransferMethod = this.Choice<FileTransferMethod>(choice =>
            {
                choice.Prompt("File Transfer Method");
                choice.Default(FileTransferMethod.Classic);

                choice.Option(FileTransferMethod.Classic, "NETUTILS_HTTPD_CLASSIC", "Pre-processed files")
                    .Help("Traditionally, the uIP-based webserver only sends \"files\" that have\nbeen prepared as a data structure using nutts/tools/mkfsdata.pl");

                choice.Option(FileTransferMethod.Mmap, "NETUTILS_HTTPD_MMAP", "File mmap-ing")
                    .Help("Traditionally, the uIP-based webserver only sends \"files\" that have\nbeen prepared as a data structure using nutts/tools/mkfsdata.pl\nHowever, extensions have been contributed.  If this option is\nselected, then files can be accessed from the NuttX file system\nas well.  This selection will map the files into memory (using mmap)\nso that the logic is still basically compatible with the classic\napproach.  NOTE, however, that since files are copied into memory,\nthis limits solution to small files that will fit into available RAM.");

                choice.Option(FileTransferMethod.Sendfile, "NETUTILS_HTTPD_SENDFILE", "sendfile()")
                    .Help("Traditionally, the uIP-based webserver only sends \"files\" that have\nbeen prepared as a data structure using nutts/tools/mkfsdata.pl\nHowever, extensions have been contributed.  If this option is\nselected, then files can be accessed from the NuttX file system\nas well.  This selection will use the NuttX sendfile() interface\nto send files.  NOTE: If this option is selected, then scripting\nmust be disabled since it depends on the classic, in-memory\nrepresentation.");
                if (choice.Is(FileTransferMethod.Sendfile))
                {
                    Symbols.NetutilsHttpdScriptDisable.Value = true;
                }
            });

            if (SelectedFileTransferMethod.Is(FileTransferMethod.Mmap) || SelectedFileTransferMethod.Is(FileTransferMethod.Sendfile))
            {
                NetutilsHttpdPath = this.Config<string>("NETUTILS_HTTPD_PATH")
                    .Prompt("Location of the files")
                    .Default("/mnt");
            }

            NetutilsHttpdKeepaliveDisable = this.Config<bool>("NETUTILS_HTTPD_KEEPALIVE_DISABLE")
                .Prompt("Keepalive Disable")
                .Default(true)
                .Help("Disabled HTTP keep-alive for HTTP clients.  Keep-alive permits a\nclient to make multiple requests over the same connection, rather\nthan closing and opening a new socket for each request.\n\nThis depends on the content-length being known, and is automatically\ndisabled for situations where that header isn't produced (i.e.\nscripting, CGI). Keep-alive is also disabled for certain error\nresponses.\n\nKeep-alive should normally be disabled if timeouts are enabled,\notherwise a rogue HTTP client could block the httpd indefinitely.");

            if (!NetutilsHttpdScriptDisable.Value)
            {
                NetutilsHttpdfilestats = this.Config<bool>("NETUTILS_HTTPDFILESTATS")
                    .Prompt("Show file stats")
                    .Default(true);
            }

            if (!NetutilsHttpdScriptDisable.Value)
            {
                NetutilsHttpdfsstats = this.Config<bool>("NETUTILS_HTTPDFSSTATS")
                    .Prompt("Show fs stats")
                    .Default(true);
            }

            if (!NetutilsHttpdScriptDisable.Value && Symbols.NetStatistics.Value)
            {
                NetutilsHttpdnetstats = this.Config<bool>("NETUTILS_HTTPDNETSTATS")
                    .Prompt("Show net stats")
                    .Default(true);
            }

            if (SelectedFileTransferMethod.Is(FileTransferMethod.Sendfile))
            {
                NetutilsHttpdDirlist = this.Config<bool>("NETUTILS_HTTPD_DIRLIST")
                    .Prompt("Directory listing")
                    .Default(false);
            }
        }
    }
}
