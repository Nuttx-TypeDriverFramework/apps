using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Fsutils.Passwd;

internal sealed class PasswdMenu : Menu
{
    public Config<bool> FsutilsPasswd { get; private set; } = null!;
    public Config<string> FsutilsPasswdPath { get; private set; } = null!;
    public Config<bool> FsutilsPasswdReadonly { get; private set; } = null!;
    public Config<int> FsutilsPasswdIobufferSize { get; private set; } = null!;
    public Config<Hex> FsutilsPasswdKey1 { get; private set; } = null!;
    public Config<Hex> FsutilsPasswdKey2 { get; private set; } = null!;
    public Config<Hex> FsutilsPasswdKey3 { get; private set; } = null!;
    public Config<Hex> FsutilsPasswdKey4 { get; private set; } = null!;

    internal PasswdMenu()
    {
        FsutilsPasswd = this.Config<bool>("FSUTILS_PASSWD")
            .Prompt("Password file support")
            .Default(false)
            .Help("Enables support for /etc/passwd file access routines");

        if (FsutilsPasswd.Value)
        {
            FsutilsPasswdPath = this.Config<string>("FSUTILS_PASSWD_PATH")
                .Prompt("Path to the passwd file")
                .Default("/etc/passwd");

            FsutilsPasswdReadonly = this.Config<bool>("FSUTILS_PASSWD_READONLY")
                .Prompt("Read-only /etc/passwd file?")
                .Default(false);

            FsutilsPasswdIobufferSize = this.Config<int>("FSUTILS_PASSWD_IOBUFFER_SIZE")
                .Prompt("Allocated I/O buffer size")
                .Default(512);

            FsutilsPasswdKey1 = this.Config<Hex>("FSUTILS_PASSWD_KEY1")
                .Prompt("Encryption key value 1")
                .Default(static () => RuleValue.From("0x12345678"));

            FsutilsPasswdKey2 = this.Config<Hex>("FSUTILS_PASSWD_KEY2")
                .Prompt("Encryption key value 2")
                .Default(static () => RuleValue.From("0x9abcdef0"));

            FsutilsPasswdKey3 = this.Config<Hex>("FSUTILS_PASSWD_KEY3")
                .Prompt("Encryption key value 3")
                .Default(static () => RuleValue.From("0x12345678"));

            FsutilsPasswdKey4 = this.Config<Hex>("FSUTILS_PASSWD_KEY4")
                .Prompt("Encryption key value 4")
                .Default(static () => RuleValue.From("0x9abcdef0"));
        }
    }
}
