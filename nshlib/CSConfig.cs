using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Nshlib;

internal sealed class NshlibMenu : Menu
{
    public NshlibNshLibraryMenu NshLibrary { get; private set; } = null!;

    internal NshlibMenu()
    {
        NshLibrary = this.Add(new NshlibNshLibraryMenu());
    }
}

internal sealed class NshlibNshLibraryMenu : Menu
{
    public enum VerificationMethod { Fixed, Platform, Passwd }
    public Config<bool> NshLibrary { get; private set; } = null!;
    public Config<bool> NshMotd { get; private set; } = null!;
    public Config<bool> NshPlatformMotd { get; private set; } = null!;
    public Config<string> NshMotdString { get; private set; } = null!;
    public NshlibCommandLineConfigurationMenu CommandLineConfiguration { get; private set; } = null!;
    public Config<bool> NshBuiltinApps { get; private set; } = null!;
    public Config<bool> NshBuiltinAsCommand { get; private set; } = null!;
    public Config<bool> NshFileApps { get; private set; } = null!;
    public Config<bool> NshSymtab { get; private set; } = null!;
    public Config<string> NshSymtabArrayname { get; private set; } = null!;
    public Config<string> NshSymtabCountname { get; private set; } = null!;
    public NshlibDisableIndividualCommandsMenu DisableIndividualCommands { get; private set; } = null!;
    public Config<int> NshMmcsdminor { get; private set; } = null!;
    public Config<int> NshMmcsdslotno { get; private set; } = null!;
    public Config<int> NshMmcsdspiportno { get; private set; } = null!;
    public NshlibConfigureCommandOptionsMenu ConfigureCommandOptions { get; private set; } = null!;
    public Config<int> NshFileiosize { get; private set; } = null!;
    public Config<bool> NshStrerror { get; private set; } = null!;
    public NshlibScriptingSupportMenu ScriptingSupport { get; private set; } = null!;
    public NshlibConsoleConfigurationMenu ConsoleConfiguration { get; private set; } = null!;
    public NshlibUsbDeviceTraceSupportMenu UsbDeviceTraceSupport { get; private set; } = null!;
    public NshlibNetworkingConfigurationMenu NetworkingConfiguration { get; private set; } = null!;
    public NshlibTelnetConfigurationMenu TelnetConfiguration { get; private set; } = null!;
    public Config<bool> NshLogin { get; private set; } = null!;
    public Config<bool> NshConsoleLogin { get; private set; } = null!;
    public Config<bool> NshTelnetLogin { get; private set; } = null!;
    public Choice<VerificationMethod> SelectedVerificationMethod { get; private set; } = null!;
    public Config<string> NshLoginUsername { get; private set; } = null!;
    public Config<string> NshLoginPassword { get; private set; } = null!;
    public Config<int> NshLoginFaildelay { get; private set; } = null!;
    public Config<int> NshLoginFailcount { get; private set; } = null!;
    public Config<bool> NshPlatformChallenge { get; private set; } = null!;
    public Config<bool> NshPlatformSkipLogin { get; private set; } = null!;

