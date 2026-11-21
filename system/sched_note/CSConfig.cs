using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.SchedNote;

internal sealed class SchedNoteMenu : Menu
{
    public Config<Tristate> SystemNote { get; private set; } = null!;
    public Config<string> SystemNoteProgname { get; private set; } = null!;
    public Config<int> SystemNotePriority { get; private set; } = null!;
    public Config<int> SystemNoteStacksize { get; private set; } = null!;
    public Config<int> SystemNoteBuffersize { get; private set; } = null!;
    public Config<int> SystemNoteDelay { get; private set; } = null!;

    internal SchedNoteMenu()
    {
        if (Symbols.DriversNoteram.Value)
        {
            SystemNote = this.Config<Tristate>("SYSTEM_NOTE")
                .Prompt("Scheduler monitor")
                .Default(static () => false)
                .Help("Enable the schedler instrumentation monitor");
        }

        if (Symbols.SystemNote.Raw)
        {
            SystemNoteProgname = this.Config<string>("SYSTEM_NOTE_PROGNAME")
                .Prompt("Program name")
                .Default("note")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemNotePriority = this.Config<int>("SYSTEM_NOTE_PRIORITY")
                .Prompt("Note daemon task priority")
                .Default(100);

            SystemNoteStacksize = this.Config<int>("SYSTEM_NOTE_STACKSIZE")
                .Prompt("Note daemon stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SystemNoteBuffersize = this.Config<int>("SYSTEM_NOTE_BUFFERSIZE")
                .Prompt("Note daemon I/O buffer size")
                .Default(1024);

            SystemNoteDelay = this.Config<int>("SYSTEM_NOTE_DELAY")
                .Prompt("Note daemon sample delay (msec)")
                .Default(1000);
        }
    }
}
