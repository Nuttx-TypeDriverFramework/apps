using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Interpreters.Wamr;

internal sealed class WamrMenu : Menu
{
    public enum EnableInterpreter { WamrFast, WamrClassic, None }
    public Config<Tristate> InterpretersWamr { get; private set; } = null!;
    public Config<string> InterpretersWamrVersion { get; private set; } = null!;
    public Config<bool> InterpretersIwasmTask { get; private set; } = null!;
    public Config<int> InterpretersWamrPriority { get; private set; } = null!;
    public Config<int> InterpretersWamrStacksize { get; private set; } = null!;
    public Config<bool> InterpretersWamrAot { get; private set; } = null!;
    public Config<bool> InterpretersWamrAotQuickEntry { get; private set; } = null!;
    public Config<bool> InterpretersWamrAotStackFrame { get; private set; } = null!;
    public Config<bool> InterpretersWamrAotWordAlignRead { get; private set; } = null!;
    public Config<bool> InterpretersWamrMemDualBusMirror { get; private set; } = null!;
    public Choice<EnableInterpreter> SelectedEnableInterpreter { get; private set; } = null!;
    public Config<bool> InterpretersWamrDebugAot { get; private set; } = null!;
    public Config<bool> InterpretersWamrDebugInterp { get; private set; } = null!;
    public Config<bool> InterpretersWamrLog { get; private set; } = null!;
    public Config<bool> InterpretersWamrLibcBuiltin { get; private set; } = null!;
    public Config<bool> InterpretersWamrBuildModulesForNuttx { get; private set; } = null!;
    public Config<bool> InterpretersWamrLibcWasi { get; private set; } = null!;
    public Config<bool> InterpretersWamrMultiModule { get; private set; } = null!;
    public Config<bool> InterpretersWamrMiniloader { get; private set; } = null!;
    public Config<bool> InterpretersWamrRefTypes { get; private set; } = null!;
    public Config<bool> InterpretersWamrGc { get; private set; } = null!;
    public Config<bool> InterpretersWamrEnableSpecTest { get; private set; } = null!;
    public Config<bool> InterpretersWamrTailCall { get; private set; } = null!;
    public Config<int> InterpretersWamrStackGuardSize { get; private set; } = null!;
    public Config<bool> InterpretersWamrThreadMgr { get; private set; } = null!;
    public Config<bool> InterpretersWamrLibWasiThreads { get; private set; } = null!;
    public Config<bool> InterpretersWamrLibPthread { get; private set; } = null!;
    public Config<bool> InterpretersWamrLibPthreadSemaphore { get; private set; } = null!;
    public Config<bool> InterpretersWamrSharedMemory { get; private set; } = null!;
    public Config<bool> InterpretersWamrBulkMemory { get; private set; } = null!;
    public Config<bool> InterpretersWamrEnableExceHandling { get; private set; } = null!;
    public Config<bool> InterpretersWamrPerfProfiling { get; private set; } = null!;
    public Config<bool> InterpretersWamrMemoryProfiling { get; private set; } = null!;
    public Config<bool> InterpretersWamrMemoryTracing { get; private set; } = null!;
    public Config<bool> InterpretersWamrDumpCallStack { get; private set; } = null!;
    public Config<bool> InterpretersWamrDisableHwBoundCheck { get; private set; } = null!;
    public Config<bool> InterpretersWamrLoadCustomSections { get; private set; } = null!;
    public Config<bool> InterpretersWamrCustomNameSections { get; private set; } = null!;
    public Config<bool> InterpretersWamrGlobalHeapPool { get; private set; } = null!;
    public Config<int> InterpretersWamrGlobalHeapPoolSize { get; private set; } = null!;
    public Config<bool> InterpretersWamrConfiguableBoundsChecks { get; private set; } = null!;
    public Config<bool> InterpretersWamrExternalModuleRegistry { get; private set; } = null!;