    internal NshlibNshLibraryMenu() : base("NSH Library")
    {
        NshLibrary = this.Config<bool>("NSH_LIBRARY")
            .Prompt("NSH Library")
            .Default(false)
            .Help("Build the NSH support library.  This is used, for example, by\nsystem/nsh in order to implement the full NuttShell (NSH).");
        if (Symbols.NshLibrary.Value)
        {
            if (Symbols.Net.Value)
            {
                Symbols.NetutilsNetlib.Value = true;
            }
            if (!Symbols.NshDisableMkrd.Value && !Symbols.DisableMountpoint.Value)
            {
                Symbols.Boardctl.Value = true;
            }
            if (!Symbols.NshDisableMkrd.Value && !Symbols.DisableMountpoint.Value)
            {
                Symbols.BoardctlMkrd.Value = true;
            }
        }

        if (NshLibrary.Value)
        {
            NshMotd = this.Config<bool>("NSH_MOTD", isMenu: true)
                .Prompt("Message of the Day (MOTD)")
                .Default(false)
                .Help("Support a user-provided Message of the Day (MOTD) that will be\npresented each time new NSH session is opened.");

            if (NshMotd.Value)
            {
                NshPlatformMotd = this.Config<bool>("NSH_PLATFORM_MOTD")
                    .Prompt("Platform MOTD")
                    .Default(false)
                    .Help("If this option is selected, the NSH will call into platform-specific\nlogic in order to get the MOTD.  The function prototype for this\ncall is:\n\n        void platform_motd(FAR char *buffer, size_t buflen);\n\nWhere buffer is the location to return the MOTD and buflen is the\nlength of that buffer.  The maximum size of the buffer is determined\nby NSH_FILEIOSIZE.  An appropriate location for the\nimplementation of platform_motd would be within apps/platform/<board>.\n\nOne newline will be inserted after the platform-supplied message.\n\nplatform_motd() is prototyped and described in apps/include/nshlib/nshlib.h\nwhich may be included like:\n\n        #include \"nshlib/nshlib.h\"");

                if (!NshPlatformMotd.Value)
                {
                    NshMotdString = this.Config<string>("NSH_MOTD_STRING")
                        .Prompt("MOTD String")
                        .Default("No MOTD string provided")
                        .Help("If NSH_MOTD is selected, but NSH_PLATFORM_MOTD is not, then a fixed\nMOTD string will be used.  That string is provided by this selection.\n\nOne newline will be inserted after supplied MOTD message.");
                }
            }

            CommandLineConfiguration = this.Add(new NshlibCommandLineConfigurationMenu());

            if (Symbols.Builtin.Value)
            {
                NshBuiltinApps = this.Config<bool>("NSH_BUILTIN_APPS")
                    .Prompt("Enable built-in applications")
                    .Default(false)
                    .Help("Support external registered, \"built-in\" applications that can be\nexecuted from the NSH command line (see apps/README.txt for\nmore information).  This options requires support for builtin\napplications (BUILTIN).");
            }

            if (Symbols.Builtin.Value)
            {
                NshBuiltinAsCommand = this.Config<bool>("NSH_BUILTIN_AS_COMMAND")
                    .Prompt("Run builtin apps as command")
                    .Default(false)
                    .Help("Enable to run builtin application directly without creating\na separate thread.");
            }

            if (Symbols.LibcExecfuncs.Value)
            {
                NshFileApps = this.Config<bool>("NSH_FILE_APPS")
                    .Prompt("Enable execution of program files")
                    .Default(false)
                    .Help("Support execution of program files residing within a file\nsystem.  This options requires support for the posix_spawn()\ninterface (LIBC_EXECFUNCS).");
            }

            if (Symbols.LibcExecfuncs.Value && Symbols.Boardctl.Value && !Symbols.ExecfuncsHaveSymtab.Value)
            {
                NshSymtab = this.Config<bool>("NSH_SYMTAB")
                    .Prompt("Register symbol table")
                    .Default(false)
                    .Help("Enable logic to automatically register an application symbol table\nas part of NSH initialization.  If enabled, then application logic\nmust provide the following:\n\n        const struct symtab_s g_exports[];\n        const int g_nexports;\n\nWhere g_exports is the name of the exported application symbol table\nand g_nexports holds the number of entries in the application symbol\ntable.\n\nThis is done very early in the NSH initialization sequence.\n\nWhy might you want to do this?  There is really only one reason:  You\nwould like to have the symbol tables in place early so that programs\nstarted by NSH, perhaps via an initialization script, will have all\nof the necessary symbols in place.  Otherwise, you probably do *not*\nwant this option!");
                if (Symbols.NshSymtab.Value)
                {
                    Symbols.BoardctlAppSymtab.Value = true;
                }
            }

            if (NshSymtab.Value)
            {
                NshSymtabArrayname = this.Config<string>("NSH_SYMTAB_ARRAYNAME")
                    .Prompt("Symbol table used by exec[l|v]")
                    .Default("g_exports")
                    .Help("The exec[l|v] and posix_spawn() functions needs to have (1) a\nsymbol table that provides the list of symbols exported by the base\ncode, and (2) the number of symbols in that table.  This selection\nprovides the name of that symbol table.");

                NshSymtabCountname = this.Config<string>("NSH_SYMTAB_COUNTNAME")
                    .Prompt("Variable holding the number of symbols")
                    .Default("g_nexports")
                    .Help("The exec[l|v] and posix_spawn() functions needs to have (1) a\nsymbol table that provides the list of symbols exported by the base\ncode, and (2) the number of symbols in that table.  This selection\nprovides the name of 'int' variable that holds the number of symbol\nin the table.");
            }

            DisableIndividualCommands = this.Add(new NshlibDisableIndividualCommandsMenu());

            if (Symbols.Mmcsd.Value)
            {
                NshMmcsdminor = this.Config<int>("NSH_MMCSDMINOR")
                    .Prompt("MMC/SD minor device number")
                    .Default(0)
                    .Help("If the architecture supports an MMC/SD slot and if the NSH\narchitecture specific logic is present, this option will provide\nthe MMC/SD minor number, i.e., the MMC/SD block driver will\nbe registered as /dev/mmcsdN where N is the minor number.\nDefault is zero.");

                NshMmcsdslotno = this.Config<int>("NSH_MMCSDSLOTNO")
                    .Prompt("MMC/SD slot number")
                    .Default(0)
                    .Help("If board-specific NSH start-up supports more than one MMC/SD slot, then this setting\nshould be provided to indicate which slot should be used.  Default: 0.");

                if (Symbols.MmcsdSpi.Value)
                {
                    NshMmcsdspiportno = this.Config<int>("NSH_MMCSDSPIPORTNO")
                        .Prompt("MMC/SD SPI device number")
                        .Default(0)
                        .Help("If board-specif NSH start-up logic will mount an SPI-based MMC/SD volume, then this\nsetting may be needed to tell the board logic which SPI bus to use.  Default: 0\n(meaning is board-specific).");
                }
            }

            ConfigureCommandOptions = this.Add(new NshlibConfigureCommandOptionsMenu());

            NshFileiosize = this.Config<int>("NSH_FILEIOSIZE")
                .Prompt("NSH I/O buffer size")
                .Default(512, when: static () => Symbols.DefaultSmall.Value)
                .Default(1024, when: static () => !Symbols.DefaultSmall.Value)
                .Help("Size of a static I/O buffer used for file access (ignored if\nthere is no filesystem). Default is 512/1024.");

            if (Symbols.LibcStrerror.Value)
            {
                NshStrerror = this.Config<bool>("NSH_STRERROR")
                    .Prompt("Use strerror()")
                    .Default(false)
                    .Help("strerror(errno) makes more readable output but strerror() is\nvery large and will not be used unless this setting is 'y'\nThis setting depends upon the strerror() having been enabled\nwith LIBC_STRERROR.");
            }

            ScriptingSupport = this.Add(new NshlibScriptingSupportMenu());

            ConsoleConfiguration = this.Add(new NshlibConsoleConfigurationMenu());

            if (Symbols.Usbdev.Value && (Symbols.DebugFeatures.Value || Symbols.UsbdevTrace.Value))
            {
                UsbDeviceTraceSupport = this.Add(new NshlibUsbDeviceTraceSupportMenu());
            }

            if (Symbols.Net.Value)
            {
                NetworkingConfiguration = this.Add(new NshlibNetworkingConfigurationMenu());
            }

            TelnetConfiguration = this.Add(new NshlibTelnetConfigurationMenu());

            NshLogin = this.Config<bool>("NSH_LOGIN")
                .Default(false);

            NshConsoleLogin = this.Config<bool>("NSH_CONSOLE_LOGIN")
                .Prompt("Console Login")
                .Default(false)
                .Help("If defined, then the console user will be required to provide a\nusername and password to start the NSH shell.");
            if (Symbols.NshConsoleLogin.Value)
            {
                Symbols.NshLogin.Value = true;
            }

            if (Symbols.NshTelnet.Value)
            {
                NshTelnetLogin = this.Config<bool>("NSH_TELNET_LOGIN")
                    .Prompt("Telnet Login")
                    .Default(false)
                    .Help("If defined, then the Telnet user will be required to provide a\nusername and password to start the NSH shell.");
                if (Symbols.NshTelnetLogin.Value)
                {
                    Symbols.NshLogin.Value = true;
                }
            }

            if (NshLogin.Value)
            {
                SelectedVerificationMethod = this.Choice<VerificationMethod>(choice =>
                {
                    choice.Prompt("Verification method");
                    choice.Default(VerificationMethod.Passwd, when: static () => Symbols.FsutilsPasswd.Value);
                    choice.Default(VerificationMethod.Fixed, when: static () => !Symbols.FsutilsPasswd.Value);

                    choice.Option(VerificationMethod.Fixed, "NSH_LOGIN_FIXED", "Fixed username/password")
                        .Help("Verify user credentials by matching to fixed username and password\nstrings");

                    choice.Option(VerificationMethod.Platform, "NSH_LOGIN_PLATFORM", "Platform username/password")
                        .Help("Call a platform-specific function to perform the verification of\nuser credentials.  In this case, the platform-specific logic must\nprovide a function with the following prototype:\n\n        int platform_user_verify(FAR const char *username, FAR const char *password);\n\nwhich is prototyped an described in apps/include/nshlib/nshlib.h and\nwhich may be included like:\n\n        #include \"nshlib/nshlib.h\"\n\nAn appropriate place to implement this function might be in the\ndirectory apps/platform/<board>.");

                    if (Symbols.FsutilsPasswd.Value)
                    {
                        choice.Option(VerificationMethod.Passwd, "NSH_LOGIN_PASSWD", "Encrypted password file")
                            .Help("Use the content of an encrypted password file to verify user\ncredentials.  This option requires that you have selected\nCONFIG_FSUTILS_PASSWD to enable the access methods of\napps/fsutils/passwd.");
                    }
                });

                if (!SelectedVerificationMethod.Is(VerificationMethod.Passwd))
                {
                    NshLoginUsername = this.Config<string>("NSH_LOGIN_USERNAME")
                        .Prompt("Login username")
                        .Default("admin")
                        .Help("Login user name.  Default: \"admin\"");
                }

                if (!SelectedVerificationMethod.Is(VerificationMethod.Passwd))
                {
                    NshLoginPassword = this.Config<string>("NSH_LOGIN_PASSWORD")
                        .Prompt("Login password")
                        .Default("Administrator")
                        .Help("Login password:  Default: \"Administrator\"");
                }

                NshLoginFaildelay = this.Config<int>("NSH_LOGIN_FAILDELAY")
                    .Prompt("Login failure delay")
                    .Default(0)
                    .Help("Login failure delay in milliseconds.  The system will pause this\namount of time after each failed login attempt in order to\ndiscourage people from cracking the password by brute force.  The\nvalue zero may be supplied to disable the delay.");

                NshLoginFailcount = this.Config<int>("NSH_LOGIN_FAILCOUNT")
                    .Prompt("Login retry count")
                    .Default(3)
                    .Help("Number of login retry attempts.");

                if (SelectedVerificationMethod.Is(VerificationMethod.Platform))
                {
                    NshPlatformChallenge = this.Config<bool>("NSH_PLATFORM_CHALLENGE")
                        .Prompt("Platform challenge")
                        .Default(false)
                        .Help("If this option is selected, the NSH will call into platform-specific\nlogic in order to get the challenge.  The function prototype for this\ncall is:\n\n        void platform_challenge(FAR char *buffer, size_t buflen);\n\nWhere buffer is the location to return the challenge and buflen is the\nlength of that buffer.  The maximum size of the buffer is determined\nby NSH_FILEIOSIZE.  An appropriate location for the\nimplementation of platform_challenge would be within apps/platform/<board>.\n\nOne newline will be inserted after the platform-supplied message.\n\nplatform_challenge() is prototyped and described in apps/include/nshlib/nshlib.h\nwhich may be included like:\n\n        #include \"nshlib/nshlib.h\"");
                }

                NshPlatformSkipLogin = this.Config<bool>("NSH_PLATFORM_SKIP_LOGIN")
                    .Prompt("Platform skip login")
                    .Default(false)
                    .Help("If this option is selected, the NSH will call into platform-specific\nlogic in order to skip login.  The function prototype for this\ncall is:\n\n        int platform_skip_login(void);");
            }
        }
    }
}

