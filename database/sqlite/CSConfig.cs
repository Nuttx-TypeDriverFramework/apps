using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Database.Sqlite;

internal sealed class SqliteMenu : Menu
{
    public Config<bool> LibSqlite { get; private set; } = null!;
    public Config<string> LibSqliteVersion { get; private set; } = null!;
    public Config<Tristate> UtilsSqlite { get; private set; } = null!;
    public Config<int> UtilsSqliteStacksize { get; private set; } = null!;

    internal SqliteMenu()
    {
        if (Symbols.ConfigFsLockBucketSize.Raw > RuleValue.From("0"))
        {
            LibSqlite = this.Config<bool>("LIB_SQLITE")
                .Prompt("SQLITE library")
                .Default(false);
        }

        if (LibSqlite.Value)
        {
            LibSqliteVersion = this.Config<string>("LIB_SQLITE_VERSION")
                .Prompt("SQLITE version")
                .Default("3.45.1");

            UtilsSqlite = this.Config<Tristate>("UTILS_SQLITE")
                .Prompt("SQLite cmd line tool")
                .Default(static () => false);

            if (Symbols.UtilsSqlite.Raw)
            {
                UtilsSqliteStacksize = this.Config<int>("UTILS_SQLITE_STACKSIZE")
                    .Prompt("SQLite3 cmd line tool stack size")
                    .Default(8192);
            }
        }
    }
}