    internal WamrMenu()
    {
        InterpretersWamr = this.Config<Tristate>("INTERPRETERS_WAMR")
            .Prompt("Webassembly Micro Runtime")
            .Default(static () => false);

        if (Symbols.InterpretersWamr.Raw)
        {
            InterpretersWamrVersion = this.Config<string>("INTERPRETERS_WAMR_VERSION")
                .Prompt("WAMR Version")
                .Default("WAMR-2.1.0")
                .Help("Version WAMR-09-29-2020 and later (include main) supported.");

            InterpretersIwasmTask = this.Config<bool>("INTERPRETERS_IWASM_TASK")
                .Prompt("Webassembly iwasm task")
                .Default(true);

            if (InterpretersIwasmTask.Value)
            {
                InterpretersWamrPriority = this.Config<int>("INTERPRETERS_WAMR_PRIORITY")
                    .Prompt("Webassembly Micro Runtime priority")
                    .Default(100);

                InterpretersWamrStacksize = this.Config<int>("INTERPRETERS_WAMR_STACKSIZE")
                    .Prompt("Webassembly Micro Runtime stack size")
                    .Default(8192);
            }

            InterpretersWamrAot = this.Config<bool>("INTERPRETERS_WAMR_AOT")
                .Prompt("Enable AOT")
                .Default(false);
            if (Symbols.InterpretersWamrAot.Value)
            {
                if (Symbols.ArchHaveTextHeap.Value)
                {
                    Symbols.ArchUseTextHeap.Value = true;
                }
            }

            if (InterpretersWamrAot.Value)
            {
                InterpretersWamrAotQuickEntry = this.Config<bool>("INTERPRETERS_WAMR_AOT_QUICK_ENTRY")
                    .Prompt("Enable AOT quick entry")
                    .Default(false)
                    .Help("Note: This option only works with WAMR 1.3.1 or later.\nEnable AOT quick entry to improve performance for call\nAOTed function from host side in some cases with simple\nsignature.\nEnable this option will increase the size of runtime, ~8KB.");
            }

            if (InterpretersWamrAot.Value)
            {
                InterpretersWamrAotStackFrame = this.Config<bool>("INTERPRETERS_WAMR_AOT_STACK_FRAME")
                    .Prompt("Enable AOT stack frame")
                    .Default(false);
            }

            InterpretersWamrAotWordAlignRead = this.Config<bool>("INTERPRETERS_WAMR_AOT_WORD_ALIGN_READ")
                .Prompt("Make WAMR AOT loader use word-aligned read")
                .Default(true, when: static () => Symbols.ArchHaveTextHeapWordAlignedRead.Value)
                .Default(false);

            InterpretersWamrMemDualBusMirror = this.Config<bool>("INTERPRETERS_WAMR_MEM_DUAL_BUS_MIRROR")
                .Prompt("Make WAMR AOT loader aware of separate instruction/data memory mapping")
                .Default(true, when: static () => Symbols.ArchHaveTextHeapSeparateDataAddress.Value)
                .Default(false);

            SelectedEnableInterpreter = this.Choice<EnableInterpreter>(choice =>
            {
                choice.Prompt("Enable interpreter");
                choice.Default(EnableInterpreter.None);

                choice.Option(EnableInterpreter.WamrFast, "INTERPRETERS_WAMR_FAST", "Enable fast interpreter");

                choice.Option(EnableInterpreter.WamrClassic, "INTERPRETERS_WAMR_CLASSIC", "Enable classic interpreter");

                choice.Option(EnableInterpreter.None, "INTERPRETERS_NONE", "Disable interpreter");
            });

            if (InterpretersWamrAot.Value)
            {
                InterpretersWamrDebugAot = this.Config<bool>("INTERPRETERS_WAMR_DEBUG_AOT")
                    .Prompt("Enable debugger support for AOT modules")
                    .Default(false);
            }

            if (SelectedEnableInterpreter.Is(EnableInterpreter.WamrClassic))
            {
                if (Symbols.InterpretersWamrThreadMgr.Value)
                {
                    if (Symbols.NetTcp.Value)
                    {
                        if (Symbols.NetSolinger.Value)
                        {
                            InterpretersWamrDebugInterp = this.Config<bool>("INTERPRETERS_WAMR_DEBUG_INTERP")
                                .Prompt("Enable debugger support in the interpreter")
                                .Default(false);
                        }
                    }
                }
            }

            InterpretersWamrLog = this.Config<bool>("INTERPRETERS_WAMR_LOG")
                .Prompt("Enable log")
                .Default(false);

            InterpretersWamrLibcBuiltin = this.Config<bool>("INTERPRETERS_WAMR_LIBC_BUILTIN")
                .Prompt("Enable built-in libc")
                .Default(false);

            if (InterpretersWamrLibcBuiltin.Value)
            {
                InterpretersWamrBuildModulesForNuttx = this.Config<bool>("INTERPRETERS_WAMR_BUILD_MODULES_FOR_NUTTX")
                    .Prompt("Build WASM modules for NuttX system interface (Experimental)")
                    .Default(false);
            }

            InterpretersWamrLibcWasi = this.Config<bool>("INTERPRETERS_WAMR_LIBC_WASI")
                .Prompt("Enable WASI libc")
                .Default(false)
                .Help("Note: As of writing this, this works only with main branch of\nwasm-micro-runtime.\nI.e. INTERPRETERS_WAMR_VERSION=\"main\"\n\nNote: As of writing this, most of the filesystem operations are\nnot implemented. (Mainly because of lack of openat family of\nthe API in NuttX.)");
            if (Symbols.InterpretersWamrLibcWasi.Value)
            {
                Symbols.PseudofsSoftlinks.Value = true;
            }

            InterpretersWamrMultiModule = this.Config<bool>("INTERPRETERS_WAMR_MULTI_MODULE")
                .Prompt("Enable multi module support")
                .Default(false);

            InterpretersWamrMiniloader = this.Config<bool>("INTERPRETERS_WAMR_MINILOADER")
                .Prompt("Enable mini-loader")
                .Default(false)
                .Help("Mini-loader don't check the integrity of wasm module");

            InterpretersWamrRefTypes = this.Config<bool>("INTERPRETERS_WAMR_REF_TYPES")
                .Prompt("Enable reference types support")
                .Default(false);

            InterpretersWamrGc = this.Config<bool>("INTERPRETERS_WAMR_GC")
                .Prompt("Enable GC support")
                .Default(false);

            InterpretersWamrEnableSpecTest = this.Config<bool>("INTERPRETERS_WAMR_ENABLE_SPEC_TEST")
                .Prompt("Enable spectest support")
                .Default(false);

            InterpretersWamrTailCall = this.Config<bool>("INTERPRETERS_WAMR_TAIL_CALL")
                .Prompt("Enable tail call support")
                .Default(false)
                .Help("This only available for WAMR 1.3.0 later (don't include 1.3.0)");

            InterpretersWamrStackGuardSize = this.Config<int>("INTERPRETERS_WAMR_STACK_GUARD_SIZE")
                .Prompt("Custom stack guard size")
                .Default(1024)
                .Help("Reserve some space in stack as guard to detect stack overflow.\n\nPlease consider this extra stack consumption when deciding the stack\nsize of your NuttX task on which you run WAMR.\n\nThe default value here (1024) was chosen to match the default value on\nthe majority of other platforms, including Linux. It also matches\nthe expections in the WAMR AoT compiler.\nOn the other hand, it might be a bit larger than what's strictly\nnecessary, especially for typical NuttX targets.");

            InterpretersWamrThreadMgr = this.Config<bool>("INTERPRETERS_WAMR_THREAD_MGR")
                .Prompt("Enable thread manager")
                .Default(false);

            InterpretersWamrLibWasiThreads = this.Config<bool>("INTERPRETERS_WAMR_LIB_WASI_THREADS")
                .Prompt("Enable wasi-threads")
                .Default(false)
                .Help("See https://github.com/bytecodealliance/wasm-micro-runtime/blob/main/doc/pthread_impls.md");

            InterpretersWamrLibPthread = this.Config<bool>("INTERPRETERS_WAMR_LIB_PTHREAD")
                .Prompt("Enable lib pthread (legacy)")
                .Default(false)
                .Help("See https://github.com/bytecodealliance/wasm-micro-runtime/blob/main/doc/pthread_impls.md");

            if (InterpretersWamrLibPthread.Value)
            {
                InterpretersWamrLibPthreadSemaphore = this.Config<bool>("INTERPRETERS_WAMR_LIB_PTHREAD_SEMAPHORE")
                    .Prompt("Enable semaphore")
                    .Default(false);
            }

            InterpretersWamrSharedMemory = this.Config<bool>("INTERPRETERS_WAMR_SHARED_MEMORY")
                .Prompt("Enable shared memory")
                .Default(false);

            InterpretersWamrBulkMemory = this.Config<bool>("INTERPRETERS_WAMR_BULK_MEMORY")
                .Prompt("Enable bluk memory")
                .Default(false);

            InterpretersWamrEnableExceHandling = this.Config<bool>("INTERPRETERS_WAMR_ENABLE_EXCE_HANDLING")
                .Prompt("Enable exception-handling")
                .Default(false);

            InterpretersWamrPerfProfiling = this.Config<bool>("INTERPRETERS_WAMR_PERF_PROFILING")
                .Prompt("Enable performance profiling")
                .Default(false);

            InterpretersWamrMemoryProfiling = this.Config<bool>("INTERPRETERS_WAMR_MEMORY_PROFILING")
                .Prompt("Enable memory profiling")
                .Default(false);

            InterpretersWamrMemoryTracing = this.Config<bool>("INTERPRETERS_WAMR_MEMORY_TRACING")
                .Prompt("Enable memory tracing")
                .Default(false);

            InterpretersWamrDumpCallStack = this.Config<bool>("INTERPRETERS_WAMR_DUMP_CALL_STACK")
                .Prompt("Enable dump call stack (on exception)")
                .Default(false);

            InterpretersWamrDisableHwBoundCheck = this.Config<bool>("INTERPRETERS_WAMR_DISABLE_HW_BOUND_CHECK")
                .Prompt("Disable hardware bound check")
                .Default(true)
                .Help("This option is currently a no-op because\nNuttX doesn't have necessary functionalities.\nThat is, regardless of this setting, WAMR's HW bounds\ncheck is not available for NuttX.");

            InterpretersWamrLoadCustomSections = this.Config<bool>("INTERPRETERS_WAMR_LOAD_CUSTOM_SECTIONS")
                .Prompt("Enable load custom section support")
                .Default(false);

            InterpretersWamrCustomNameSections = this.Config<bool>("INTERPRETERS_WAMR_CUSTOM_NAME_SECTIONS")
                .Prompt("Enable custom name section support")
                .Default(false);

            InterpretersWamrGlobalHeapPool = this.Config<bool>("INTERPRETERS_WAMR_GLOBAL_HEAP_POOL")
                .Prompt("Enable global heap pool")
                .Default(false);

            if (InterpretersWamrGlobalHeapPool.Value)
            {
                InterpretersWamrGlobalHeapPoolSize = this.Config<int>("INTERPRETERS_WAMR_GLOBAL_HEAP_POOL_SIZE")
                    .Prompt("Global heap pool size (in KB)")
                    .Default(128);
            }

            InterpretersWamrConfiguableBoundsChecks = this.Config<bool>("INTERPRETERS_WAMR_CONFIGUABLE_BOUNDS_CHECKS")
                .Prompt("Configuable bounds checks")
                .Default(false)
                .Help("Bounds checks enabled by default. With this option, you can\ndisable bounds checks passing --disable-bounds-checks to\niwasm.");

            InterpretersWamrExternalModuleRegistry = this.Config<bool>("INTERPRETERS_WAMR_EXTERNAL_MODULE_REGISTRY")
                .Prompt("Enable external module registry")
                .Default(false)
                .Help("This option enables the support for loading WASM modules from\nexternal libraries, which is useful when you want to extend the\nfunctionality of WAMR without modifying its source code.");
        }
    }
}