internal sealed class NshlibCommandLineConfigurationMenu : Menu
{
    public enum CommandLineEditor { Readline, Cle }
    public Config<string> NshPromptString { get; private set; } = null!;
    public Config<int> NshPromptMax { get; private set; } = null!;
    public Config<string> NshPromptEnv { get; private set; } = null!;
    public Config<string> NshPromptSuffix { get; private set; } = null!;
    public Config<bool> NshDisableEchoback { get; private set; } = null!;
    public Choice<CommandLineEditor> SelectedCommandLineEditor { get; private set; } = null!;
    public Config<bool> NshDisableSemicolon { get; private set; } = null!;
    public Config<bool> NshQuote { get; private set; } = null!;
    public Config<bool> NshCmdparms { get; private set; } = null!;
    public Config<int> NshMaxarguments { get; private set; } = null!;
    public Config<bool> NshArgcat { get; private set; } = null!;
    public Config<int> NshNestdepth { get; private set; } = null!;
    public Config<bool> NshDisablebg { get; private set; } = null!;
    public Config<bool> NshAlias { get; private set; } = null!;
    public Config<int> NshAliasMaxAmount { get; private set; } = null!;
    public Config<bool> NshPipeline { get; private set; } = null!;

    internal NshlibCommandLineConfigurationMenu() : base("Command Line Configuration")
    {
        NshPromptString = this.Config<string>("NSH_PROMPT_STRING")
            .Prompt("Prompt String")
            .Default("nsh> ")
            .Help("Provide the shell prompt string with size limit NSH_PROMPT_MAX.\ndefault is \"nsh> \".");

        NshPromptMax = this.Config<int>("NSH_PROMPT_MAX")
            .Prompt("Maximum Size of Prompt String")
            .Default(static () => Symbols.NameMax.Raw)
            .Help("The maximum size of shell prompt string, including ending null.");

        if (!Symbols.DisableEnviron.Value)
        {
            NshPromptEnv = this.Config<string>("NSH_PROMPT_ENV")
                .Prompt("Prompt String Environment Variable")
                .Default("PS1")
                .Help("The environment variable name containing prompt string.\nOnly used when NSH_PROMPT_STRING is empty.");
        }

        NshPromptSuffix = this.Config<string>("NSH_PROMPT_SUFFIX")
            .Prompt("Suffix used to derive fallback prompt string")
            .Default("> ")
            .Help("When NSH_PROMPT_STRING is empty, the environment variable defined\nby NSH_PROMPT_ENV or hostname will be used to derive the prompt\nat runtime. This suffix is a part of the final prompt that serves\nto clearly separate prompt from user inputs.");

        NshDisableEchoback = this.Config<bool>("NSH_DISABLE_ECHOBACK")
            .Prompt("Disable echoback")
            .Default(false)
            .Help("If this option is selected, the NSH disables echoback.");

        SelectedCommandLineEditor = this.Choice<CommandLineEditor>(choice =>
        {
            choice.Prompt("Command Line Editor");
            choice.Default(CommandLineEditor.Readline, when: static () => Symbols.DefaultSmall.Value);
            choice.Default(CommandLineEditor.Cle, when: static () => !Symbols.DefaultSmall.Value);

            choice.Option(CommandLineEditor.Readline, "NSH_READLINE", "Minimal readline()")
                .Help("Selects the minimal implementation of readline().  This minimal\nimplementation provides on backspace for command line editing.");
            if (choice.Is(CommandLineEditor.Readline))
            {
                Symbols.SystemReadline.Value = true;
                Symbols.ReadlineHaveExtmatch.Value = true;
            }

            choice.Option(CommandLineEditor.Cle, "NSH_CLE", "Command Line Editor")
                .Help("Selects the more extensive, EMACS-like command line editor.\nSelect this option only if (1) you don't mind a modest increase\nin the FLASH footprint, and (2) you work with a terminal that\nsupports extensive VT100 editing commands.\n\nSelecting this option will add probably 1.5-2KB to the FLASH\nfootprint.");
            if (choice.Is(CommandLineEditor.Cle))
            {
                Symbols.SystemCle.Value = true;
            }
        });

        NshDisableSemicolon = this.Config<bool>("NSH_DISABLE_SEMICOLON")
            .Prompt("Disable multiple commands per line")
            .Default(static () => Symbols.DefaultSmall.Value)
            .Help("By default, you can enter multiple NSH commands on a line with each\ncommand separated by a semicolon.  You can disable this feature to\nsave a little memory on FLASH challenged platforms.");

        NshQuote = this.Config<bool>("NSH_QUOTE")
            .Prompt("Enable back-slash quoting of characters")
            .Default(static () => !Symbols.DefaultSmall.Value && Symbols.NshArgcat.Value)
            .Help("Force special characters like back-quotes, quotation marks, and the\nback-slash character itself to be treat like normal text.\n\nThis feature is only implemented properly for the case where\nCONFIG_NSH_ARGCAT is also selected.");

        if (!Symbols.DisableMountpoint.Value)
        {
            if (Symbols.FsTmpfs.Value)
            {
                NshCmdparms = this.Config<bool>("NSH_CMDPARMS")
                    .Prompt("Enable commands as parameters")
                    .Default(() => !Symbols.DefaultSmall.Value && NshQuote.Value)
                    .Help("If selected, then the output from commands, from file applications, and\nfrom NSH built-in commands can be used as arguments to other\ncommands.  The entity to be executed is identified by enclosing the\ncommand line in back quotes.  For example,\n\n        set FOO `myprogram $BAR`\n\nWill execute the program named myprogram passing it the value of the\nenvironment variable BAR.  The value of the environment variable FOO\nis then set output of myprogram on stdout.\n\nBecause this feature commits significant resources, it is disabled by\ndefault.\n\nThis features requires TMPFS mounted at /tmp and NSH_QUOTE enabled.");
            }
        }

        NshMaxarguments = this.Config<int>("NSH_MAXARGUMENTS")
            .Prompt("Maximum number of command arguments")
            .Default(7)
            .Help("The maximum number of NSH command arguments.\nDefault: 7");

        NshArgcat = this.Config<bool>("NSH_ARGCAT")
            .Prompt("Concatenation of argument strings")
            .Default(static () => !Symbols.DefaultSmall.Value)
            .Help("Support concatenation of strings with environment variables or command\noutput.  For example:\n\n        set FOO XYZ\n        set BAR 123\n        set FOOBAR ABC_${FOO}_${BAR}\n\nwould set the environment variable FOO to XYZ, BAR to 123 and FOOBAR\nto ABC_XYZ_123.  If NSH_ARGCAT is not selected, then a slightly small\nFLASH footprint results but then also only simple environment\nvariables like $FOO can be used on the command line.");

        NshNestdepth = this.Config<int>("NSH_NESTDEPTH")
            .Prompt("Maximum command nesting")
            .Default(3)
            .Help("The maximum number of nested if-then[-else]-fi sequences that\nare permissible.  Default: 3");

        NshDisablebg = this.Config<bool>("NSH_DISABLEBG")
            .Prompt("Disable background commands")
            .Default(static () => Symbols.DefaultSmall.Value)
            .Help("This can be set to 'y' to suppress support for background\ncommands.  This setting disables the 'nice' command prefix and\nthe '&' command suffix.  This would only be set on systems\nwhere a minimal footprint is a necessity and background command\nexecution is not.");

        NshAlias = this.Config<bool>("NSH_ALIAS")
            .Prompt("Enable alias support")
            .Default(static () => !Symbols.DefaultSmall.Value)
            .Help("Enable alias support for nsh. This enables command substitution from\na table of alias strings for individual commands. The maximum amount\nof alias strings is configurable with NSH_ALIAS_MAX_AMOUNT.");

        if (NshAlias.Value)
        {
            NshAliasMaxAmount = this.Config<int>("NSH_ALIAS_MAX_AMOUNT")
                .Prompt("Maximum amount of aliases")
                .Default(1)
                .Help("Set the maximum amount of alias entries.");
        }

        if (Symbols.Pipes.Value)
        {
            NshPipeline = this.Config<bool>("NSH_PIPELINE")
                .Prompt("Enable pipeline support")
                .Default(static () => !Symbols.DefaultSmall.Value)
                .Help("Enable pipeline support for nsh.");
        }
    }
}

internal sealed class NshlibDisableIndividualCommandsMenu : Menu
{
    public Config<bool> NshDisableAddroute { get; private set; } = null!;
    public Config<bool> NshDisableArp { get; private set; } = null!;
    public Config<bool> NshDisableBase64dec { get; private set; } = null!;
    public Config<bool> NshDisableBase64enc { get; private set; } = null!;
    public Config<bool> NshDisableBasename { get; private set; } = null!;
    public Config<bool> NshDisableCat { get; private set; } = null!;
    public Config<bool> NshDisableCd { get; private set; } = null!;
    public Config<bool> NshDisableChmod { get; private set; } = null!;
    public Config<bool> NshDisableChown { get; private set; } = null!;
    public Config<bool> NshDisableCp { get; private set; } = null!;
    public Config<bool> NshDisableCmp { get; private set; } = null!;
    public Config<bool> NshDisableDate { get; private set; } = null!;
    public Config<bool> NshDisableDf { get; private set; } = null!;
    public Config<bool> NshDisableDelroute { get; private set; } = null!;
    public Config<bool> NshDisableDirname { get; private set; } = null!;
    public Config<bool> NshDisableDmesg { get; private set; } = null!;
    public Config<bool> NshDisableEcho { get; private set; } = null!;
    public Config<bool> NshDisableEnv { get; private set; } = null!;
    public Config<bool> NshDisableExec { get; private set; } = null!;
    public Config<bool> NshDisableExit { get; private set; } = null!;
    public Config<bool> NshDisableExpr { get; private set; } = null!;
    public Config<bool> NshDisableExport { get; private set; } = null!;
    public Config<bool> NshDisableFdinfo { get; private set; } = null!;
    public Config<bool> NshDisableFree { get; private set; } = null!;
    public Config<bool> NshDisableGet { get; private set; } = null!;
    public Config<bool> NshDisableHelp { get; private set; } = null!;
    public Config<bool> NshDisableErrorPrint { get; private set; } = null!;
    public Config<bool> NshDisableHexdump { get; private set; } = null!;
    public Config<bool> NshDisableIfconfig { get; private set; } = null!;
    public Config<bool> NshDisableVconfig { get; private set; } = null!;
    public Config<bool> NshDisableIfupdown { get; private set; } = null!;
    public Config<bool> NshDisableKill { get; private set; } = null!;
    public Config<bool> NshDisablePkill { get; private set; } = null!;
    public Config<bool> NshDisableLosetup { get; private set; } = null!;
    public Config<bool> NshDisableLosmart { get; private set; } = null!;
    public Config<bool> NshDisableLomtd { get; private set; } = null!;
    public Config<bool> NshDisableLn { get; private set; } = null!;
    public Config<bool> NshDisableLs { get; private set; } = null!;
    public Config<bool> NshDisableMb { get; private set; } = null!;
    public Config<bool> NshDisableMd5 { get; private set; } = null!;
    public Config<bool> NshDisableMkdir { get; private set; } = null!;
    public Config<bool> NshDisableMkfatfs { get; private set; } = null!;
    public Config<bool> NshDisableMkfifo { get; private set; } = null!;
    public Config<bool> NshDisableMkrd { get; private set; } = null!;
    public Config<bool> NshDisableMksmartfs { get; private set; } = null!;
    public Config<bool> NshDisableMh { get; private set; } = null!;
    public Config<bool> NshDisableModcmds { get; private set; } = null!;
    public Config<bool> NshDisableMount { get; private set; } = null!;
    public Config<bool> NshDisableMv { get; private set; } = null!;
    public Config<bool> NshDisableMw { get; private set; } = null!;
    public Config<bool> NshDisableNfsmount { get; private set; } = null!;
    public Config<bool> NshDisableNslookup { get; private set; } = null!;
    public Config<bool> NshDisablePasswd { get; private set; } = null!;
    public Config<bool> NshDisablePidof { get; private set; } = null!;
    public Config<bool> NshDisablePmconfig { get; private set; } = null!;
    public Config<bool> NshDisablePoweroff { get; private set; } = null!;
    public Config<bool> NshDisablePrintf { get; private set; } = null!;
    public Config<bool> NshDisablePs { get; private set; } = null!;
    public Config<bool> NshDisablePsheapusage { get; private set; } = null!;
    public Config<bool> NshDisablePsstackusage { get; private set; } = null!;
    public Config<bool> NshDisablePssigmask { get; private set; } = null!;
    public Config<bool> NshDisablePut { get; private set; } = null!;
    public Config<bool> NshDisablePwd { get; private set; } = null!;
    public Config<bool> NshDisableReadlink { get; private set; } = null!;
    public Config<bool> NshDisableSwitchboot { get; private set; } = null!;
    public Config<bool> NshDisableBoot { get; private set; } = null!;
    public Config<bool> NshDisableReboot { get; private set; } = null!;
    public Config<bool> NshDisableRm { get; private set; } = null!;
    public Config<bool> NshDisableRmdir { get; private set; } = null!;
    public Config<bool> NshDisableRoute { get; private set; } = null!;
    public Config<bool> NshDisableRpmsg { get; private set; } = null!;
    public Config<bool> NshDisableRptun { get; private set; } = null!;
    public Config<bool> NshDisableSet { get; private set; } = null!;
    public Config<bool> NshDisableSource { get; private set; } = null!;
    public Config<bool> NshDisableShutdown { get; private set; } = null!;
    public Config<bool> NshDisableSleep { get; private set; } = null!;
    public Config<bool> NshDisableTime { get; private set; } = null!;
    public Config<bool> NshDisableTimedatectl { get; private set; } = null!;
    public Config<bool> NshDisableTest { get; private set; } = null!;
    public Config<bool> NshDisableTop { get; private set; } = null!;
    public Config<bool> NshDisableTruncate { get; private set; } = null!;
    public Config<bool> NshDisableUmount { get; private set; } = null!;
    public Config<bool> NshDisableUname { get; private set; } = null!;
    public Config<bool> NshDisableUnset { get; private set; } = null!;
    public Config<bool> NshDisableUptime { get; private set; } = null!;
    public Config<bool> NshDisableUrldecode { get; private set; } = null!;
    public Config<bool> NshDisableUrlencode { get; private set; } = null!;
    public Config<bool> NshDisableUseradd { get; private set; } = null!;
    public Config<bool> NshDisableUserdel { get; private set; } = null!;
    public Config<bool> NshDisableUsleep { get; private set; } = null!;
    public Config<bool> NshDisableWget { get; private set; } = null!;
    public Config<bool> NshDisableXd { get; private set; } = null!;
    public Config<bool> NshDisableResetCause { get; private set; } = null!;
    public Config<bool> NshDisableIrqAffinity { get; private set; } = null!;
    public Config<bool> NshDisableWait { get; private set; } = null!;
    public Config<bool> NshDisableWatch { get; private set; } = null!;

    internal NshlibDisableIndividualCommandsMenu() : base("Disable Individual commands")
    {
        if (Symbols.NetRoute.Value)
        {
            NshDisableAddroute = this.Config<bool>("NSH_DISABLE_ADDROUTE")
                .Prompt("Disable addroute")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.NetArp.Value)
        {
            NshDisableArp = this.Config<bool>("NSH_DISABLE_ARP")
                .Prompt("Disable arp")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.NetutilsCodecs.Value && Symbols.CodecsBase64.Value)
        {
            NshDisableBase64dec = this.Config<bool>("NSH_DISABLE_BASE64DEC")
                .Prompt("Disable base64dec")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.NetutilsCodecs.Value && Symbols.CodecsBase64.Value)
        {
            NshDisableBase64enc = this.Config<bool>("NSH_DISABLE_BASE64ENC")
                .Prompt("Disable base64enc")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        NshDisableBasename = this.Config<bool>("NSH_DISABLE_BASENAME")
            .Prompt("Disable basename")
            .Default(static () => Symbols.DefaultSmall.Value || Symbols.NshDisablescript.Value);

        NshDisableCat = this.Config<bool>("NSH_DISABLE_CAT")
            .Prompt("Disable cat")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableCd = this.Config<bool>("NSH_DISABLE_CD")
            .Prompt("Disable cd")
            .Default(static () => Symbols.DefaultSmall.Value);

        if (Symbols.FsPermission.Value)
        {
            NshDisableChmod = this.Config<bool>("NSH_DISABLE_CHMOD")
                .Prompt("Disable chmod")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.FsPermission.Value)
        {
            NshDisableChown = this.Config<bool>("NSH_DISABLE_CHOWN")
                .Prompt("Disable chown")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        NshDisableCp = this.Config<bool>("NSH_DISABLE_CP")
            .Prompt("Disable cp")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableCmp = this.Config<bool>("NSH_DISABLE_CMP")
            .Prompt("Disable cmp")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableDate = this.Config<bool>("NSH_DISABLE_DATE")
            .Prompt("Disable date")
            .Default(static () => Symbols.DefaultSmall.Value || !Symbols.Rtc.Value);

        NshDisableDf = this.Config<bool>("NSH_DISABLE_DF")
            .Prompt("Disable df")
            .Default(static () => Symbols.DefaultSmall.Value);

        if (Symbols.NetRoute.Value)
        {
            NshDisableDelroute = this.Config<bool>("NSH_DISABLE_DELROUTE")
                .Prompt("Disable delroute")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        NshDisableDirname = this.Config<bool>("NSH_DISABLE_DIRNAME")
            .Prompt("Disable dirname")
            .Default(static () => Symbols.DefaultSmall.Value || Symbols.NshDisablescript.Value);

        NshDisableDmesg = this.Config<bool>("NSH_DISABLE_DMESG")
            .Prompt("Disable dmesg")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableEcho = this.Config<bool>("NSH_DISABLE_ECHO")
            .Prompt("Disable echo")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableEnv = this.Config<bool>("NSH_DISABLE_ENV")
            .Prompt("Disable env")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableExec = this.Config<bool>("NSH_DISABLE_EXEC")
            .Prompt("Disable exec")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableExit = this.Config<bool>("NSH_DISABLE_EXIT")
            .Prompt("Disable exit")
            .Default(static () => Symbols.DefaultSmall.Value && !Symbols.NshTelnet.Value);

        NshDisableExpr = this.Config<bool>("NSH_DISABLE_EXPR")
            .Prompt("Disable expr")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableExport = this.Config<bool>("NSH_DISABLE_EXPORT")
            .Prompt("Disable export")
            .Default(static () => Symbols.DefaultSmall.Value);

        if (Symbols.FsProcfs.Value)
        {
            NshDisableFdinfo = this.Config<bool>("NSH_DISABLE_FDINFO")
                .Prompt("Disable fdinfo")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        NshDisableFree = this.Config<bool>("NSH_DISABLE_FREE")
            .Prompt("Disable free")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableGet = this.Config<bool>("NSH_DISABLE_GET")
            .Prompt("Disable get")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableHelp = this.Config<bool>("NSH_DISABLE_HELP")
            .Prompt("Disable help")
            .Default(false);

        NshDisableErrorPrint = this.Config<bool>("NSH_DISABLE_ERROR_PRINT")
            .Prompt("Disable NSH Error Printing")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableHexdump = this.Config<bool>("NSH_DISABLE_HEXDUMP")
            .Prompt("Disable hexdump")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableIfconfig = this.Config<bool>("NSH_DISABLE_IFCONFIG")
            .Prompt("Disable ifconfig")
            .Default(static () => Symbols.DefaultSmall.Value || !Symbols.FsProcfs.Value || Symbols.FsProcfsExcludeNet.Value);

        NshDisableVconfig = this.Config<bool>("NSH_DISABLE_VCONFIG")
            .Prompt("Disable vconfig")
            .Default(static () => Symbols.DefaultSmall.Value || !Symbols.FsProcfs.Value || Symbols.FsProcfsExcludeNet.Value);

        NshDisableIfupdown = this.Config<bool>("NSH_DISABLE_IFUPDOWN")
            .Prompt("Disable ifup/down")
            .Default(static () => Symbols.DefaultSmall.Value || !Symbols.FsProcfs.Value || Symbols.FsProcfsExcludeNet.Value);

        NshDisableKill = this.Config<bool>("NSH_DISABLE_KILL")
            .Prompt("Disable kill")
            .Default(static () => Symbols.DefaultSmall.Value);

        if (Symbols.FsProcfs.Value)
        {
            NshDisablePkill = this.Config<bool>("NSH_DISABLE_PKILL")
                .Prompt("Disable pkill")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        NshDisableLosetup = this.Config<bool>("NSH_DISABLE_LOSETUP")
            .Prompt("Disable losetup")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableLosmart = this.Config<bool>("NSH_DISABLE_LOSMART")
            .Prompt("Disable losmart")
            .Default(static () => Symbols.DefaultSmall.Value || !Symbols.MtdSmart.Value);

        NshDisableLomtd = this.Config<bool>("NSH_DISABLE_LOMTD")
            .Prompt("Disable lomtd")
            .Default(static () => Symbols.DefaultSmall.Value || !Symbols.MtdLoop.Value);

        if (Symbols.PseudofsSoftlinks.Value)
        {
            NshDisableLn = this.Config<bool>("NSH_DISABLE_LN")
                .Prompt("Disable ln")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        NshDisableLs = this.Config<bool>("NSH_DISABLE_LS")
            .Prompt("Disable ls")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableMb = this.Config<bool>("NSH_DISABLE_MB")
            .Prompt("Disable mb")
            .Default(true);

        if (Symbols.NetutilsCodecs.Value && Symbols.CodecsHashMd5.Value)
        {
            NshDisableMd5 = this.Config<bool>("NSH_DISABLE_MD5")
                .Prompt("Disable md5")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        NshDisableMkdir = this.Config<bool>("NSH_DISABLE_MKDIR")
            .Prompt("Disable mkdir")
            .Default(static () => Symbols.DefaultSmall.Value);

        if (Symbols.FsutilsMkfatfs.Value)
        {
            NshDisableMkfatfs = this.Config<bool>("NSH_DISABLE_MKFATFS")
                .Prompt("Disable mkfatfs")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.Pipes.Value)
        {
            NshDisableMkfifo = this.Config<bool>("NSH_DISABLE_MKFIFO")
                .Prompt("Disable mkfifo")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        NshDisableMkrd = this.Config<bool>("NSH_DISABLE_MKRD")
            .Prompt("Disable mkrd")
            .Default(static () => Symbols.DefaultSmall.Value);

        if (Symbols.FsSmartfs.Value && Symbols.FsutilsMksmartfs.Value)
        {
            NshDisableMksmartfs = this.Config<bool>("NSH_DISABLE_MKSMARTFS")
                .Prompt("Disable mksmartfs")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        NshDisableMh = this.Config<bool>("NSH_DISABLE_MH")
            .Prompt("Disable mh")
            .Default(true);

        if (Symbols.Module.Value)
        {
            NshDisableModcmds = this.Config<bool>("NSH_DISABLE_MODCMDS")
                .Prompt("Disable modules commands (insmod, rmmod, lsmod)")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        NshDisableMount = this.Config<bool>("NSH_DISABLE_MOUNT")
            .Prompt("Disable mount")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableMv = this.Config<bool>("NSH_DISABLE_MV")
            .Prompt("Disable mv")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableMw = this.Config<bool>("NSH_DISABLE_MW")
            .Prompt("Disable mw")
            .Default(true);

        if (Symbols.Nfs.Value)
        {
            NshDisableNfsmount = this.Config<bool>("NSH_DISABLE_NFSMOUNT")
                .Prompt("Disable nfsmount")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.LibcNetdb.Value)
        {
            NshDisableNslookup = this.Config<bool>("NSH_DISABLE_NSLOOKUP")
                .Prompt("Disable nslookup")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.NshLoginPasswd.Value && !Symbols.FsutilsPasswdReadonly.Value)
        {
            NshDisablePasswd = this.Config<bool>("NSH_DISABLE_PASSWD")
                .Prompt("Disable passwd")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.FsProcfs.Value)
        {
            NshDisablePidof = this.Config<bool>("NSH_DISABLE_PIDOF")
                .Prompt("Disable pidof")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.Pm.Value)
        {
            NshDisablePmconfig = this.Config<bool>("NSH_DISABLE_PMCONFIG")
                .Prompt("Disable pmconfig")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.BoardctlPoweroff.Value)
        {
            NshDisablePoweroff = this.Config<bool>("NSH_DISABLE_POWEROFF")
                .Prompt("Disable poweroff")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        NshDisablePrintf = this.Config<bool>("NSH_DISABLE_PRINTF")
            .Prompt("Disable printf")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisablePs = this.Config<bool>("NSH_DISABLE_PS")
            .Prompt("Disable ps")
            .Default(static () => Symbols.DefaultSmall.Value || !Symbols.FsProcfs.Value || Symbols.FsProcfsExcludeProcess.Value);

        if (Symbols.DebugMm.Value && !NshDisablePs.Value)
        {
            NshDisablePsheapusage = this.Config<bool>("NSH_DISABLE_PSHEAPUSAGE")
                .Prompt("Disable ps heap usage")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.StackColoration.Value && !NshDisablePs.Value)
        {
            NshDisablePsstackusage = this.Config<bool>("NSH_DISABLE_PSSTACKUSAGE")
                .Prompt("Disable ps stack usage")
                .Default(static () => Symbols.DefaultSmall.Value)
                .Help("Disable to save space and not pull in floating point routines");
        }

        if (!NshDisablePs.Value)
        {
            NshDisablePssigmask = this.Config<bool>("NSH_DISABLE_PSSIGMASK")
                .Prompt("Disable ps sigmask")
                .Default(static () => Symbols.DefaultSmall.Value)
                .Help("Disable sigmask print from ps");
        }

        NshDisablePut = this.Config<bool>("NSH_DISABLE_PUT")
            .Prompt("Disable put")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisablePwd = this.Config<bool>("NSH_DISABLE_PWD")
            .Prompt("Disable pwd")
            .Default(static () => Symbols.DefaultSmall.Value);

        if (Symbols.PseudofsSoftlinks.Value)
        {
            NshDisableReadlink = this.Config<bool>("NSH_DISABLE_READLINK")
                .Prompt("Disable readlink")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.BoardctlSwitchBoot.Value)
        {
            NshDisableSwitchboot = this.Config<bool>("NSH_DISABLE_SWITCHBOOT")
                .Prompt("Switch boot partition")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.BoardctlBootImage.Value)
        {
            NshDisableBoot = this.Config<bool>("NSH_DISABLE_BOOT")
                .Prompt("Disable boot")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.BoardctlReset.Value)
        {
            NshDisableReboot = this.Config<bool>("NSH_DISABLE_REBOOT")
                .Prompt("Disable reboot")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        NshDisableRm = this.Config<bool>("NSH_DISABLE_RM")
            .Prompt("Disable rm")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableRmdir = this.Config<bool>("NSH_DISABLE_RMDIR")
            .Prompt("Disable rmdir")
            .Default(static () => Symbols.DefaultSmall.Value);

        if (Symbols.FsProcfs.Value && Symbols.NetRoute.Value && !Symbols.FsProcfsExcludeNet.Value && !Symbols.FsProcfsExcludeRoute.Value)
        {
            NshDisableRoute = this.Config<bool>("NSH_DISABLE_ROUTE")
                .Prompt("Disable delroute")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.Rpmsg.Value)
        {
            NshDisableRpmsg = this.Config<bool>("NSH_DISABLE_RPMSG")
                .Prompt("Disable rpmsg")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.Rptun.Value && !NshDisableRpmsg.Value)
        {
            NshDisableRptun = this.Config<bool>("NSH_DISABLE_RPTUN")
                .Prompt("Disable rptun")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        NshDisableSet = this.Config<bool>("NSH_DISABLE_SET")
            .Prompt("Disable set")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableSource = this.Config<bool>("NSH_DISABLE_SOURCE")
            .Prompt("Disable source")
            .Default(static () => Symbols.DefaultSmall.Value);

        if (Symbols.BoardctlPoweroff.Value || Symbols.BoardctlReset.Value)
        {
            NshDisableShutdown = this.Config<bool>("NSH_DISABLE_SHUTDOWN")
                .Prompt("Disable shutdown")
                .Default(static () => Symbols.DefaultSmall.Raw | !Symbols.BoardPoweroff.Raw | !Symbols.BoardReset.Raw);
        }

        NshDisableSleep = this.Config<bool>("NSH_DISABLE_SLEEP")
            .Prompt("Disable sleep")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableTime = this.Config<bool>("NSH_DISABLE_TIME")
            .Prompt("Disable time")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableTimedatectl = this.Config<bool>("NSH_DISABLE_TIMEDATECTL")
            .Prompt("Disable timedatectl")
            .Default(static () => Symbols.DefaultSmall.Value || !Symbols.LibcLocaltime.Value || !Symbols.Rtc.Value);

        NshDisableTest = this.Config<bool>("NSH_DISABLE_TEST")
            .Prompt("Disable test")
            .Default(static () => Symbols.DefaultSmall.Value);

        if (!NshDisablePs.Value)
        {
            NshDisableTop = this.Config<bool>("NSH_DISABLE_TOP")
                .Prompt("Disable top")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        NshDisableTruncate = this.Config<bool>("NSH_DISABLE_TRUNCATE")
            .Prompt("Disable truncate")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableUmount = this.Config<bool>("NSH_DISABLE_UMOUNT")
            .Prompt("Disable umount")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableUname = this.Config<bool>("NSH_DISABLE_UNAME")
            .Prompt("Disable uname")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableUnset = this.Config<bool>("NSH_DISABLE_UNSET")
            .Prompt("Disable unset")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableUptime = this.Config<bool>("NSH_DISABLE_UPTIME")
            .Prompt("Disable uptime")
            .Default(static () => Symbols.DefaultSmall.Value);

        if (Symbols.NetutilsCodecs.Value && Symbols.CodecsUrlcode.Value)
        {
            NshDisableUrldecode = this.Config<bool>("NSH_DISABLE_URLDECODE")
                .Prompt("Disable urldecode")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.NetutilsCodecs.Value && Symbols.CodecsUrlcode.Value)
        {
            NshDisableUrlencode = this.Config<bool>("NSH_DISABLE_URLENCODE")
                .Prompt("Disable urlencode")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.NshLoginPasswd.Value && !Symbols.FsutilsPasswdReadonly.Value)
        {
            NshDisableUseradd = this.Config<bool>("NSH_DISABLE_USERADD")
                .Prompt("Disable useradd")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.NshLoginPasswd.Value && !Symbols.FsutilsPasswdReadonly.Value)
        {
            NshDisableUserdel = this.Config<bool>("NSH_DISABLE_USERDEL")
                .Prompt("Disable userdel")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        NshDisableUsleep = this.Config<bool>("NSH_DISABLE_USLEEP")
            .Prompt("Disable usleep")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableWget = this.Config<bool>("NSH_DISABLE_WGET")
            .Prompt("Disable wget")
            .Default(static () => Symbols.DefaultSmall.Value);

        NshDisableXd = this.Config<bool>("NSH_DISABLE_XD")
            .Prompt("Disable xd")
            .Default(static () => Symbols.DefaultSmall.Value);

        if (Symbols.BoardctlResetCause.Value)
        {
            NshDisableResetCause = this.Config<bool>("NSH_DISABLE_RESET_CAUSE")
                .Prompt("Disable reset cause")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.BoardctlIrqAffinity.Value)
        {
            NshDisableIrqAffinity = this.Config<bool>("NSH_DISABLE_IRQ_AFFINITY")
                .Prompt("Disable command of irq affinity")
                .Default(static () => Symbols.DefaultSmall.Value);
        }

        if (Symbols.SchedWaitpid.Value)
        {
            if (Symbols.FsProcfs.Value && !Symbols.FsProcfsExcludeProcess.Value)
            {
                NshDisableWait = this.Config<bool>("NSH_DISABLE_WAIT")
                    .Prompt("Disable wait")
                    .Default(static () => Symbols.DefaultSmall.Value);
            }
        }

        NshDisableWatch = this.Config<bool>("NSH_DISABLE_WATCH")
            .Prompt("Disable watch")
            .Default(static () => Symbols.DefaultSmall.Value);
    }
}

internal sealed class NshlibConfigureCommandOptionsMenu : Menu
{
    public Config<bool> NshVars { get; private set; } = null!;
    public Config<int> NshCodecsBufsize { get; private set; } = null!;
    public Config<bool> NshCmdoptHexdump { get; private set; } = null!;
    public Config<string> NshProcMountpoint { get; private set; } = null!;

    internal NshlibConfigureCommandOptionsMenu() : base("Configure Command Options")
    {
        NshVars = this.Config<bool>("NSH_VARS")
            .Prompt("NSH variables")
            .Default(false)
            .Help("By default, there are no internal NSH variables.  NSH will use OS\nenvironment variables for all variable storage.  If this option, NSH\nwill also support local NSH variables.  These variables are, for the\nmost part, transparent and work just like the OS environment\nvariables.  The difference is that when you create new tasks, all of\nenvironment variables are inherited by the created tasks.  NSH local\nvariables are not.\n\nIf this option is enabled (and CONFIG_DISABLE_ENVIRON is not), then a\nnew command called 'export' is enabled.  The export command works very\nmust like the set command except that is operates on environment\nvariables.  When CONFIG_NSH_VARS is enabled, there are changes in the\nbehavior of certains commands\n\n============== =========================== ===========================\nCMD             w/o CONFIG_NSH_VARS        w/CONFIG_NSH_VARS\n============== =========================== ===========================\nset <a> <b>    Set environment var a to b  Set NSH var a to b\nunset <a>      Unsets environment var a    Unsets both environment var\n                                           and NSH var a\nexport <a> <b> Causes an error             Unsets NSH var a.  Sets\n                                           environment var a to b.\nexport <a>     Causes an error             Sets environment var a to\n                                           NSH var b (or \"\").  Unsets\n                                           local var a.\nenv            Lists all environment       Lists all environment\n               variables                   variables\n============== =========================== ===========================");

        NshCodecsBufsize = this.Config<int>("NSH_CODECS_BUFSIZE")
            .Prompt("File buffer size used by CODEC commands")
            .Default(128);

        if (!Symbols.NshDisableHexdump.Value)
        {
            NshCmdoptHexdump = this.Config<bool>("NSH_CMDOPT_HEXDUMP")
                .Prompt("hexdump: Enable 'skip' and 'count' parameters")
                .Default(static () => !Symbols.DefaultSmall.Value);
        }

        if (Symbols.FsProcfs.Value)
        {
            NshProcMountpoint = this.Config<string>("NSH_PROC_MOUNTPOINT")
                .Prompt("procfs mountpoint")
                .Default("/proc");
        }
    }
}

internal sealed class NshlibScriptingSupportMenu : Menu
{
    public Config<bool> NshDisablescript { get; private set; } = null!;
    public Config<bool> NshDisableItef { get; private set; } = null!;
    public Config<bool> NshDisableLoops { get; private set; } = null!;
    public Config<bool> NshRomfsrc { get; private set; } = null!;
    public Config<string> NshSysinitscript { get; private set; } = null!;
    public Config<string> NshInitscript { get; private set; } = null!;
    public Config<string> NshRcscript { get; private set; } = null!;
    public Config<string> NshScriptRedirectPath { get; private set; } = null!;

    internal NshlibScriptingSupportMenu() : base("Scripting Support")
    {
        NshDisablescript = this.Config<bool>("NSH_DISABLESCRIPT")
            .Prompt("Disable script support")
            .Default(static () => Symbols.DefaultSmall.Value)
            .Help("This can be set to 'y' to suppress support for scripting.  This\nsetting disables the 'sh', 'test', and '[' commands and the\nif-then[-else]-fi construct.  This would only be set on systems\nwhere a minimal footprint is a necessity and scripting is not.");

        if (!NshDisablescript.Value)
        {
            NshDisableItef = this.Config<bool>("NSH_DISABLE_ITEF")
                .Prompt("Disable if-then-else-fi")
                .Default(static () => Symbols.DefaultSmall.Value)
                .Help("This can be set to 'y' to suppress support for if-then-else-fi\nsequences in scripts.  This would only be set on systems where\nsome minimal scripting is required but if-then-else-fi is not.");

            NshDisableLoops = this.Config<bool>("NSH_DISABLE_LOOPS")
                .Prompt("Disable loops")
                .Default(static () => Symbols.DefaultSmall.Value)
                .Help("This can be set to 'y' to suppress support for while-do-done and\nuntil-do-done sequences in scripts.  This would only be set on\nsystems where some minimal scripting is required but looping\nis not.");

            NshRomfsrc = this.Config<bool>("NSH_ROMFSRC")
                .Prompt("Support ROMFS login script")
                .Default(false)
                .Help("The ROMFS start-up script will be executed exactly once.  For\nsimple, persistence consoles (like a serial console).  But with\nother other kinds of consoles, there may be multiple, transient\nsessions (such as Telnet and USB consoles).  In these cases, you\nmay need another script that is executed at the beginning of each\nsession.  Selecting this option enables support for such a login\nscript");

            NshSysinitscript = this.Config<string>("NSH_SYSINITSCRIPT")
                .Prompt("Relative path to sysinit script")
                .Default("init.d/rc.sysinit")
                .Help("This is the relative path to the sysinit script within the mountpoint.\nThe default is init.d/rc.sysinit. This is a relative path and must not\nstart with '/'.");

            NshInitscript = this.Config<string>("NSH_INITSCRIPT")
                .Prompt("Relative path to startup script")
                .Default("init.d/rcS")
                .Help("This is the relative path to the startup script within the mountpoint.\nThe default is init.d/rcS.  This is a relative path and must not\nstart with '/'.");

            if (NshRomfsrc.Value)
            {
                NshRcscript = this.Config<string>("NSH_RCSCRIPT")
                    .Prompt("Relative path to login script")
                    .Default(".nshrc")
                    .Help("This is the relative path to the login script within the mountpoint.\nThe default is .nshrc.  This is a relative path and must not\nstart with '/'.");
            }

            NshScriptRedirectPath = this.Config<string>("NSH_SCRIPT_REDIRECT_PATH")
                .Prompt("rcS redirect output")
                .Default("")
                .Help("This option can redirect rcS output.such as /dev/log or other.");
        }
    }
}

internal sealed class NshlibConsoleConfigurationMenu : Menu
{
    public Config<bool> NshConsole { get; private set; } = null!;
    public Config<bool> NshUsbconsole { get; private set; } = null!;
    public Config<string> NshUsbcondev { get; private set; } = null!;
    public Config<int> UsbdevMinor { get; private set; } = null!;
    public Config<bool> NshAltcondev { get; private set; } = null!;
    public Config<string> NshAltstdin { get; private set; } = null!;
    public Config<string> NshAltstdout { get; private set; } = null!;
    public Config<string> NshAltstderr { get; private set; } = null!;
    public Config<bool> NshUsbkbd { get; private set; } = null!;
    public Config<string> NshUsbkbdDevname { get; private set; } = null!;

    internal NshlibConsoleConfigurationMenu() : base("Console Configuration")
    {
        NshConsole = this.Config<bool>("NSH_CONSOLE")
            .Prompt("Use console")
            .Default(true)
            .Help("If NSH_CONSOLE is set to 'y', then a character driver\nconsole front-end is selected (/dev/console).\n\nNormally, the serial console device is a UART and RS-232\ninterface.  However, if USBDEV is defined, then a USB\nserial device may, instead, be used if the one of\nthe following are defined:\n\nPL2303 and PL2303_CONSOLE - Set up the Prolifics PL2303\nemulation as a console device at /dev/console.\n\nCDCACM and CDCACM_CONSOLE - Set up the CDC/ACM serial\ndevice as a console device at dev/console.\n\nNSH_USBCONSOLE and NSH_USBCONDEV - Sets up some other USB\nserial device as the NSH console (not necessarily dev/console).");

        if (Symbols.Boardctl.Value && NshConsole.Value && Symbols.Usbdev.Value && (Symbols.Cdcacm.Value || Symbols.Pl2303.Value))
        {
            NshUsbconsole = this.Config<bool>("NSH_USBCONSOLE")
                .Prompt("Use a USB serial console")
                .Default(false)
                .Help("If defined, then the an arbitrary USB serial device may be used\nto as the NSH console.  In this case, NSH_USBCONDEV must be defined\nto indicate which USB serial device to use as the console.");
            if (Symbols.NshUsbconsole.Value)
            {
                Symbols.BoardctlUsbdevctrl.Value = true;
            }
        }

        if (NshUsbconsole.Value)
        {
            NshUsbcondev = this.Config<string>("NSH_USBCONDEV")
                .Prompt("USB serial console device")
                .Default("/dev/ttyACM0", when: static () => Symbols.Cdcacm.Value)
                .Default("/dev/ttyUSB0", when: static () => !Symbols.Cdcacm.Value)
                .Help("If NSH_USBCONSOLE is set to 'y', then NSH_USBCONDEV must\nalso be set to select the USB device used to support the\nNSH console.  This should be set to the quoted name of a\nread-/write-able USB driver.  Default: \"/dev/ttyACM0\".");

            UsbdevMinor = this.Config<int>("USBDEV_MINOR")
                .Prompt("USB serial console device minor number")
                .Default(0)
                .Help("If there are more than one USB devices, then a USB device\nminor number may also need to be provided. Default: 0");
        }

        if (NshConsole.Value && !NshUsbconsole.Value && !Symbols.NshTelnet.Value)
        {
            NshAltcondev = this.Config<bool>("NSH_ALTCONDEV")
                .Prompt("Alternative console device")
                .Default(false)
                .Help("If CONFIG_NSH_CONSOLE is set to y, then CONFIG_NSH_ALTCONDEV may\nalso be selected to enable use of an alternate character device\nto support the NSH console. If CONFIG_NSH_ALTCONDEV is selected,\nthen NSH_ALTSTDIN, NSH_ALTSTDOUT and NSH_ALTSTDERR must be set\nto select the serial devices used to support the NSH console.\nThis may be useful, for example, to separate the NSH command\nline from the system console when the system console is used to\nprovide debug output.\n\nDefault: stdin, stderr and stdout (probably \"/dev/console\")\n\nNOTE 1: When any other device other than /dev/console is used\nfor a user interface, (1) linefeeds (\\n) will not be expanded to\ncarriage return / linefeeds (\\r\\n).  You will need to set\nyour terminal program to account for this.  And (2) input is\nnot automatically echoed so you will have to turn local echo on.\n\nNOTE 2:  This option forces the console of all sessions to use\nNSH_ALTSTD(IN/OUT/ERR).  Hence, this option only makes sense for\na system that supports only a single session.  This option is,\nin particular, incompatible with Telnet sessions because each\nTelnet session must use a different console device.");
        }

        if (NshAltcondev.Value)
        {
            NshAltstdin = this.Config<string>("NSH_ALTSTDIN")
                .Prompt("Alternative console \"stdin\" device name")
                .Default("/dev/console")
                .Help("If CONFIG_NSH_CONSOLE is set to y, then CONFIG_NSH_ALTCONDEV may\nalso be selected to enable use of an alternate character device\nto support the NSH console. If CONFIG_NSH_ALTCONDEV is selected,\nthen NSH_ALTSTDIN must be set to select the \"stdin\" device to\nsupport the NSH console.  This should be set to the quoted name\nof a readable character driver such as:\n\n        NSH_ALTSTDIN=\"/dev/ttyS1\".\n\nThis way the input will come from \"/dev/ttyS1\".");

            NshAltstdout = this.Config<string>("NSH_ALTSTDOUT")
                .Prompt("Alternative console \"stdout\" device name")
                .Default("/dev/console", when: static () => !Symbols.SlcdConsole.Value)
                .Default("/dev/slcd0", when: static () => Symbols.SlcdConsole.Value)
                .Help("If CONFIG_NSH_CONSOLE is set to y, then CONFIG_NSH_ALTCONDEV may\nalso be selected to enable use of an alternate character device\nto support the NSH console. If CONFIG_NSH_ALTCONDEV is selected,\nthen NSH_ALTSTDOUT must be set to select the \"stdout\" device to\nsupport the NSH console.  This should be set to the quoted name\nof a write-able character driver such as:\n\n        NSH_ALTSTDIN=\"/dev/ttyS1\".\n\nThis way the standard output will go to \"/dev/ttyS1\".");

            NshAltstderr = this.Config<string>("NSH_ALTSTDERR")
                .Prompt("Alternative console \"stderr\" device name")
                .Default("/dev/console", when: static () => !Symbols.SlcdConsole.Value)
                .Default("/dev/slcd0", when: static () => Symbols.SlcdConsole.Value)
                .Help("If CONFIG_NSH_CONSOLE is set to y, then CONFIG_NSH_ALTCONDEV may\nalso be selected to enable use of an alternate character device\nto support the NSH console. If CONFIG_NSH_ALTCONDEV is selected,\nthen NSH_ALTSTDERR must be set to select the \"stderr\" device to\nsupport the NSH console.  This should be set to the quoted name\nof a write-able character driver such as:\n\n        NSH_ALTSTDIN=\"/dev/ttyS1\".\n\nThis way the standard error output will go to \"/dev/ttyS1\".");
        }

        if (NshConsole.Value && Symbols.UsbhostHidkbd.Value && !NshUsbconsole.Value)
        {
            NshUsbkbd = this.Config<bool>("NSH_USBKBD")
                .Prompt("Use USB keyboard input")
                .Default(false)
                .Help("Normally NSH uses the same device for stdin, stdout, and stderr.  By\ndefault, that device is /dev/console.  If this option is selected,\nthen NSH will use a USB HID keyboard for stdin.  In this case, the\nkeyboard is connected directly to the target (via a USB host\ninterface) and the data from the keyboard will drive NSH.  NSH\noutput (stdout and stderr) will still go to /dev/console.");
        }

        if (NshUsbkbd.Value)
        {
            NshUsbkbdDevname = this.Config<string>("NSH_USBKBD_DEVNAME")
                .Prompt("USB keyboard device")
                .Default("/dev/kbda")
                .Help("If NSH_USBKBD is set to 'y', then NSH_USBKBD_DEVNAME must also be\nset to select the USB keyboard device used to support the NSH\nconsole input.  This should be set to the quoted name of a read-\nable keyboard driver. Default: \"/dev/kbda\".");
        }
    }
}

internal sealed class NshlibUsbDeviceTraceSupportMenu : Menu
{
    public Config<bool> NshUsbdevTrace { get; private set; } = null!;
    public Config<bool> NshUsbdevTraceinit { get; private set; } = null!;
    public Config<bool> NshUsbdevTraceclass { get; private set; } = null!;
    public Config<bool> NshUsbdevTracetransfers { get; private set; } = null!;
    public Config<bool> NshUsbdevTracecontroller { get; private set; } = null!;
    public Config<bool> NshUsbdevTraceinterrupts { get; private set; } = null!;

    internal NshlibUsbDeviceTraceSupportMenu() : base("USB Device Trace Support")
    {
        NshUsbdevTrace = this.Config<bool>("NSH_USBDEV_TRACE")
            .Prompt("Enable Builtin USB Trace Support")
            .Default(false)
            .Help("Enable builtin USB trace support in NSH.  If selected, buffered USB\ntrace data will be presented each time a command is provided to NSH.\nThe USB trace data will be sent to the console unless CONFIG_DEBUG_FEATURES\nset or unless you are using a USB console.  In those cases, the trace\ndata will go to the SYSLOG device.\n\nIf not enabled, the USB trace support can be provided by external\nlogic such as nuttx/drivers/usbmonitor.");

        if (NshUsbdevTrace.Value)
        {
            NshUsbdevTraceinit = this.Config<bool>("NSH_USBDEV_TRACEINIT")
                .Prompt("Show initialization events")
                .Default(false)
                .Help("Show initialization events");

            NshUsbdevTraceclass = this.Config<bool>("NSH_USBDEV_TRACECLASS")
                .Prompt("Show class driver events")
                .Default(false)
                .Help("Show class driver events");

            NshUsbdevTracetransfers = this.Config<bool>("NSH_USBDEV_TRACETRANSFERS")
                .Prompt("Show data transfer events")
                .Default(false)
                .Help("Show data transfer events");

            NshUsbdevTracecontroller = this.Config<bool>("NSH_USBDEV_TRACECONTROLLER")
                .Prompt("Show controller events")
                .Default(false)
                .Help("Show controller events");

            NshUsbdevTraceinterrupts = this.Config<bool>("NSH_USBDEV_TRACEINTERRUPTS")
                .Prompt("Show interrupt-related events")
                .Default(false)
                .Help("Show interrupt-related events");
        }
    }
}

internal sealed class NshlibNetworkingConfigurationMenu : Menu
{
    public Config<bool> NshNetinit { get; private set; } = null!;
    public Config<int> NshWgetBuffSize { get; private set; } = null!;

    internal NshlibNetworkingConfigurationMenu() : base("Networking Configuration")
    {
        if (Symbols.Net.Value)
        {
            NshNetinit = this.Config<bool>("NSH_NETINIT")
                .Prompt("Network initialization")
                .Default(true)
                .Help("This option enables/disables all network initialization in NSH.");
            if (Symbols.NshNetinit.Value)
            {
                Symbols.NetutilsNetinit.Value = true;
            }
        }

        if (!Symbols.NshDisableWget.Value)
        {
            NshWgetBuffSize = this.Config<int>("NSH_WGET_BUFF_SIZE")
                .Prompt("wget buffer size")
                .Default(512)
                .Help("Buffer size for wget command");
        }
    }
}

internal sealed class NshlibTelnetConfigurationMenu : Menu
{
    public Config<bool> NshTelnet { get; private set; } = null!;
    public Config<bool> NshDisableTelnetstart { get; private set; } = null!;

    internal NshlibTelnetConfigurationMenu() : base("Telnet Configuration")
    {
        if (Symbols.SystemTelnetd.Raw)
        {
            NshTelnet = this.Config<bool>("NSH_TELNET")
                .Prompt("Use Telnet console")
                .Default(static () => !Symbols.DefaultSmall.Value)
                .Help("If NSH_TELNET is set to 'y', then a TELENET\nserver front-end is selected.  When this option is provided,\nyou may log into NuttX remotely using telnet in order to\naccess NSH.");
        }

        if (NshTelnet.Value)
        {
            NshDisableTelnetstart = this.Config<bool>("NSH_DISABLE_TELNETSTART")
                .Prompt("Disable to start telnetd")
                .Default(static () => Symbols.DefaultSmall.Value)
                .Help("Determines if the nsh starts telnetd automatically");
        }
    }
}
