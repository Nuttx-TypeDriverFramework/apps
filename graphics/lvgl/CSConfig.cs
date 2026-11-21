using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Lvgl;

internal sealed class LvglMenu : Menu
{
    public Config<bool> GraphicsLvgl { get; private set; } = null!;
    public LvglConfigurationMenu Configuration { get; private set; } = null!;
    public Config<string> LvOptlevel { get; private set; } = null!;

    internal LvglMenu()
    {
        GraphicsLvgl = this.Config<bool>("GRAPHICS_LVGL", isMenu: true)
            .Prompt("Light and Versatile Graphic Library (LVGL)")
            .Default(false)
            .Help("Enable support for the LVGL GUI library.");

        if (GraphicsLvgl.Value)
        {
            Configuration = this.Add(new LvglConfigurationMenu());

            LvOptlevel = this.Config<string>("LV_OPTLEVEL")
                .Prompt("Customize compilation optimization level")
                .Default("");
        }
    }
}

internal sealed class LvglConfigurationMenu : Menu
{
    public Config<bool> LvConfSkip { get; private set; } = null!;
    public Config<bool> LvConfMinimal { get; private set; } = null!;
    public LvglColorSettingsMenu ColorSettings { get; private set; } = null!;
    public LvglMemorySettingsMenu MemorySettings { get; private set; } = null!;
    public LvglHalSettingsMenu HalSettings { get; private set; } = null!;
    public LvglOperatingSystemOsMenu OperatingSystemOs { get; private set; } = null!;
    public LvglRenderingConfigurationMenu RenderingConfiguration { get; private set; } = null!;
    public LvglFeatureConfigurationMenu FeatureConfiguration { get; private set; } = null!;
    public LvglCompilerSettingsMenu CompilerSettings { get; private set; } = null!;
    public LvglFontUsageMenu FontUsage { get; private set; } = null!;
    public LvglTextSettingsMenu TextSettings { get; private set; } = null!;
    public LvglWidgetUsageMenu WidgetUsage { get; private set; } = null!;
    public LvglThemesMenu Themes { get; private set; } = null!;
    public LvglLayoutsMenu Layouts { get; private set; } = null!;
    public LvglValue3rdPartyLibrariesMenu Value3rdPartyLibraries { get; private set; } = null!;
    public LvglOthersMenu Others { get; private set; } = null!;
    public LvglDevicesMenu Devices { get; private set; } = null!;
    public LvglExamplesMenu Examples { get; private set; } = null!;
    public LvglDemosMenu Demos { get; private set; } = null!;

    internal LvglConfigurationMenu() : base("LVGL configuration")
    {
        LvConfSkip = this.Config<bool>("LV_CONF_SKIP")
            .Prompt("Check this to not use custom lv_conf.h")
            .Default(true);

        LvConfMinimal = this.Config<bool>("LV_CONF_MINIMAL")
            .Prompt("LVGL minimal configuration");

        ColorSettings = this.Add(new LvglColorSettingsMenu());

        MemorySettings = this.Add(new LvglMemorySettingsMenu());

        HalSettings = this.Add(new LvglHalSettingsMenu());

        OperatingSystemOs = this.Add(new LvglOperatingSystemOsMenu());

        RenderingConfiguration = this.Add(new LvglRenderingConfigurationMenu());

        FeatureConfiguration = this.Add(new LvglFeatureConfigurationMenu());

        CompilerSettings = this.Add(new LvglCompilerSettingsMenu());

        FontUsage = this.Add(new LvglFontUsageMenu());

        TextSettings = this.Add(new LvglTextSettingsMenu());

        WidgetUsage = this.Add(new LvglWidgetUsageMenu());

        Themes = this.Add(new LvglThemesMenu());

        Layouts = this.Add(new LvglLayoutsMenu());

        Value3rdPartyLibraries = this.Add(new LvglValue3rdPartyLibrariesMenu());

        Others = this.Add(new LvglOthersMenu());

        Devices = this.Add(new LvglDevicesMenu());

        Examples = this.Add(new LvglExamplesMenu());

        Demos = this.Add(new LvglDemosMenu());
    }
}

internal sealed class LvglColorSettingsMenu : Menu
{
    public enum LvColorDepth { Value32, Value24, Value16, Value8, Value1 }
    public Choice<LvColorDepth> SelectedLvColorDepth { get; private set; } = null!;
    public Config<int> LvColorDepth2 { get; private set; } = null!;

    internal LvglColorSettingsMenu() : base("Color Settings")
    {
        SelectedLvColorDepth = this.Choice<LvColorDepth>("LV_COLOR_DEPTH", choice =>
        {
            choice.Prompt("Color depth");
            choice.Default(LvColorDepth.Value16);
            choice.Help("Color depth to be used.");

            choice.Option(LvColorDepth.Value32, "LV_COLOR_DEPTH_32", "32: XRGB8888");

            choice.Option(LvColorDepth.Value24, "LV_COLOR_DEPTH_24", "24: RGB888");

            choice.Option(LvColorDepth.Value16, "LV_COLOR_DEPTH_16", "16: RGB565");

            choice.Option(LvColorDepth.Value8, "LV_COLOR_DEPTH_8", "8: RGB232");

            choice.Option(LvColorDepth.Value1, "LV_COLOR_DEPTH_1", "1: 1 byte per pixel");
        });

        LvColorDepth2 = this.Config<int>("LV_COLOR_DEPTH")
            .Default(1, when: () => SelectedLvColorDepth.Is(LvColorDepth.Value1))
            .Default(8, when: () => SelectedLvColorDepth.Is(LvColorDepth.Value8))
            .Default(16, when: () => SelectedLvColorDepth.Is(LvColorDepth.Value16))
            .Default(24, when: () => SelectedLvColorDepth.Is(LvColorDepth.Value24))
            .Default(32, when: () => SelectedLvColorDepth.Is(LvColorDepth.Value32));
    }
}

internal sealed class LvglMemorySettingsMenu : Menu
{
    public enum MallocFunctionsSource { BuiltinMalloc, ClibMalloc, MicropythonMalloc, RtthreadMalloc, CustomMalloc }
    public enum StringFunctionsSource { BuiltinString, ClibString, CustomString }
    public enum SprintfFunctionsSource { BuiltinSprintf, ClibSprintf, CustomSprintf }
    public Choice<MallocFunctionsSource> SelectedMallocFunctionsSource { get; private set; } = null!;
    public Choice<StringFunctionsSource> SelectedStringFunctionsSource { get; private set; } = null!;
    public Choice<SprintfFunctionsSource> SelectedSprintfFunctionsSource { get; private set; } = null!;
    public Config<int> LvMemSizeKilobytes { get; private set; } = null!;
    public Config<int> LvMemPoolExpandSizeKilobytes { get; private set; } = null!;
    public Config<Hex> LvMemAdr { get; private set; } = null!;

    internal LvglMemorySettingsMenu() : base("Memory Settings")
    {
        SelectedMallocFunctionsSource = this.Choice<MallocFunctionsSource>(choice =>
        {
            choice.Prompt("Malloc functions source");
            choice.Default(MallocFunctionsSource.BuiltinMalloc);

            choice.Option(MallocFunctionsSource.BuiltinMalloc, "LV_USE_BUILTIN_MALLOC", "LVGL's built in implementation");

            choice.Option(MallocFunctionsSource.ClibMalloc, "LV_USE_CLIB_MALLOC", "Standard C functions malloc/realloc/free");

            choice.Option(MallocFunctionsSource.MicropythonMalloc, "LV_USE_MICROPYTHON_MALLOC", "MicroPython functions malloc/realloc/free");

            choice.Option(MallocFunctionsSource.RtthreadMalloc, "LV_USE_RTTHREAD_MALLOC", "RTThread functions malloc/realloc/free");

            choice.Option(MallocFunctionsSource.CustomMalloc, "LV_USE_CUSTOM_MALLOC", "Implement the functions externally");
        });

        SelectedStringFunctionsSource = this.Choice<StringFunctionsSource>(choice =>
        {
            choice.Prompt("String functions source");
            choice.Default(StringFunctionsSource.BuiltinString);

            choice.Option(StringFunctionsSource.BuiltinString, "LV_USE_BUILTIN_STRING", "LVGL's built in implementation");

            choice.Option(StringFunctionsSource.ClibString, "LV_USE_CLIB_STRING", "Standard C functions memcpy/memset/strlen/strcpy");

            choice.Option(StringFunctionsSource.CustomString, "LV_USE_CUSTOM_STRING", "Implement the functions externally");
        });

        SelectedSprintfFunctionsSource = this.Choice<SprintfFunctionsSource>(choice =>
        {
            choice.Prompt("Sprintf functions source");
            choice.Default(SprintfFunctionsSource.BuiltinSprintf);

            choice.Option(SprintfFunctionsSource.BuiltinSprintf, "LV_USE_BUILTIN_SPRINTF", "LVGL's built in implementation");

            choice.Option(SprintfFunctionsSource.ClibSprintf, "LV_USE_CLIB_SPRINTF", "Standard C functions vsnprintf");

            choice.Option(SprintfFunctionsSource.CustomSprintf, "LV_USE_CUSTOM_SPRINTF", "Implement the functions externally");
        });

        if (SelectedMallocFunctionsSource.Is(MallocFunctionsSource.BuiltinMalloc))
        {
            LvMemSizeKilobytes = this.Config<int>("LV_MEM_SIZE_KILOBYTES")
                .Prompt("Size of the memory used by `lv_malloc()` in kilobytes (>= 2kB)")
                .Default(64);
        }

        if (SelectedMallocFunctionsSource.Is(MallocFunctionsSource.BuiltinMalloc))
        {
            LvMemPoolExpandSizeKilobytes = this.Config<int>("LV_MEM_POOL_EXPAND_SIZE_KILOBYTES")
                .Prompt("Size of the memory expand for `lv_malloc()` in kilobytes")
                .Default(0);
        }

        if (SelectedMallocFunctionsSource.Is(MallocFunctionsSource.BuiltinMalloc))
        {
            LvMemAdr = this.Config<Hex>("LV_MEM_ADR")
                .Prompt("Address for the memory pool instead of allocating it as a normal array")
                .Default(static () => RuleValue.From("0x0"));
        }
    }
}

internal sealed class LvglHalSettingsMenu : Menu
{
    public Config<int> LvDefRefrPeriod { get; private set; } = null!;
    public Config<int> LvDpiDef { get; private set; } = null!;

    internal LvglHalSettingsMenu() : base("HAL Settings")
    {
        LvDefRefrPeriod = this.Config<int>("LV_DEF_REFR_PERIOD")
            .Prompt("Default refresh period (ms)")
            .Default(33)
            .Help("Default display refresh, input device read and animation step period.");

        LvDpiDef = this.Config<int>("LV_DPI_DEF")
            .Prompt("Default Dots Per Inch (in px/inch)")
            .Default(130)
            .Help("Used to initialize default sizes such as widgets sized, style paddings.\n(Not so important, you can adjust it to modify default sizes and spaces)");
    }
}

internal sealed class LvglOperatingSystemOsMenu : Menu
{
    public enum LvUseOs { None, Pthread, Freertos, CmsisRtos2, Rtthread, Windows, Mqx, Custom }
    public Choice<LvUseOs> SelectedLvUseOs { get; private set; } = null!;
    public Config<int> LvUseOs2 { get; private set; } = null!;
    public Config<string> LvOsCustomInclude { get; private set; } = null!;
    public Config<bool> LvUseFreertosTaskNotify { get; private set; } = null!;

    internal LvglOperatingSystemOsMenu() : base("Operating System (OS)")
    {
        SelectedLvUseOs = this.Choice<LvUseOs>("LV_USE_OS", choice =>
        {
            choice.Prompt("Default operating system to use");
            choice.Default(LvUseOs.None);

            choice.Option(LvUseOs.None, "LV_OS_NONE", "0: NONE");

            choice.Option(LvUseOs.Pthread, "LV_OS_PTHREAD", "1: PTHREAD");

            choice.Option(LvUseOs.Freertos, "LV_OS_FREERTOS", "2: FREERTOS");

            choice.Option(LvUseOs.CmsisRtos2, "LV_OS_CMSIS_RTOS2", "3: CMSIS_RTOS2");

            choice.Option(LvUseOs.Rtthread, "LV_OS_RTTHREAD", "4: RTTHREAD");

            choice.Option(LvUseOs.Windows, "LV_OS_WINDOWS", "5: WINDOWS");

            choice.Option(LvUseOs.Mqx, "LV_OS_MQX", "6: MQX");

            choice.Option(LvUseOs.Custom, "LV_OS_CUSTOM", "255: CUSTOM");
        });

        LvUseOs2 = this.Config<int>("LV_USE_OS")
            .Default(0, when: () => SelectedLvUseOs.Is(LvUseOs.None))
            .Default(1, when: () => SelectedLvUseOs.Is(LvUseOs.Pthread))
            .Default(2, when: () => SelectedLvUseOs.Is(LvUseOs.Freertos))
            .Default(3, when: () => SelectedLvUseOs.Is(LvUseOs.CmsisRtos2))
            .Default(4, when: () => SelectedLvUseOs.Is(LvUseOs.Rtthread))
            .Default(5, when: () => SelectedLvUseOs.Is(LvUseOs.Windows))
            .Default(6, when: () => SelectedLvUseOs.Is(LvUseOs.Mqx))
            .Default(255, when: () => SelectedLvUseOs.Is(LvUseOs.Custom));

        if (SelectedLvUseOs.Is(LvUseOs.Custom))
        {
            LvOsCustomInclude = this.Config<string>("LV_OS_CUSTOM_INCLUDE")
                .Prompt("Custom OS include header")
                .Default("stdint.h");
        }

        if (SelectedLvUseOs.Is(LvUseOs.Freertos))
        {
            LvUseFreertosTaskNotify = this.Config<bool>("LV_USE_FREERTOS_TASK_NOTIFY")
                .Prompt("Use RTOS task with a direct notification for synchronization")
                .Default(true)
                .Help("Unblocking an RTOS task with a direct notification is 45% faster and uses less RAM\nthan unblocking a task using an intermediary object such as a binary semaphore.\nRTOS task notifications can only be used when there is only one task that can be the recipient of the event.");
        }
    }
}

internal sealed class LvglRenderingConfigurationMenu : Menu
{
    public enum LvUseDrawSwAsm { None, Neon, Helium, Custom }
    public Config<int> LvDrawBufStrideAlign { get; private set; } = null!;
    public Config<int> LvDrawBufAlign { get; private set; } = null!;
    public Config<bool> LvDrawTransformUseMatrix { get; private set; } = null!;
    public Config<int> LvDrawLayerSimpleBufSize { get; private set; } = null!;
    public Config<int> LvDrawThreadStackSize { get; private set; } = null!;
    public Config<bool> LvUseDrawSw { get; private set; } = null!;
    public Config<bool> LvDrawSwSupportRgb565 { get; private set; } = null!;
    public Config<bool> LvDrawSwSupportRgb565a8 { get; private set; } = null!;
    public Config<bool> LvDrawSwSupportRgb888 { get; private set; } = null!;
    public Config<bool> LvDrawSwSupportXrgb8888 { get; private set; } = null!;
    public Config<bool> LvDrawSwSupportArgb8888 { get; private set; } = null!;
    public Config<bool> LvDrawSwSupportL8 { get; private set; } = null!;
    public Config<bool> LvDrawSwSupportAl88 { get; private set; } = null!;
    public Config<bool> LvDrawSwSupportA8 { get; private set; } = null!;
    public Config<bool> LvDrawSwSupportI1 { get; private set; } = null!;
    public Config<int> LvDrawSwDrawUnitCnt { get; private set; } = null!;
    public Config<bool> LvUseDrawArm2dSync { get; private set; } = null!;
    public Config<bool> LvUseNativeHeliumAsm { get; private set; } = null!;
    public Config<bool> LvDrawSwComplex { get; private set; } = null!;
    public Config<bool> LvUseDrawSwComplexGradients { get; private set; } = null!;
    public Config<int> LvDrawSwShadowCacheSize { get; private set; } = null!;
    public Config<int> LvDrawSwCircleCacheSize { get; private set; } = null!;
    public Choice<LvUseDrawSwAsm> SelectedLvUseDrawSwAsm { get; private set; } = null!;
    public Config<int> LvUseDrawSwAsm2 { get; private set; } = null!;
    public Config<string> LvDrawSwAsmCustomInclude { get; private set; } = null!;
    public Config<bool> LvUseDrawVglite { get; private set; } = null!;
    public Config<bool> LvUseVgliteBlitSplit { get; private set; } = null!;
    public Config<bool> LvUseVgliteDrawThread { get; private set; } = null!;
    public Config<bool> LvUseVgliteDrawAsync { get; private set; } = null!;
    public Config<bool> LvUseVgliteAssert { get; private set; } = null!;
    public Config<bool> LvUseDrawPxp { get; private set; } = null!;
    public Config<bool> LvUsePxpDrawThread { get; private set; } = null!;
    public Config<bool> LvUsePxpAssert { get; private set; } = null!;
    public Config<bool> LvUseDrawDave2d { get; private set; } = null!;
    public Config<bool> LvUseDrawSdl { get; private set; } = null!;
    public Config<bool> LvUseDrawVgLite { get; private set; } = null!;
    public Config<bool> LvVgLiteUseGpuInit { get; private set; } = null!;
    public Config<bool> LvVgLiteUseAssert { get; private set; } = null!;
    public Config<int> LvVgLiteFlushMaxCount { get; private set; } = null!;
    public Config<bool> LvVgLiteUseBoxShadow { get; private set; } = null!;
    public Config<int> LvVgLiteGradCacheCnt { get; private set; } = null!;
    public Config<int> LvVgLiteStrokeCacheCnt { get; private set; } = null!;
    public Config<bool> LvUseVectorGraphic { get; private set; } = null!;

    internal LvglRenderingConfigurationMenu() : base("Rendering Configuration")
    {
        LvDrawBufStrideAlign = this.Config<int>("LV_DRAW_BUF_STRIDE_ALIGN")
            .Prompt("Buffer stride alignment")
            .Default(1)
            .Help("Align the stride of all layers and images to this bytes.");

        LvDrawBufAlign = this.Config<int>("LV_DRAW_BUF_ALIGN")
            .Prompt("Buffer address alignment")
            .Default(4)
            .Help("Align the start address of draw_buf addresses to this bytes.");

        if (Symbols.LvUseMatrix.Value)
        {
            LvDrawTransformUseMatrix = this.Config<bool>("LV_DRAW_TRANSFORM_USE_MATRIX")
                .Prompt("Using matrix for transformations")
                .Default(false)
                .Help("Requirements: The rendering engine needs to support 3x3 matrix transformations.");
        }

        if (Symbols.LvUseDrawSw.Value)
        {
            LvDrawLayerSimpleBufSize = this.Config<int>("LV_DRAW_LAYER_SIMPLE_BUF_SIZE")
                .Prompt("Optimal size to buffer the widget with opacity")
                .Default(24576)
                .Help("If a widget has `style_opa < 255` (not `bg_opa`, `text_opa` etc) or not NORMAL blend mode\nit is buffered into a \"simple\" layer before rendering. The widget can be buffered in smaller chunks.\n\"Transformed layers\" (if `transform_angle/zoom` are set) use larger buffers and can't be drawn in chunks.");
        }

        if (Symbols.LvUseOs.Raw > RuleValue.From("0"))
        {
            LvDrawThreadStackSize = this.Config<int>("LV_DRAW_THREAD_STACK_SIZE")
                .Prompt("Stack size of draw thread in bytes")
                .Default(8192)
                .Help("If FreeType or ThorVG is enabled, it is recommended to set it to 32KB or more.");
        }

        LvUseDrawSw = this.Config<bool>("LV_USE_DRAW_SW")
            .Prompt("Enable software rendering")
            .Default(true)
            .Help("Required to draw anything on the screen.");

        if (LvUseDrawSw.Value)
        {
            LvDrawSwSupportRgb565 = this.Config<bool>("LV_DRAW_SW_SUPPORT_RGB565")
                .Prompt("Enable support for RGB565 color format")
                .Default(true);
        }

        if (LvUseDrawSw.Value)
        {
            LvDrawSwSupportRgb565a8 = this.Config<bool>("LV_DRAW_SW_SUPPORT_RGB565A8")
                .Prompt("Enable support for RGB565A8 color format")
                .Default(true);
        }

        if (LvUseDrawSw.Value)
        {
            LvDrawSwSupportRgb888 = this.Config<bool>("LV_DRAW_SW_SUPPORT_RGB888")
                .Prompt("Enable support for RGB888 color format")
                .Default(true);
        }

        if (LvUseDrawSw.Value)
        {
            LvDrawSwSupportXrgb8888 = this.Config<bool>("LV_DRAW_SW_SUPPORT_XRGB8888")
                .Prompt("Enable support for XRGB8888 color format")
                .Default(true);
        }

        if (LvUseDrawSw.Value)
        {
            LvDrawSwSupportArgb8888 = this.Config<bool>("LV_DRAW_SW_SUPPORT_ARGB8888")
                .Prompt("Enable support for ARGB8888 color format")
                .Default(true);
        }

        if (LvUseDrawSw.Value)
        {
            LvDrawSwSupportL8 = this.Config<bool>("LV_DRAW_SW_SUPPORT_L8")
                .Prompt("Enable support for L8 color format")
                .Default(true);
        }

        if (LvUseDrawSw.Value)
        {
            LvDrawSwSupportAl88 = this.Config<bool>("LV_DRAW_SW_SUPPORT_AL88")
                .Prompt("Enable support for AL88 color format")
                .Default(true);
        }

        if (LvUseDrawSw.Value)
        {
            LvDrawSwSupportA8 = this.Config<bool>("LV_DRAW_SW_SUPPORT_A8")
                .Prompt("Enable support for A8 color format")
                .Default(true);
        }

        if (LvUseDrawSw.Value)
        {
            LvDrawSwSupportI1 = this.Config<bool>("LV_DRAW_SW_SUPPORT_I1")
                .Prompt("Enable support for I1 color format")
                .Default(true);
        }

        if (LvUseDrawSw.Value)
        {
            LvDrawSwDrawUnitCnt = this.Config<int>("LV_DRAW_SW_DRAW_UNIT_CNT")
                .Prompt("Number of draw units")
                .Default(1)
                .Help("> 1 requires an operating system enabled in `LV_USE_OS`\n> 1 means multiply threads will render the screen in parallel");
        }

        if (LvUseDrawSw.Value)
        {
            LvUseDrawArm2dSync = this.Config<bool>("LV_USE_DRAW_ARM2D_SYNC")
                .Prompt("Enable Arm's 2D image processing library (Arm-2D) for all Cortex-M processors")
                .Default(false)
                .Help("Must deploy arm-2d library to your project and add include PATH for \"arm_2d.h\".");
        }

        if (LvUseDrawSw.Value)
        {
            LvUseNativeHeliumAsm = this.Config<bool>("LV_USE_NATIVE_HELIUM_ASM")
                .Prompt("Enable native helium assembly")
                .Default(false)
                .Help("Disabling this allows arm2d to work on its own (for testing only)");
        }

        if (LvUseDrawSw.Value)
        {
            LvDrawSwComplex = this.Config<bool>("LV_DRAW_SW_COMPLEX")
                .Prompt("Enable complex draw engine")
                .Default(true)
                .Help("0: use a simple renderer capable of drawing only simple rectangles with gradient, images, texts, and straight lines only,\n1: use a complex renderer capable of drawing rounded corners, shadow, skew lines, and arcs too.");
        }

        if (LvUseDrawSw.Value)
        {
            LvUseDrawSwComplexGradients = this.Config<bool>("LV_USE_DRAW_SW_COMPLEX_GRADIENTS")
                .Prompt("Enable drawing complex gradients in software")
                .Default(false)
                .Help("0: do not enable complex gradients\n1: enable complex gradients (linear at an angle, radial or conical)");
        }

        if (LvDrawSwComplex.Value)
        {
            LvDrawSwShadowCacheSize = this.Config<int>("LV_DRAW_SW_SHADOW_CACHE_SIZE")
                .Prompt("Allow buffering some shadow calculation")
                .Default(0)
                .Help("LV_DRAW_SW_SHADOW_CACHE_SIZE is the max shadow size to buffer, where\nshadow size is `shadow_width + radius`.\nCaching has LV_DRAW_SW_SHADOW_CACHE_SIZE^2 RAM cost.");
        }

        if (LvDrawSwComplex.Value)
        {
            LvDrawSwCircleCacheSize = this.Config<int>("LV_DRAW_SW_CIRCLE_CACHE_SIZE")
                .Prompt("Set number of maximally cached circle data")
                .Default(4)
                .Help("The circumference of 1/4 circle are saved for anti-aliasing\nradius * 4 bytes are used per circle (the most often used\nradiuses are saved).\nSet to 0 to disable caching.");
        }

        if (LvUseDrawSw.Value)
        {
            SelectedLvUseDrawSwAsm = this.Choice<LvUseDrawSwAsm>("LV_USE_DRAW_SW_ASM", choice =>
            {
                choice.Prompt("Asm mode in sw draw");
                choice.Default(LvUseDrawSwAsm.None);
                choice.Help("ASM mode to be used");

                choice.Option(LvUseDrawSwAsm.None, "LV_DRAW_SW_ASM_NONE", "0: NONE");

                choice.Option(LvUseDrawSwAsm.Neon, "LV_DRAW_SW_ASM_NEON", "1: NEON");

                choice.Option(LvUseDrawSwAsm.Helium, "LV_DRAW_SW_ASM_HELIUM", "2: HELIUM");

                choice.Option(LvUseDrawSwAsm.Custom, "LV_DRAW_SW_ASM_CUSTOM", "255: CUSTOM");
            });
        }

        LvUseDrawSwAsm2 = this.Config<int>("LV_USE_DRAW_SW_ASM")
            .Default(0, when: () => SelectedLvUseDrawSwAsm.Is(LvUseDrawSwAsm.None))
            .Default(1, when: () => SelectedLvUseDrawSwAsm.Is(LvUseDrawSwAsm.Neon))
            .Default(2, when: () => SelectedLvUseDrawSwAsm.Is(LvUseDrawSwAsm.Helium))
            .Default(255, when: () => SelectedLvUseDrawSwAsm.Is(LvUseDrawSwAsm.Custom));

        if (SelectedLvUseDrawSwAsm.Is(LvUseDrawSwAsm.Custom))
        {
            LvDrawSwAsmCustomInclude = this.Config<string>("LV_DRAW_SW_ASM_CUSTOM_INCLUDE")
                .Prompt("Set the custom asm include file")
                .Default("");
        }

        LvUseDrawVglite = this.Config<bool>("LV_USE_DRAW_VGLITE")
            .Prompt("Use NXP's VG-Lite GPU on iMX RTxxx platforms")
            .Default(false);

        if (LvUseDrawVglite.Value)
        {
            LvUseVgliteBlitSplit = this.Config<bool>("LV_USE_VGLITE_BLIT_SPLIT")
                .Prompt("Enable blit quality degradation workaround recommended for screen's dimension > 352 pixels")
                .Default(false);
        }

        if ((RuleValue)(LvUseDrawVglite.Value) & Symbols.LvUseOs.Raw > RuleValue.From("0"))
        {
            LvUseVgliteDrawThread = this.Config<bool>("LV_USE_VGLITE_DRAW_THREAD")
                .Prompt("Use additional draw thread for VG-Lite processing")
                .Default(true);
        }

        if (LvUseVgliteDrawThread.Value)
        {
            LvUseVgliteDrawAsync = this.Config<bool>("LV_USE_VGLITE_DRAW_ASYNC")
                .Prompt("Enable VGLite draw async")
                .Default(true)
                .Help("Queue multiple tasks and flash them once to the GPU. The task ready state will be send asynchronous to dispatcher.");
        }

        if (LvUseDrawVglite.Value)
        {
            LvUseVgliteAssert = this.Config<bool>("LV_USE_VGLITE_ASSERT")
                .Prompt("Enable VGLite asserts")
                .Default(false);
        }

        LvUseDrawPxp = this.Config<bool>("LV_USE_DRAW_PXP")
            .Prompt("Use NXP's PXP on iMX RTxxx platforms")
            .Default(false);

        if ((RuleValue)(LvUseDrawPxp.Value) & Symbols.LvUseOs.Raw > RuleValue.From("0"))
        {
            LvUsePxpDrawThread = this.Config<bool>("LV_USE_PXP_DRAW_THREAD")
                .Prompt("Use additional draw thread for PXP processing")
                .Default(true);
        }

        if (LvUseDrawPxp.Value)
        {
            LvUsePxpAssert = this.Config<bool>("LV_USE_PXP_ASSERT")
                .Prompt("Enable PXP asserts")
                .Default(false);
        }

        LvUseDrawDave2d = this.Config<bool>("LV_USE_DRAW_DAVE2D")
            .Prompt("Use Renesas Dave2D on RA platforms")
            .Default(false);

        LvUseDrawSdl = this.Config<bool>("LV_USE_DRAW_SDL")
            .Prompt("Draw using cached SDL textures")
            .Default(false)
            .Help("Uses SDL renderer API");

        LvUseDrawVgLite = this.Config<bool>("LV_USE_DRAW_VG_LITE")
            .Prompt("Use VG-Lite GPU")
            .Default(false);
        if (Symbols.LvUseDrawVgLite.Value)
        {
            Symbols.LvUseMatrix.Value = true;
        }

        if (LvUseDrawVgLite.Value)
        {
            LvVgLiteUseGpuInit = this.Config<bool>("LV_VG_LITE_USE_GPU_INIT")
                .Prompt("Enable VG-Lite custom external 'gpu_init()' function")
                .Default(false);
        }

        if (LvUseDrawVgLite.Value)
        {
            LvVgLiteUseAssert = this.Config<bool>("LV_VG_LITE_USE_ASSERT")
                .Prompt("Enable VG-Lite assert")
                .Default(false);
        }

        if (LvUseDrawVgLite.Value)
        {
            LvVgLiteFlushMaxCount = this.Config<int>("LV_VG_LITE_FLUSH_MAX_COUNT")
                .Prompt("VG-Lite flush commit trigger threshold")
                .Default(8)
                .Help("GPU will try to batch these many draw tasks");
        }

        if (LvUseDrawVgLite.Value)
        {
            LvVgLiteUseBoxShadow = this.Config<bool>("LV_VG_LITE_USE_BOX_SHADOW")
                .Prompt("Enable border to simulate shadow")
                .Default(false)
                .Help("which usually improves performance,\nbut does not guarantee the same rendering quality as the software.");
        }

        if (LvUseDrawVgLite.Value)
        {
            LvVgLiteGradCacheCnt = this.Config<int>("LV_VG_LITE_GRAD_CACHE_CNT")
                .Prompt("VG-Lite gradient maximum cache number.")
                .Default(32)
                .Help("The memory usage of a single gradient:\n        linear: 4K bytes.\n        radial: radius * 4K bytes.");
        }

        if (LvUseDrawVgLite.Value)
        {
            LvVgLiteStrokeCacheCnt = this.Config<int>("LV_VG_LITE_STROKE_CACHE_CNT")
                .Prompt("VG-Lite stroke maximum cache number.")
                .Default(32);
        }

        LvUseVectorGraphic = this.Config<bool>("LV_USE_VECTOR_GRAPHIC")
            .Prompt("Use Vector Graphic APIs")
            .Default(false)
            .Help("Enable drawing support vector graphic APIs.");
        if (Symbols.LvUseVectorGraphic.Value)
        {
            Symbols.LvUseMatrix.Value = true;
        }
    }
}

internal sealed class LvglFeatureConfigurationMenu : Menu
{
    public LvglLoggingMenu Logging { get; private set; } = null!;
    public LvglAssertsMenu Asserts { get; private set; } = null!;
    public LvglDebugMenu Debug { get; private set; } = null!;
    public LvglOthersMenu2 Others { get; private set; } = null!;

    internal LvglFeatureConfigurationMenu() : base("Feature Configuration")
    {
        Logging = this.Add(new LvglLoggingMenu());

        Asserts = this.Add(new LvglAssertsMenu());

        Debug = this.Add(new LvglDebugMenu());

        Others = this.Add(new LvglOthersMenu2());
    }
}

internal sealed class LvglCompilerSettingsMenu : Menu
{
    public Config<bool> LvBigEndianSystem { get; private set; } = null!;
    public Config<int> LvAttributeMemAlignSize { get; private set; } = null!;
    public Config<bool> LvAttributeFastMemUseIram { get; private set; } = null!;
    public Config<bool> LvUseFloat { get; private set; } = null!;
    public Config<bool> LvUseMatrix { get; private set; } = null!;
    public Config<bool> LvUsePrivateApi { get; private set; } = null!;

    internal LvglCompilerSettingsMenu() : base("Compiler Settings")
    {
        LvBigEndianSystem = this.Config<bool>("LV_BIG_ENDIAN_SYSTEM")
            .Prompt("For big endian systems set to 1");

        LvAttributeMemAlignSize = this.Config<int>("LV_ATTRIBUTE_MEM_ALIGN_SIZE")
            .Prompt("Required alignment size for buffers")
            .Default(1);

        LvAttributeFastMemUseIram = this.Config<bool>("LV_ATTRIBUTE_FAST_MEM_USE_IRAM")
            .Prompt("Set IRAM as LV_ATTRIBUTE_FAST_MEM")
            .Help("Set this option to configure IRAM as LV_ATTRIBUTE_FAST_MEM");

        LvUseFloat = this.Config<bool>("LV_USE_FLOAT")
            .Prompt("Use float as lv_value_precise_t")
            .Default(false);

        LvUseMatrix = this.Config<bool>("LV_USE_MATRIX")
            .Prompt("Enable matrix support")
            .Default(false);
        if (Symbols.LvUseMatrix.Value)
        {
            Symbols.LvUseFloat.Value = true;
        }

        LvUsePrivateApi = this.Config<bool>("LV_USE_PRIVATE_API")
            .Prompt("Include `lvgl_private.h` in `lvgl.h` to access internal data and functions by default")
            .Default(false);
    }
}

internal sealed class LvglFontUsageMenu : Menu
{
    public enum LvFontDefault { Montserrat8, Montserrat10, Montserrat12, Montserrat14, Montserrat16, Montserrat18, Montserrat20, Montserrat22, Montserrat24, Montserrat26, Montserrat28, Montserrat30, Montserrat32, Montserrat34, Montserrat36, Montserrat38, Montserrat40, Montserrat42, Montserrat44, Montserrat46, Montserrat48, Montserrat28Compressed, Dejavu16PersianHebrew, Simsun14Cjk, Simsun16Cjk, Unscii8, Unscii16 }
    public LvglEnableBuiltInFontsMenu EnableBuiltInFonts { get; private set; } = null!;
    public Choice<LvFontDefault> SelectedLvFontDefault { get; private set; } = null!;
    public Config<bool> LvFontFmtTxtLarge { get; private set; } = null!;
    public Config<bool> LvUseFontCompressed { get; private set; } = null!;
    public Config<bool> LvUseFontPlaceholder { get; private set; } = null!;

    internal LvglFontUsageMenu() : base("Font Usage")
    {
        EnableBuiltInFonts = this.Add(new LvglEnableBuiltInFontsMenu());

        SelectedLvFontDefault = this.Choice<LvFontDefault>("LV_FONT_DEFAULT", choice =>
        {
            choice.Prompt("Select theme default title font");
            choice.Default(LvFontDefault.Montserrat14, when: static () => !Symbols.LvConfMinimal.Value);
            choice.Default(LvFontDefault.Unscii8, when: static () => Symbols.LvConfMinimal.Value);
            choice.Help("Select theme default title font");

            choice.Option(LvFontDefault.Montserrat8, "LV_FONT_DEFAULT_MONTSERRAT_8", "Montserrat 8");
            if (choice.Is(LvFontDefault.Montserrat8))
            {
                Symbols.LvFontMontserrat8.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat10, "LV_FONT_DEFAULT_MONTSERRAT_10", "Montserrat 10");
            if (choice.Is(LvFontDefault.Montserrat10))
            {
                Symbols.LvFontMontserrat10.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat12, "LV_FONT_DEFAULT_MONTSERRAT_12", "Montserrat 12");
            if (choice.Is(LvFontDefault.Montserrat12))
            {
                Symbols.LvFontMontserrat12.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat14, "LV_FONT_DEFAULT_MONTSERRAT_14", "Montserrat 14");
            if (choice.Is(LvFontDefault.Montserrat14))
            {
                Symbols.LvFontMontserrat14.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat16, "LV_FONT_DEFAULT_MONTSERRAT_16", "Montserrat 16");
            if (choice.Is(LvFontDefault.Montserrat16))
            {
                Symbols.LvFontMontserrat16.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat18, "LV_FONT_DEFAULT_MONTSERRAT_18", "Montserrat 18");
            if (choice.Is(LvFontDefault.Montserrat18))
            {
                Symbols.LvFontMontserrat18.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat20, "LV_FONT_DEFAULT_MONTSERRAT_20", "Montserrat 20");
            if (choice.Is(LvFontDefault.Montserrat20))
            {
                Symbols.LvFontMontserrat20.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat22, "LV_FONT_DEFAULT_MONTSERRAT_22", "Montserrat 22");
            if (choice.Is(LvFontDefault.Montserrat22))
            {
                Symbols.LvFontMontserrat22.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat24, "LV_FONT_DEFAULT_MONTSERRAT_24", "Montserrat 24");
            if (choice.Is(LvFontDefault.Montserrat24))
            {
                Symbols.LvFontMontserrat24.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat26, "LV_FONT_DEFAULT_MONTSERRAT_26", "Montserrat 26");
            if (choice.Is(LvFontDefault.Montserrat26))
            {
                Symbols.LvFontMontserrat26.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat28, "LV_FONT_DEFAULT_MONTSERRAT_28", "Montserrat 28");
            if (choice.Is(LvFontDefault.Montserrat28))
            {
                Symbols.LvFontMontserrat28.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat30, "LV_FONT_DEFAULT_MONTSERRAT_30", "Montserrat 30");
            if (choice.Is(LvFontDefault.Montserrat30))
            {
                Symbols.LvFontMontserrat30.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat32, "LV_FONT_DEFAULT_MONTSERRAT_32", "Montserrat 32");
            if (choice.Is(LvFontDefault.Montserrat32))
            {
                Symbols.LvFontMontserrat32.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat34, "LV_FONT_DEFAULT_MONTSERRAT_34", "Montserrat 34");
            if (choice.Is(LvFontDefault.Montserrat34))
            {
                Symbols.LvFontMontserrat34.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat36, "LV_FONT_DEFAULT_MONTSERRAT_36", "Montserrat 36");
            if (choice.Is(LvFontDefault.Montserrat36))
            {
                Symbols.LvFontMontserrat36.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat38, "LV_FONT_DEFAULT_MONTSERRAT_38", "Montserrat 38");
            if (choice.Is(LvFontDefault.Montserrat38))
            {
                Symbols.LvFontMontserrat38.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat40, "LV_FONT_DEFAULT_MONTSERRAT_40", "Montserrat 40");
            if (choice.Is(LvFontDefault.Montserrat40))
            {
                Symbols.LvFontMontserrat40.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat42, "LV_FONT_DEFAULT_MONTSERRAT_42", "Montserrat 42");
            if (choice.Is(LvFontDefault.Montserrat42))
            {
                Symbols.LvFontMontserrat42.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat44, "LV_FONT_DEFAULT_MONTSERRAT_44", "Montserrat 44");
            if (choice.Is(LvFontDefault.Montserrat44))
            {
                Symbols.LvFontMontserrat44.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat46, "LV_FONT_DEFAULT_MONTSERRAT_46", "Montserrat 46");
            if (choice.Is(LvFontDefault.Montserrat46))
            {
                Symbols.LvFontMontserrat46.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat48, "LV_FONT_DEFAULT_MONTSERRAT_48", "Montserrat 48");
            if (choice.Is(LvFontDefault.Montserrat48))
            {
                Symbols.LvFontMontserrat48.Value = true;
            }

            choice.Option(LvFontDefault.Montserrat28Compressed, "LV_FONT_DEFAULT_MONTSERRAT_28_COMPRESSED", "Montserrat 28 compressed");
            if (choice.Is(LvFontDefault.Montserrat28Compressed))
            {
                Symbols.LvFontMontserrat28Compressed.Value = true;
            }

            choice.Option(LvFontDefault.Dejavu16PersianHebrew, "LV_FONT_DEFAULT_DEJAVU_16_PERSIAN_HEBREW", "Dejavu 16 Persian, Hebrew, Arabic letters");
            if (choice.Is(LvFontDefault.Dejavu16PersianHebrew))
            {
                Symbols.LvFontDejavu16PersianHebrew.Value = true;
            }

            choice.Option(LvFontDefault.Simsun14Cjk, "LV_FONT_DEFAULT_SIMSUN_14_CJK", "Simsun 14 CJK");
            if (choice.Is(LvFontDefault.Simsun14Cjk))
            {
                Symbols.LvFontSimsun14Cjk.Value = true;
            }

            choice.Option(LvFontDefault.Simsun16Cjk, "LV_FONT_DEFAULT_SIMSUN_16_CJK", "Simsun 16 CJK");
            if (choice.Is(LvFontDefault.Simsun16Cjk))
            {
                Symbols.LvFontSimsun16Cjk.Value = true;
            }

            choice.Option(LvFontDefault.Unscii8, "LV_FONT_DEFAULT_UNSCII_8", "UNSCII 8 (Perfect monospace font)");
            if (choice.Is(LvFontDefault.Unscii8))
            {
                Symbols.LvFontUnscii8.Value = true;
            }

            choice.Option(LvFontDefault.Unscii16, "LV_FONT_DEFAULT_UNSCII_16", "UNSCII 16 (Perfect monospace font)");
            if (choice.Is(LvFontDefault.Unscii16))
            {
                Symbols.LvFontUnscii16.Value = true;
            }
        });

        LvFontFmtTxtLarge = this.Config<bool>("LV_FONT_FMT_TXT_LARGE")
            .Prompt("Enable it if you have fonts with a lot of characters")
            .Help("The limit depends on the font size, font face and format\nbut with > 10,000 characters if you see issues probably you\nneed to enable it.");

        LvUseFontCompressed = this.Config<bool>("LV_USE_FONT_COMPRESSED")
            .Prompt("Sets support for compressed fonts");

        LvUseFontPlaceholder = this.Config<bool>("LV_USE_FONT_PLACEHOLDER")
            .Prompt("Enable drawing placeholders when glyph dsc is not found")
            .Default(true);
    }
}

internal sealed class LvglTextSettingsMenu : Menu
{
    public enum LvTxtEnc { Utf8, Ascii }
    public enum SetTheDefaultBidiDirection { Ltr, Rtl, Auto }
    public Choice<LvTxtEnc> SelectedLvTxtEnc { get; private set; } = null!;
    public Config<string> LvTxtBreakChars { get; private set; } = null!;
    public Config<int> LvTxtLineBreakLongLen { get; private set; } = null!;
    public Config<int> LvTxtLineBreakLongPreMinLen { get; private set; } = null!;
    public Config<int> LvTxtLineBreakLongPostMinLen { get; private set; } = null!;
    public Config<bool> LvUseBidi { get; private set; } = null!;
    public Choice<SetTheDefaultBidiDirection> SelectedSetTheDefaultBidiDirection { get; private set; } = null!;
    public Config<bool> LvUseArabicPersianChars { get; private set; } = null!;

    internal LvglTextSettingsMenu() : base("Text Settings")
    {
        SelectedLvTxtEnc = this.Choice<LvTxtEnc>("LV_TXT_ENC", choice =>
        {
            choice.Prompt("Select a character encoding for strings");
            choice.Help("Select a character encoding for strings. Your IDE or editor should have the same character encoding.");
            choice.Default(LvTxtEnc.Utf8, when: static () => !Symbols.LvConfMinimal.Value);
            choice.Default(LvTxtEnc.Ascii, when: static () => Symbols.LvConfMinimal.Value);

            choice.Option(LvTxtEnc.Utf8, "LV_TXT_ENC_UTF8", "UTF8");

            choice.Option(LvTxtEnc.Ascii, "LV_TXT_ENC_ASCII", "ASCII");
        });

        LvTxtBreakChars = this.Config<string>("LV_TXT_BREAK_CHARS")
            .Prompt("Can break (wrap) texts on these chars")
            .Default(" ,.;:-_)}");

        LvTxtLineBreakLongLen = this.Config<int>("LV_TXT_LINE_BREAK_LONG_LEN")
            .Prompt("Line break long length")
            .Default(0)
            .Help("If a word is at least this long, will break wherever 'prettiest'.\nTo disable, set to a value <= 0.");

        if (Symbols.LvTxtLineBreakLongLen.Raw > RuleValue.From("0"))
        {
            LvTxtLineBreakLongPreMinLen = this.Config<int>("LV_TXT_LINE_BREAK_LONG_PRE_MIN_LEN")
                .Prompt("Min num chars before break")
                .Default(3)
                .Help("Minimum number of characters in a long word to put on a line before a break.");
        }

        if (Symbols.LvTxtLineBreakLongLen.Raw > RuleValue.From("0"))
        {
            LvTxtLineBreakLongPostMinLen = this.Config<int>("LV_TXT_LINE_BREAK_LONG_POST_MIN_LEN")
                .Prompt("Min num chars after break")
                .Default(3)
                .Help("Minimum number of characters in a long word to put on a line after a break");
        }

        LvUseBidi = this.Config<bool>("LV_USE_BIDI")
            .Prompt("Support bidirectional texts")
            .Help("Allows mixing Left-to-Right and Right-to-Left texts.\nThe direction will be processed according to the Unicode Bidirectional Algorithm:\nhttps://www.w3.org/International/articles/inline-bidi-markup/uba-basics");

        if (LvUseBidi.Value)
        {
            SelectedSetTheDefaultBidiDirection = this.Choice<SetTheDefaultBidiDirection>(choice =>
            {
                choice.Prompt("Set the default BIDI direction");
                choice.Default(SetTheDefaultBidiDirection.Auto);

                choice.Option(SetTheDefaultBidiDirection.Ltr, "LV_BIDI_DIR_LTR", "Left-to-Right");

                choice.Option(SetTheDefaultBidiDirection.Rtl, "LV_BIDI_DIR_RTL", "Right-to-Left");

                choice.Option(SetTheDefaultBidiDirection.Auto, "LV_BIDI_DIR_AUTO", "Detect texts base direction");
            });
        }

        LvUseArabicPersianChars = this.Config<bool>("LV_USE_ARABIC_PERSIAN_CHARS")
            .Prompt("Enable Arabic/Persian processing")
            .Help("In these languages characters should be replaced with\nanother form based on their position in the text.");
    }
}

internal sealed class LvglWidgetUsageMenu : Menu
{
    public Config<bool> LvWidgetsHasDefaultValue { get; private set; } = null!;
    public Config<bool> LvUseAnimimg { get; private set; } = null!;
    public Config<bool> LvUseArc { get; private set; } = null!;
    public Config<bool> LvUseBar { get; private set; } = null!;
    public Config<bool> LvUseButton { get; private set; } = null!;
    public Config<bool> LvUseButtonmatrix { get; private set; } = null!;
    public Config<bool> LvUseCalendar { get; private set; } = null!;
    public Config<bool> LvCalendarWeekStartsMonday { get; private set; } = null!;
    public Config<bool> LvUseCalendarHeaderArrow { get; private set; } = null!;
    public Config<bool> LvUseCalendarHeaderDropdown { get; private set; } = null!;
    public Config<bool> LvUseCalendarChinese { get; private set; } = null!;
    public Config<bool> LvUseCanvas { get; private set; } = null!;
    public Config<bool> LvUseChart { get; private set; } = null!;
    public Config<bool> LvUseCheckbox { get; private set; } = null!;
    public Config<bool> LvUseDropdown { get; private set; } = null!;
    public Config<bool> LvUseImage { get; private set; } = null!;
    public Config<bool> LvUseImagebutton { get; private set; } = null!;
    public Config<bool> LvUseKeyboard { get; private set; } = null!;
    public Config<bool> LvUseLabel { get; private set; } = null!;
    public Config<bool> LvLabelTextSelection { get; private set; } = null!;
    public Config<bool> LvLabelLongTxtHint { get; private set; } = null!;
    public Config<int> LvLabelWaitCharCount { get; private set; } = null!;
    public Config<bool> LvUseLed { get; private set; } = null!;
    public Config<bool> LvUseLine { get; private set; } = null!;
    public Config<bool> LvUseList { get; private set; } = null!;
    public Config<bool> LvUseLottie { get; private set; } = null!;
    public Config<bool> LvUseMenu { get; private set; } = null!;
    public Config<bool> LvUseMsgbox { get; private set; } = null!;
    public Config<bool> LvUseRoller { get; private set; } = null!;
    public Config<bool> LvUseScale { get; private set; } = null!;
    public Config<bool> LvUseSlider { get; private set; } = null!;
    public Config<bool> LvUseSpan { get; private set; } = null!;
    public Config<int> LvSpanSnippetStackSize { get; private set; } = null!;
    public Config<bool> LvUseSpinbox { get; private set; } = null!;
    public Config<bool> LvUseSpinner { get; private set; } = null!;
    public Config<bool> LvUseSwitch { get; private set; } = null!;
    public Config<bool> LvUseTextarea { get; private set; } = null!;
    public Config<int> LvTextareaDefPwdShowTime { get; private set; } = null!;
    public Config<bool> LvUseTable { get; private set; } = null!;
    public Config<bool> LvUseTabview { get; private set; } = null!;
    public Config<bool> LvUseTileview { get; private set; } = null!;
    public Config<bool> LvUseWin { get; private set; } = null!;

    internal LvglWidgetUsageMenu() : base("Widget Usage")
    {
        LvWidgetsHasDefaultValue = this.Config<bool>("LV_WIDGETS_HAS_DEFAULT_VALUE")
            .Prompt("Widgets has default value")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseAnimimg = this.Config<bool>("LV_USE_ANIMIMG")
            .Prompt("Anim image")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseArc = this.Config<bool>("LV_USE_ARC")
            .Prompt("Arc")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseBar = this.Config<bool>("LV_USE_BAR")
            .Prompt("Bar")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseButton = this.Config<bool>("LV_USE_BUTTON")
            .Prompt("Button")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseButtonmatrix = this.Config<bool>("LV_USE_BUTTONMATRIX")
            .Prompt("Button matrix")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseCalendar = this.Config<bool>("LV_USE_CALENDAR")
            .Prompt("Calendar")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        if (LvUseCalendar.Value)
        {
            LvCalendarWeekStartsMonday = this.Config<bool>("LV_CALENDAR_WEEK_STARTS_MONDAY")
                .Prompt("Calendar week starts monday");
        }

        if (LvUseCalendar.Value)
        {
            LvUseCalendarHeaderArrow = this.Config<bool>("LV_USE_CALENDAR_HEADER_ARROW")
                .Prompt("Use calendar header arrow")
                .Default(true);
        }

        if (LvUseCalendar.Value)
        {
            LvUseCalendarHeaderDropdown = this.Config<bool>("LV_USE_CALENDAR_HEADER_DROPDOWN")
                .Prompt("Use calendar header dropdown")
                .Default(true);
        }

        if (LvUseCalendar.Value)
        {
            LvUseCalendarChinese = this.Config<bool>("LV_USE_CALENDAR_CHINESE")
                .Prompt("Use chinese calendar");
        }

        LvUseCanvas = this.Config<bool>("LV_USE_CANVAS")
            .Prompt("Canvas. Requires: lv_image")
            .Imply(Symbols.LvUseImage)
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseChart = this.Config<bool>("LV_USE_CHART")
            .Prompt("Chart")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseCheckbox = this.Config<bool>("LV_USE_CHECKBOX")
            .Prompt("Check Box")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseDropdown = this.Config<bool>("LV_USE_DROPDOWN")
            .Prompt("Drop down list. Requires: lv_label")
            .Imply(Symbols.LvUseLabel)
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseImage = this.Config<bool>("LV_USE_IMAGE")
            .Prompt("Image. Requires: lv_label")
            .Imply(Symbols.LvUseLabel)
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseImagebutton = this.Config<bool>("LV_USE_IMAGEBUTTON")
            .Prompt("ImageButton")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseKeyboard = this.Config<bool>("LV_USE_KEYBOARD")
            .Prompt("Keyboard")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseLabel = this.Config<bool>("LV_USE_LABEL")
            .Prompt("Label")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        if (LvUseLabel.Value)
        {
            LvLabelTextSelection = this.Config<bool>("LV_LABEL_TEXT_SELECTION")
                .Prompt("Enable selecting text of the label")
                .Default(true);
        }

        if (LvUseLabel.Value)
        {
            LvLabelLongTxtHint = this.Config<bool>("LV_LABEL_LONG_TXT_HINT")
                .Prompt("Store extra some info in labels (12 bytes) to speed up drawing of very long texts")
                .Default(true);
        }

        if (LvUseLabel.Value)
        {
            LvLabelWaitCharCount = this.Config<int>("LV_LABEL_WAIT_CHAR_COUNT")
                .Prompt("The count of wait chart")
                .Default(3);
        }

        LvUseLed = this.Config<bool>("LV_USE_LED")
            .Prompt("LED")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseLine = this.Config<bool>("LV_USE_LINE")
            .Prompt("Line")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseList = this.Config<bool>("LV_USE_LIST")
            .Prompt("List")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        if (Symbols.LvUseVectorGraphic.Value && (Symbols.LvUseThorvgInternal.Value || Symbols.LvUseThorvgExternal.Value))
        {
            LvUseLottie = this.Config<bool>("LV_USE_LOTTIE")
                .Prompt("Lottie")
                .Default(false)
                .Help("Enable Lottie animations. Requires LV_USE_VECTOR_GRAPHIC and LV_USE_THORVG_INTERNAL or LV_USE_THORVG_EXTERNAL.");
        }

        LvUseMenu = this.Config<bool>("LV_USE_MENU")
            .Prompt("Menu")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseMsgbox = this.Config<bool>("LV_USE_MSGBOX")
            .Prompt("Msgbox")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseRoller = this.Config<bool>("LV_USE_ROLLER")
            .Prompt("Roller. Requires: lv_label")
            .Imply(Symbols.LvUseLabel)
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseScale = this.Config<bool>("LV_USE_SCALE")
            .Prompt("Scale")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseSlider = this.Config<bool>("LV_USE_SLIDER")
            .Prompt("Slider. Requires: lv_bar")
            .Imply(Symbols.LvUseBar)
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseSpan = this.Config<bool>("LV_USE_SPAN")
            .Prompt("Span")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        if (LvUseSpan.Value)
        {
            LvSpanSnippetStackSize = this.Config<int>("LV_SPAN_SNIPPET_STACK_SIZE")
                .Prompt("Maximum number of span descriptor")
                .Default(64);
        }

        LvUseSpinbox = this.Config<bool>("LV_USE_SPINBOX")
            .Prompt("Spinbox")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseSpinner = this.Config<bool>("LV_USE_SPINNER")
            .Prompt("Spinner")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseSwitch = this.Config<bool>("LV_USE_SWITCH")
            .Prompt("Switch")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseTextarea = this.Config<bool>("LV_USE_TEXTAREA")
            .Prompt("Text area. Requires: lv_label")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);
        if (Symbols.LvUseTextarea.Value)
        {
            Symbols.LvUseLabel.Value = true;
        }

        if (LvUseTextarea.Value)
        {
            LvTextareaDefPwdShowTime = this.Config<int>("LV_TEXTAREA_DEF_PWD_SHOW_TIME")
                .Prompt("Text area def. pwd show time [ms]")
                .Default(1500);
        }

        LvUseTable = this.Config<bool>("LV_USE_TABLE")
            .Prompt("Table")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseTabview = this.Config<bool>("LV_USE_TABVIEW")
            .Prompt("Tabview")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseTileview = this.Config<bool>("LV_USE_TILEVIEW")
            .Prompt("Tileview")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseWin = this.Config<bool>("LV_USE_WIN")
            .Prompt("Win")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);
    }
}

internal sealed class LvglThemesMenu : Menu
{
    public Config<bool> LvUseThemeDefault { get; private set; } = null!;
    public Config<bool> LvThemeDefaultDark { get; private set; } = null!;
    public Config<bool> LvThemeDefaultGrow { get; private set; } = null!;
    public Config<int> LvThemeDefaultTransitionTime { get; private set; } = null!;
    public Config<bool> LvUseThemeSimple { get; private set; } = null!;
    public Config<bool> LvUseThemeMono { get; private set; } = null!;

    internal LvglThemesMenu() : base("Themes")
    {
        LvUseThemeDefault = this.Config<bool>("LV_USE_THEME_DEFAULT")
            .Prompt("A simple, impressive and very complete theme")
            .Default(true, when: static () => !Symbols.LvColorDepth1.Value && !Symbols.LvConfMinimal.Value);

        if (LvUseThemeDefault.Value)
        {
            LvThemeDefaultDark = this.Config<bool>("LV_THEME_DEFAULT_DARK")
                .Prompt("Yes to set dark mode, No to set light mode");
        }

        if (LvUseThemeDefault.Value)
        {
            LvThemeDefaultGrow = this.Config<bool>("LV_THEME_DEFAULT_GROW")
                .Prompt("Enable grow on press")
                .Default(true);
        }

        if (LvUseThemeDefault.Value)
        {
            LvThemeDefaultTransitionTime = this.Config<int>("LV_THEME_DEFAULT_TRANSITION_TIME")
                .Prompt("Default transition time in [ms]")
                .Default(80);
        }

        LvUseThemeSimple = this.Config<bool>("LV_USE_THEME_SIMPLE")
            .Prompt("A very simple theme that is a good starting point for a custom theme")
            .Default(true, when: static () => !Symbols.LvColorDepth1.Value && !Symbols.LvConfMinimal.Value);

        LvUseThemeMono = this.Config<bool>("LV_USE_THEME_MONO")
            .Prompt("Monochrome theme, suitable for some E-paper & dot matrix displays")
            .Default(true, when: static () => Symbols.LvColorDepth1.Value && !Symbols.LvConfMinimal.Value);
    }
}

internal sealed class LvglLayoutsMenu : Menu
{
    public Config<bool> LvUseFlex { get; private set; } = null!;
    public Config<bool> LvUseGrid { get; private set; } = null!;

    internal LvglLayoutsMenu() : base("Layouts")
    {
        LvUseFlex = this.Config<bool>("LV_USE_FLEX")
            .Prompt("A layout similar to Flexbox in CSS")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseGrid = this.Config<bool>("LV_USE_GRID")
            .Prompt("A layout similar to Grid in CSS")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);
    }
}

internal sealed class LvglValue3rdPartyLibrariesMenu : Menu
{
    public enum UseThorVGConfig { Internal, External }
    public enum ChooseLvglBuiltInLz4LibOrExternalLib { Internal, External }
    public Config<int> LvFsDefaultDriveLetter { get; private set; } = null!;
    public Config<bool> LvUseFsStdio { get; private set; } = null!;
    public Config<int> LvFsStdioLetter { get; private set; } = null!;
    public Config<string> LvFsStdioPath { get; private set; } = null!;
    public Config<int> LvFsStdioCacheSize { get; private set; } = null!;
    public Config<bool> LvUseFsPosix { get; private set; } = null!;
    public Config<int> LvFsPosixLetter { get; private set; } = null!;
    public Config<string> LvFsPosixPath { get; private set; } = null!;
    public Config<int> LvFsPosixCacheSize { get; private set; } = null!;
    public Config<bool> LvUseFsWin32 { get; private set; } = null!;
    public Config<int> LvFsWin32Letter { get; private set; } = null!;
    public Config<string> LvFsWin32Path { get; private set; } = null!;
    public Config<int> LvFsWin32CacheSize { get; private set; } = null!;
    public Config<bool> LvUseFsFatfs { get; private set; } = null!;
    public Config<int> LvFsFatfsLetter { get; private set; } = null!;
    public Config<int> LvFsFatfsCacheSize { get; private set; } = null!;
    public Config<bool> LvUseFsMemfs { get; private set; } = null!;
    public Config<int> LvFsMemfsLetter { get; private set; } = null!;
    public Config<bool> LvUseFsLittlefs { get; private set; } = null!;
    public Config<int> LvFsLittlefsLetter { get; private set; } = null!;
    public Config<bool> LvUseFsArduinoEspLittlefs { get; private set; } = null!;
    public Config<int> LvFsArduinoEspLittlefsLetter { get; private set; } = null!;
    public Config<bool> LvUseFsArduinoSd { get; private set; } = null!;
    public Config<int> LvFsArduinoSdLetter { get; private set; } = null!;
    public Config<bool> LvUseLodepng { get; private set; } = null!;
    public Config<bool> LvUseLibpng { get; private set; } = null!;
    public Config<bool> LvUseBmp { get; private set; } = null!;
    public Config<bool> LvUseTjpgd { get; private set; } = null!;
    public Config<bool> LvUseLibjpegTurbo { get; private set; } = null!;
    public Config<bool> LvUseGif { get; private set; } = null!;
    public Config<bool> LvGifCacheDecodeData { get; private set; } = null!;
    public Config<bool> LvBinDecoderRamLoad { get; private set; } = null!;
    public Config<bool> LvUseRle { get; private set; } = null!;
    public Config<bool> LvUseQrcode { get; private set; } = null!;
    public Config<bool> LvUseBarcode { get; private set; } = null!;
    public Config<bool> LvUseFreetype { get; private set; } = null!;
    public Config<bool> LvFreetypeUseLvglPort { get; private set; } = null!;
    public Config<int> LvFreetypeCacheFtGlyphCnt { get; private set; } = null!;
    public Config<bool> LvUseTinyTtf { get; private set; } = null!;
    public Config<bool> LvTinyTtfFileSupport { get; private set; } = null!;
    public Config<bool> LvTinyTtfCacheGlyphCnt { get; private set; } = null!;
    public Config<bool> LvUseRlottie { get; private set; } = null!;
    public Config<bool> LvUseThorvg { get; private set; } = null!;
    public Choice<UseThorVGConfig> SelectedUseThorVGConfig { get; private set; } = null!;
    public Config<bool> LvUseLz4 { get; private set; } = null!;
    public Choice<ChooseLvglBuiltInLz4LibOrExternalLib> SelectedChooseLvglBuiltInLz4LibOrExternalLib { get; private set; } = null!;
    public Config<bool> LvUseFfmpeg { get; private set; } = null!;
    public Config<bool> LvFfmpegDumpFormat { get; private set; } = null!;

    internal LvglValue3rdPartyLibrariesMenu() : base("3rd Party Libraries")
    {
        LvFsDefaultDriveLetter = this.Config<int>("LV_FS_DEFAULT_DRIVE_LETTER")
            .Prompt("Default drive letter (e.g. 65 for 'A')")
            .Default(0)
            .Help("Setting a default drive letter allows skipping the driver prefix in filepaths");

        LvUseFsStdio = this.Config<bool>("LV_USE_FS_STDIO")
            .Prompt("File system on top of stdio API");

        if (LvUseFsStdio.Value)
        {
            LvFsStdioLetter = this.Config<int>("LV_FS_STDIO_LETTER")
                .Prompt("Set an upper cased letter on which the drive will accessible (e.g. 65 for 'A')")
                .Default(0);
        }

        if (LvUseFsStdio.Value)
        {
            LvFsStdioPath = this.Config<string>("LV_FS_STDIO_PATH")
                .Prompt("Set the working directory");
        }

        if (LvUseFsStdio.Value)
        {
            LvFsStdioCacheSize = this.Config<int>("LV_FS_STDIO_CACHE_SIZE")
                .Prompt(">0 to cache this number of bytes in lv_fs_read()")
                .Default(0);
        }

        LvUseFsPosix = this.Config<bool>("LV_USE_FS_POSIX")
            .Prompt("File system on top of posix API");

        if (LvUseFsPosix.Value)
        {
            LvFsPosixLetter = this.Config<int>("LV_FS_POSIX_LETTER")
                .Prompt("Set an upper cased letter on which the drive will accessible (e.g. 65 for 'A')")
                .Default(0);
        }

        if (LvUseFsPosix.Value)
        {
            LvFsPosixPath = this.Config<string>("LV_FS_POSIX_PATH")
                .Prompt("Set the working directory");
        }

        if (LvUseFsPosix.Value)
        {
            LvFsPosixCacheSize = this.Config<int>("LV_FS_POSIX_CACHE_SIZE")
                .Prompt(">0 to cache this number of bytes in lv_fs_read()")
                .Default(0);
        }

        LvUseFsWin32 = this.Config<bool>("LV_USE_FS_WIN32")
            .Prompt("File system on top of Win32 API");

        if (LvUseFsWin32.Value)
        {
            LvFsWin32Letter = this.Config<int>("LV_FS_WIN32_LETTER")
                .Prompt("Set an upper cased letter on which the drive will accessible (e.g. 65 for 'A')")
                .Default(0);
        }

        if (LvUseFsWin32.Value)
        {
            LvFsWin32Path = this.Config<string>("LV_FS_WIN32_PATH")
                .Prompt("Set the working directory");
        }

        if (LvUseFsWin32.Value)
        {
            LvFsWin32CacheSize = this.Config<int>("LV_FS_WIN32_CACHE_SIZE")
                .Prompt(">0 to cache this number of bytes in lv_fs_read()")
                .Default(0);
        }

        LvUseFsFatfs = this.Config<bool>("LV_USE_FS_FATFS")
            .Prompt("File system on top of FatFS");

        if (LvUseFsFatfs.Value)
        {
            LvFsFatfsLetter = this.Config<int>("LV_FS_FATFS_LETTER")
                .Prompt("Set an upper cased letter on which the drive will accessible (e.g. 65 for 'A')")
                .Default(0);
        }

        if (LvUseFsFatfs.Value)
        {
            LvFsFatfsCacheSize = this.Config<int>("LV_FS_FATFS_CACHE_SIZE")
                .Prompt(">0 to cache this number of bytes in lv_fs_read()")
                .Default(0);
        }

        LvUseFsMemfs = this.Config<bool>("LV_USE_FS_MEMFS")
            .Prompt("File system on top of memory-mapped API");

        if (LvUseFsMemfs.Value)
        {
            LvFsMemfsLetter = this.Config<int>("LV_FS_MEMFS_LETTER")
                .Prompt("Set an upper cased letter on which the drive will accessible (e.g. 65 for 'A')")
                .Default(0);
        }

        LvUseFsLittlefs = this.Config<bool>("LV_USE_FS_LITTLEFS")
            .Prompt("File system on top of littlefs API");

        if (LvUseFsLittlefs.Value)
        {
            LvFsLittlefsLetter = this.Config<int>("LV_FS_LITTLEFS_LETTER")
                .Prompt("Set an upper cased letter on which the drive will accessible (e.g. 65 for 'A')")
                .Default(0);
        }

        LvUseFsArduinoEspLittlefs = this.Config<bool>("LV_USE_FS_ARDUINO_ESP_LITTLEFS")
            .Prompt("File system on top of Arduino ESP littlefs API");

        if (LvUseFsArduinoEspLittlefs.Value)
        {
            LvFsArduinoEspLittlefsLetter = this.Config<int>("LV_FS_ARDUINO_ESP_LITTLEFS_LETTER")
                .Prompt("Set an upper cased letter on which the drive will accessible (e.g. 65 for 'A')")
                .Default(0);
        }

        LvUseFsArduinoSd = this.Config<bool>("LV_USE_FS_ARDUINO_SD")
            .Prompt("File system on top of Arduino SD API");

        if (LvUseFsArduinoSd.Value)
        {
            LvFsArduinoSdLetter = this.Config<int>("LV_FS_ARDUINO_SD_LETTER")
                .Prompt("Set an upper cased letter on which the drive will accessible (e.g. 65 for 'A')")
                .Default(0);
        }

        LvUseLodepng = this.Config<bool>("LV_USE_LODEPNG")
            .Prompt("PNG decoder library");

        LvUseLibpng = this.Config<bool>("LV_USE_LIBPNG")
            .Prompt("PNG decoder(libpng) library");

        LvUseBmp = this.Config<bool>("LV_USE_BMP")
            .Prompt("BMP decoder library");

        LvUseTjpgd = this.Config<bool>("LV_USE_TJPGD")
            .Prompt("TJPGD decoder library");

        LvUseLibjpegTurbo = this.Config<bool>("LV_USE_LIBJPEG_TURBO")
            .Prompt("libjpeg-turbo decoder library");

        LvUseGif = this.Config<bool>("LV_USE_GIF")
            .Prompt("GIF decoder library");

        if (LvUseGif.Value)
        {
            LvGifCacheDecodeData = this.Config<bool>("LV_GIF_CACHE_DECODE_DATA")
                .Prompt("Use extra 16KB RAM to cache decoded data to accelerate");
        }

        LvBinDecoderRamLoad = this.Config<bool>("LV_BIN_DECODER_RAM_LOAD")
            .Prompt("Decode whole image to RAM for bin decoder")
            .Default(false);

        LvUseRle = this.Config<bool>("LV_USE_RLE")
            .Prompt("LVGL's version of RLE compression method");

        LvUseQrcode = this.Config<bool>("LV_USE_QRCODE")
            .Prompt("QR code library");

        LvUseBarcode = this.Config<bool>("LV_USE_BARCODE")
            .Prompt("Barcode library");

        LvUseFreetype = this.Config<bool>("LV_USE_FREETYPE")
            .Prompt("FreeType library");

        if (LvUseFreetype.Value)
        {
            LvFreetypeUseLvglPort = this.Config<bool>("LV_FREETYPE_USE_LVGL_PORT")
                .Prompt("Let FreeType to use LVGL memory and file porting")
                .Default(false);
        }

        if (LvUseFreetype.Value)
        {
            LvFreetypeCacheFtGlyphCnt = this.Config<int>("LV_FREETYPE_CACHE_FT_GLYPH_CNT")
                .Prompt("The maximum number of Glyph in count")
                .Default(256);
        }

        LvUseTinyTtf = this.Config<bool>("LV_USE_TINY_TTF")
            .Prompt("Enable Tiny TTF decoder")
            .Default(false);

        if (LvUseTinyTtf.Value)
        {
            LvTinyTtfFileSupport = this.Config<bool>("LV_TINY_TTF_FILE_SUPPORT")
                .Prompt("Enable loading Tiny TTF data from files")
                .Default(false);
        }

        if (LvUseTinyTtf.Value)
        {
            LvTinyTtfCacheGlyphCnt = this.Config<bool>("LV_TINY_TTF_CACHE_GLYPH_CNT")
                .Prompt("Tiny ttf cache entries count")
                .Default(static () => RuleValue.From("256"));
        }

        LvUseRlottie = this.Config<bool>("LV_USE_RLOTTIE")
            .Prompt("Lottie library");

        LvUseThorvg = this.Config<bool>("LV_USE_THORVG")
            .Prompt("ThorVG library");

        if (LvUseThorvg.Value)
        {
            SelectedUseThorVGConfig = this.Choice<UseThorVGConfig>(choice =>
            {
                choice.Prompt("Use ThorVG config");
                choice.Default(UseThorVGConfig.Internal);

                choice.Option(UseThorVGConfig.Internal, "LV_USE_THORVG_INTERNAL", "Use ThorVG internal");

                choice.Option(UseThorVGConfig.External, "LV_USE_THORVG_EXTERNAL", "Use ThorVG external");
            });
        }

        LvUseLz4 = this.Config<bool>("LV_USE_LZ4")
            .Prompt("Enable LZ4 compress/decompress lib");

        if (LvUseLz4.Value)
        {
            SelectedChooseLvglBuiltInLz4LibOrExternalLib = this.Choice<ChooseLvglBuiltInLz4LibOrExternalLib>(choice =>
            {
                choice.Prompt("Choose lvgl built-in LZ4 lib or external lib");
                choice.Default(ChooseLvglBuiltInLz4LibOrExternalLib.Internal);

                choice.Option(ChooseLvglBuiltInLz4LibOrExternalLib.Internal, "LV_USE_LZ4_INTERNAL", "Use lvgl built-in LZ4 lib");

                choice.Option(ChooseLvglBuiltInLz4LibOrExternalLib.External, "LV_USE_LZ4_EXTERNAL", "Use external LZ4 library");
            });
        }

        LvUseFfmpeg = this.Config<bool>("LV_USE_FFMPEG")
            .Prompt("FFmpeg library");

        if (LvUseFfmpeg.Value)
        {
            LvFfmpegDumpFormat = this.Config<bool>("LV_FFMPEG_DUMP_FORMAT")
                .Prompt("Dump format")
                .Default(false);
        }
    }
}

internal sealed class LvglOthersMenu : Menu
{
    public enum PerformanceMonitorPosition { TopLeft, TopMid, TopRight, BottomLeft, BottomMid, BottomRight, LeftMid, RightMid, Center }
    public enum MemoryMonitorPosition { TopLeft, TopMid, TopRight, BottomLeft, BottomMid, BottomRight, LeftMid, RightMid, Center }
    public Config<bool> LvUseSnapshot { get; private set; } = null!;
    public Config<bool> LvUseSysmon { get; private set; } = null!;
    public Config<bool> LvUsePerfMonitor { get; private set; } = null!;
    public Choice<PerformanceMonitorPosition> SelectedPerformanceMonitorPosition { get; private set; } = null!;
    public Config<bool> LvUsePerfMonitorLogMode { get; private set; } = null!;
    public Config<bool> LvUseMemMonitor { get; private set; } = null!;
    public Choice<MemoryMonitorPosition> SelectedMemoryMonitorPosition { get; private set; } = null!;
    public Config<bool> LvUseProfiler { get; private set; } = null!;
    public Config<bool> LvUseProfilerBuiltin { get; private set; } = null!;
    public Config<int> LvProfilerBuiltinBufSize { get; private set; } = null!;
    public Config<string> LvProfilerInclude { get; private set; } = null!;
    public Config<bool> LvUseMonkey { get; private set; } = null!;
    public Config<bool> LvUseGridnav { get; private set; } = null!;
    public Config<bool> LvUseFragment { get; private set; } = null!;
    public Config<bool> LvUseImgfont { get; private set; } = null!;
    public Config<bool> LvUseObserver { get; private set; } = null!;
    public Config<bool> LvUseImePinyin { get; private set; } = null!;
    public Config<bool> LvImePinyinUseK9Mode { get; private set; } = null!;
    public Config<int> LvImePinyinK9CandTextNum { get; private set; } = null!;
    public Config<bool> LvImePinyinUseDefaultDict { get; private set; } = null!;
    public Config<int> LvImePinyinCandTextNum { get; private set; } = null!;
    public Config<bool> LvUseFileExplorer { get; private set; } = null!;
    public Config<int> LvFileExplorerPathMaxLen { get; private set; } = null!;
    public Config<bool> LvFileExplorerQuickAccess { get; private set; } = null!;
    public Config<int> LvglVersionMajor { get; private set; } = null!;
    public Config<int> LvglVersionMinor { get; private set; } = null!;
    public Config<int> LvglVersionPatch { get; private set; } = null!;

    internal LvglOthersMenu() : base("Others")
    {
        LvUseSnapshot = this.Config<bool>("LV_USE_SNAPSHOT")
            .Prompt("Enable API to take snapshot")
            .Default(false, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseSysmon = this.Config<bool>("LV_USE_SYSMON")
            .Prompt("Enable system monitor component")
            .Default(false);

        if (LvUseSysmon.Value)
        {
            LvUsePerfMonitor = this.Config<bool>("LV_USE_PERF_MONITOR")
                .Prompt("Show CPU usage and FPS count");
        }

        if (LvUsePerfMonitor.Value)
        {
            SelectedPerformanceMonitorPosition = this.Choice<PerformanceMonitorPosition>(choice =>
            {
                choice.Prompt("Performance monitor position");
                choice.Default(PerformanceMonitorPosition.BottomRight);

                choice.Option(PerformanceMonitorPosition.TopLeft, "LV_PERF_MONITOR_ALIGN_TOP_LEFT", "Top left");

                choice.Option(PerformanceMonitorPosition.TopMid, "LV_PERF_MONITOR_ALIGN_TOP_MID", "Top middle");

                choice.Option(PerformanceMonitorPosition.TopRight, "LV_PERF_MONITOR_ALIGN_TOP_RIGHT", "Top right");

                choice.Option(PerformanceMonitorPosition.BottomLeft, "LV_PERF_MONITOR_ALIGN_BOTTOM_LEFT", "Bottom left");

                choice.Option(PerformanceMonitorPosition.BottomMid, "LV_PERF_MONITOR_ALIGN_BOTTOM_MID", "Bottom middle");

                choice.Option(PerformanceMonitorPosition.BottomRight, "LV_PERF_MONITOR_ALIGN_BOTTOM_RIGHT", "Bottom right");

                choice.Option(PerformanceMonitorPosition.LeftMid, "LV_PERF_MONITOR_ALIGN_LEFT_MID", "Left middle");

                choice.Option(PerformanceMonitorPosition.RightMid, "LV_PERF_MONITOR_ALIGN_RIGHT_MID", "Right middle");

                choice.Option(PerformanceMonitorPosition.Center, "LV_PERF_MONITOR_ALIGN_CENTER", "Center");
            });
        }

        if (LvUsePerfMonitor.Value)
        {
            LvUsePerfMonitorLogMode = this.Config<bool>("LV_USE_PERF_MONITOR_LOG_MODE")
                .Prompt("Prints performance data using log")
                .Default(false);
        }

        if (Symbols.LvUseBuiltinMalloc.Value && LvUseSysmon.Value)
        {
            LvUseMemMonitor = this.Config<bool>("LV_USE_MEM_MONITOR")
                .Prompt("Show the used memory and the memory fragmentation")
                .Default(false);
        }

        if (LvUseMemMonitor.Value)
        {
            SelectedMemoryMonitorPosition = this.Choice<MemoryMonitorPosition>(choice =>
            {
                choice.Prompt("Memory monitor position");
                choice.Default(MemoryMonitorPosition.BottomLeft);

                choice.Option(MemoryMonitorPosition.TopLeft, "LV_MEM_MONITOR_ALIGN_TOP_LEFT", "Top left");

                choice.Option(MemoryMonitorPosition.TopMid, "LV_MEM_MONITOR_ALIGN_TOP_MID", "Top middle");

                choice.Option(MemoryMonitorPosition.TopRight, "LV_MEM_MONITOR_ALIGN_TOP_RIGHT", "Top right");

                choice.Option(MemoryMonitorPosition.BottomLeft, "LV_MEM_MONITOR_ALIGN_BOTTOM_LEFT", "Bottom left");

                choice.Option(MemoryMonitorPosition.BottomMid, "LV_MEM_MONITOR_ALIGN_BOTTOM_MID", "Bottom middle");

                choice.Option(MemoryMonitorPosition.BottomRight, "LV_MEM_MONITOR_ALIGN_BOTTOM_RIGHT", "Bottom right");

                choice.Option(MemoryMonitorPosition.LeftMid, "LV_MEM_MONITOR_ALIGN_LEFT_MID", "Left middle");

                choice.Option(MemoryMonitorPosition.RightMid, "LV_MEM_MONITOR_ALIGN_RIGHT_MID", "Right middle");

                choice.Option(MemoryMonitorPosition.Center, "LV_MEM_MONITOR_ALIGN_CENTER", "Center");
            });
        }

        LvUseProfiler = this.Config<bool>("LV_USE_PROFILER")
            .Prompt("Runtime performance profiler");

        if (LvUseProfiler.Value)
        {
            LvUseProfilerBuiltin = this.Config<bool>("LV_USE_PROFILER_BUILTIN")
                .Prompt("Enable the built-in profiler")
                .Default(true);
        }

        if (LvUseProfilerBuiltin.Value)
        {
            LvProfilerBuiltinBufSize = this.Config<int>("LV_PROFILER_BUILTIN_BUF_SIZE")
                .Prompt("Default profiler trace buffer size in bytes")
                .Default(16384);
        }

        if (LvUseProfiler.Value)
        {
            LvProfilerInclude = this.Config<string>("LV_PROFILER_INCLUDE")
                .Prompt("Header to include for the profiler")
                .Default("lvgl/src/misc/lv_profiler_builtin.h");
        }

        LvUseMonkey = this.Config<bool>("LV_USE_MONKEY")
            .Prompt("Enable Monkey test")
            .Default(false);

        LvUseGridnav = this.Config<bool>("LV_USE_GRIDNAV")
            .Prompt("Enable grid navigation")
            .Default(false);

        LvUseFragment = this.Config<bool>("LV_USE_FRAGMENT")
            .Prompt("Enable lv_obj fragment")
            .Default(false);

        LvUseImgfont = this.Config<bool>("LV_USE_IMGFONT")
            .Prompt("Support using images as font in label or span widgets")
            .Default(false);

        LvUseObserver = this.Config<bool>("LV_USE_OBSERVER")
            .Prompt("Observer")
            .Default(true);

        LvUseImePinyin = this.Config<bool>("LV_USE_IME_PINYIN")
            .Prompt("Enable Pinyin input method")
            .Default(false);

        if (LvUseImePinyin.Value)
        {
            LvImePinyinUseK9Mode = this.Config<bool>("LV_IME_PINYIN_USE_K9_MODE")
                .Prompt("Enable Pinyin input method 9 key input mode")
                .Default(false);
        }

        if (LvImePinyinUseK9Mode.Value)
        {
            LvImePinyinK9CandTextNum = this.Config<int>("LV_IME_PINYIN_K9_CAND_TEXT_NUM")
                .Prompt("Maximum number of candidate panels for 9-key input mode")
                .Default(3);
        }

        if (LvUseImePinyin.Value)
        {
            LvImePinyinUseDefaultDict = this.Config<bool>("LV_IME_PINYIN_USE_DEFAULT_DICT")
                .Prompt("Use built-in Thesaurus")
                .Default(true)
                .Help("If you do not use the default thesaurus, be sure to use lv_ime_pinyin after setting the thesaurus");
        }

        if (LvUseImePinyin.Value)
        {
            LvImePinyinCandTextNum = this.Config<int>("LV_IME_PINYIN_CAND_TEXT_NUM")
                .Prompt("Maximum number of candidate panels")
                .Default(6)
                .Help("Set the maximum number of candidate panels that can be displayed.\nThis needs to be adjusted according to the size of the screen.");
        }

        LvUseFileExplorer = this.Config<bool>("LV_USE_FILE_EXPLORER")
            .Prompt("Enable file explorer")
            .Default(false);

        if (LvUseFileExplorer.Value)
        {
            LvFileExplorerPathMaxLen = this.Config<int>("LV_FILE_EXPLORER_PATH_MAX_LEN")
                .Prompt("Maximum length of path")
                .Default(128);
        }

        if (LvUseFileExplorer.Value)
        {
            LvFileExplorerQuickAccess = this.Config<bool>("LV_FILE_EXPLORER_QUICK_ACCESS")
                .Prompt("Enable quick access bar")
                .Default(true)
                .Help("This can save some memory, but not much. After the quick access bar is created, it can be hidden by clicking the button at the top left corner of the browsing area, which is very useful for small screen devices.");
        }

        LvglVersionMajor = this.Config<int>("LVGL_VERSION_MAJOR")
            .Default(9);

        LvglVersionMinor = this.Config<int>("LVGL_VERSION_MINOR")
            .Default(2);

        LvglVersionPatch = this.Config<int>("LVGL_VERSION_PATCH")
            .Default(2);
    }
}

internal sealed class LvglDevicesMenu : Menu
{
    public enum SdlRenderingMode { Partial, Direct, Full }
    public enum SdlBufferSize { SingleBuffer, DoubleBuffer, CustomBuffer }
    public enum SdlMousewheelMode { Encoder, Crown }
    public enum X11DeviceRenderMode { Partial, Direct, Full }
    public enum FramebufferDeviceRenderMode { Partial, Direct, Full }
    public enum FramebufferSize { SingleBuffer, DoubleBuffer, CustomBuffer }
    public enum NuttXLcdBufferSize { SingleBuffer, DoubleBuffer, CustomBuffer }
    public Config<bool> LvUseSdl { get; private set; } = null!;
    public Config<string> LvSdlIncludePath { get; private set; } = null!;
    public Choice<SdlRenderingMode> SelectedSdlRenderingMode { get; private set; } = null!;
    public Choice<SdlBufferSize> SelectedSdlBufferSize { get; private set; } = null!;
    public Config<int> LvSdlBufferCount { get; private set; } = null!;
    public Config<bool> LvSdlAccelerated { get; private set; } = null!;
    public Config<bool> LvSdlFullscreen { get; private set; } = null!;
    public Config<bool> LvSdlDirectExit { get; private set; } = null!;
    public Choice<SdlMousewheelMode> SelectedSdlMousewheelMode { get; private set; } = null!;
    public Config<int> LvSdlMousewheelMode { get; private set; } = null!;
    public Config<bool> LvUseX11 { get; private set; } = null!;
    public Config<bool> LvX11DoubleBuffer { get; private set; } = null!;
    public Config<bool> LvX11DirectExit { get; private set; } = null!;
    public Choice<X11DeviceRenderMode> SelectedX11DeviceRenderMode { get; private set; } = null!;
    public Config<bool> LvUseWayland { get; private set; } = null!;
    public Config<bool> LvWaylandWindowDecorations { get; private set; } = null!;
    public Config<bool> LvWaylandWlShell { get; private set; } = null!;
    public Config<bool> LvUseLinuxFbdev { get; private set; } = null!;
    public Config<bool> LvLinuxFbdevBsd { get; private set; } = null!;
    public Choice<FramebufferDeviceRenderMode> SelectedFramebufferDeviceRenderMode { get; private set; } = null!;
    public Choice<FramebufferSize> SelectedFramebufferSize { get; private set; } = null!;
    public Config<int> LvLinuxFbdevBufferCount { get; private set; } = null!;
    public Config<int> LvLinuxFbdevBufferSize { get; private set; } = null!;
    public Config<bool> LvUseNuttx { get; private set; } = null!;
    public Config<bool> LvUseNuttxLibuv { get; private set; } = null!;
    public Config<bool> LvUseNuttxCustomInit { get; private set; } = null!;
    public Config<bool> LvUseNuttxLcd { get; private set; } = null!;
    public Choice<NuttXLcdBufferSize> SelectedNuttXLcdBufferSize { get; private set; } = null!;
    public Config<int> LvNuttxLcdBufferCount { get; private set; } = null!;
    public Config<int> LvNuttxLcdBufferSize { get; private set; } = null!;
    public Config<bool> LvUseNuttxTouchscreen { get; private set; } = null!;
    public Config<bool> LvUseLinuxDrm { get; private set; } = null!;
    public Config<bool> LvUseTftEspi { get; private set; } = null!;
    public Config<bool> LvUseEvdev { get; private set; } = null!;
    public Config<bool> LvUseLibinput { get; private set; } = null!;
    public Config<bool> LvLibinputBsd { get; private set; } = null!;
    public Config<bool> LvLibinputXkb { get; private set; } = null!;
    public Config<bool> LvUseSt7735 { get; private set; } = null!;
    public Config<bool> LvUseSt7789 { get; private set; } = null!;
    public Config<bool> LvUseSt7796 { get; private set; } = null!;
    public Config<bool> LvUseIli9341 { get; private set; } = null!;
    public Config<bool> LvUseGenericMipi { get; private set; } = null!;
    public Config<bool> LvUseRenesasGlcdc { get; private set; } = null!;
    public Config<bool> LvUseWindows { get; private set; } = null!;
    public Config<bool> LvUseOpengles { get; private set; } = null!;
    public Config<bool> LvUseOpenglesDebug { get; private set; } = null!;
    public Config<bool> LvUseQnx { get; private set; } = null!;
    public Config<int> LvQnxBufCount { get; private set; } = null!;

    internal LvglDevicesMenu() : base("Devices")
    {
        LvUseSdl = this.Config<bool>("LV_USE_SDL")
            .Prompt("Use SDL to open window on PC and handle mouse and keyboard")
            .Default(false);

        if (LvUseSdl.Value)
        {
            LvSdlIncludePath = this.Config<string>("LV_SDL_INCLUDE_PATH")
                .Prompt("SDL include path")
                .Default("SDL2/SDL.h");
        }

        if (LvUseSdl.Value)
        {
            SelectedSdlRenderingMode = this.Choice<SdlRenderingMode>(choice =>
            {
                choice.Prompt("SDL rendering mode");
                choice.Default(SdlRenderingMode.Direct);
                choice.Help("LV_DISPLAY_RENDER_MODE_DIRECT is recommended for best performance");

                choice.Option(SdlRenderingMode.Partial, "LV_SDL_RENDER_MODE_PARTIAL", "Use the buffer(s) to render the screen is smaller parts");

                choice.Option(SdlRenderingMode.Direct, "LV_SDL_RENDER_MODE_DIRECT", "Only the changed areas will be updated with 2 screen sized buffers");

                choice.Option(SdlRenderingMode.Full, "LV_SDL_RENDER_MODE_FULL", "Always redraw the whole screen even if only one pixel has been changed with 2 screen sized buffers");
            });
        }

        if (LvUseSdl.Value)
        {
            SelectedSdlBufferSize = this.Choice<SdlBufferSize>(choice =>
            {
                choice.Prompt("SDL buffer size");
                choice.Default(SdlBufferSize.SingleBuffer);

                choice.Option(SdlBufferSize.SingleBuffer, "LV_SDL_SINGLE_BUFFER", "One screen-sized buffer");

                if (!SelectedSdlRenderingMode.Is(SdlRenderingMode.Partial))
                {
                    choice.Option(SdlBufferSize.DoubleBuffer, "LV_SDL_DOUBLE_BUFFER", "Two screen-sized buffer");
                }

                if (SelectedSdlRenderingMode.Is(SdlRenderingMode.Partial))
                {
                    choice.Option(SdlBufferSize.CustomBuffer, "LV_SDL_CUSTOM_BUFFER", "Custom-sized buffer");
                }
            });
        }

        if (LvUseSdl.Value)
        {
            LvSdlBufferCount = this.Config<int>("LV_SDL_BUFFER_COUNT")
                .Default(0, when: () => SelectedSdlBufferSize.Is(SdlBufferSize.CustomBuffer))
                .Default(1, when: () => SelectedSdlBufferSize.Is(SdlBufferSize.SingleBuffer))
                .Default(2, when: () => SelectedSdlBufferSize.Is(SdlBufferSize.DoubleBuffer));
        }

        if (LvUseSdl.Value)
        {
            LvSdlAccelerated = this.Config<bool>("LV_SDL_ACCELERATED")
                .Prompt("Use hardware acceleration")
                .Default(true);
        }

        if (LvUseSdl.Value)
        {
            LvSdlFullscreen = this.Config<bool>("LV_SDL_FULLSCREEN")
                .Prompt("SDL fullscreen")
                .Default(false);
        }

        if (LvUseSdl.Value)
        {
            LvSdlDirectExit = this.Config<bool>("LV_SDL_DIRECT_EXIT")
                .Prompt("Exit the application when all SDL windows are closed")
                .Default(true);
        }

        if (LvUseSdl.Value)
        {
            SelectedSdlMousewheelMode = this.Choice<SdlMousewheelMode>(choice =>
            {
                choice.Prompt("SDL mousewheel mode");
                choice.Default(SdlMousewheelMode.Encoder);

                choice.Option(SdlMousewheelMode.Encoder, "LV_SDL_MOUSEWHEEL_MODE_ENCODER", "The mousewheel emulates an encoder input device");

                choice.Option(SdlMousewheelMode.Crown, "LV_SDL_MOUSEWHEEL_MODE_CROWN", "The mousewheel emulates a smart watch crown");
            });
        }

        if (LvUseSdl.Value)
        {
            LvSdlMousewheelMode = this.Config<int>("LV_SDL_MOUSEWHEEL_MODE")
                .Default(0, when: () => SelectedSdlMousewheelMode.Is(SdlMousewheelMode.Encoder))
                .Default(1, when: () => SelectedSdlMousewheelMode.Is(SdlMousewheelMode.Crown));
        }

        LvUseX11 = this.Config<bool>("LV_USE_X11")
            .Prompt("Use X11 window manager to open window on Linux PC and handle mouse and keyboard")
            .Default(false);

        if (LvUseX11.Value)
        {
            LvX11DoubleBuffer = this.Config<bool>("LV_X11_DOUBLE_BUFFER")
                .Prompt("Use double buffers for lvgl rendering")
                .Default(true);
        }

        if (LvUseX11.Value)
        {
            LvX11DirectExit = this.Config<bool>("LV_X11_DIRECT_EXIT")
                .Prompt("Exit the application when all X11 windows have been closed")
                .Default(true);
        }

        if (LvUseX11.Value)
        {
            SelectedX11DeviceRenderMode = this.Choice<X11DeviceRenderMode>(choice =>
            {
                choice.Prompt("X11 device render mode");
                choice.Default(X11DeviceRenderMode.Partial);

                choice.Option(X11DeviceRenderMode.Partial, "LV_X11_RENDER_MODE_PARTIAL", "Partial render mode (preferred)")
                    .Help("Use the buffer(s) to render the screen is smaller parts. This way the buffers can be smaller then the display to save RAM.\nAppr. 1/10 screen size buffer(s) are used.");

                choice.Option(X11DeviceRenderMode.Direct, "LV_X11_RENDER_MODE_DIRECT", "Direct render mode")
                    .Help("The buffer(s) has to be screen sized and LVGL will render into the correct location of the buffer. This way the buffer always contain the whole image. Only the changed ares will be updated.\nWith 2 buffers the buffers' content are kept in sync automatically and in flush_cb only address change is required.");

                choice.Option(X11DeviceRenderMode.Full, "LV_X11_RENDER_MODE_FULL", "Full render mode")
                    .Help("Always redraw the whole screen even if only one pixel has been changed.\nWith 2 buffers in flush_cb only and address change is required.");
            });
        }

        LvUseWayland = this.Config<bool>("LV_USE_WAYLAND")
            .Prompt("Use the wayland client to open a window and handle inputs on Linux or BSD")
            .Default(false);

        if (LvUseWayland.Value)
        {
            LvWaylandWindowDecorations = this.Config<bool>("LV_WAYLAND_WINDOW_DECORATIONS")
                .Prompt("Draw client side window decorations, only necessary on Mutter (GNOME)")
                .Default(false);
        }

        if (LvUseWayland.Value)
        {
            LvWaylandWlShell = this.Config<bool>("LV_WAYLAND_WL_SHELL")
                .Prompt("Support the legacy wl_shell instead of the default XDG Shell protocol")
                .Default(false);
        }

        LvUseLinuxFbdev = this.Config<bool>("LV_USE_LINUX_FBDEV")
            .Prompt("Use Linux framebuffer device")
            .Default(false);

        if (LvUseLinuxFbdev.Value)
        {
            LvLinuxFbdevBsd = this.Config<bool>("LV_LINUX_FBDEV_BSD")
                .Prompt("Use BSD flavored framebuffer device")
                .Default(false);
        }

        if (LvUseLinuxFbdev.Value)
        {
            SelectedFramebufferDeviceRenderMode = this.Choice<FramebufferDeviceRenderMode>(choice =>
            {
                choice.Prompt("Framebuffer device render mode");
                choice.Default(FramebufferDeviceRenderMode.Partial);

                choice.Option(FramebufferDeviceRenderMode.Partial, "LV_LINUX_FBDEV_RENDER_MODE_PARTIAL", "Partial mode")
                    .Help("Use the buffer(s) to render the screen is smaller parts. This way the buffers can be smaller then the display to save RAM. At least 1/10 screen size buffer(s) are recommended.");

                choice.Option(FramebufferDeviceRenderMode.Direct, "LV_LINUX_FBDEV_RENDER_MODE_DIRECT", "Direct mode")
                    .Help("The buffer(s) has to be screen sized and LVGL will render into the correct location of the buffer. This way the buffer always contain the whole image. Only the changed ares will be updated. With 2 buffers the buffers' content are kept in sync automatically and in flush_cb only address change is required.");

                choice.Option(FramebufferDeviceRenderMode.Full, "LV_LINUX_FBDEV_RENDER_MODE_FULL", "Full mode")
                    .Help("Always redraw the whole screen even if only one pixel has been changed. With 2 buffers in flush_cb only and address change is required.");
            });
        }

        if (LvUseLinuxFbdev.Value)
        {
            SelectedFramebufferSize = this.Choice<FramebufferSize>(choice =>
            {
                choice.Prompt("Framebuffer size");
                choice.Default(FramebufferSize.SingleBuffer);

                choice.Option(FramebufferSize.SingleBuffer, "LV_LINUX_FBDEV_SINGLE_BUFFER", "One screen-sized buffer");

                if (!SelectedFramebufferDeviceRenderMode.Is(FramebufferDeviceRenderMode.Partial))
                {
                    choice.Option(FramebufferSize.DoubleBuffer, "LV_LINUX_FBDEV_DOUBLE_BUFFER", "Two screen-sized buffer");
                }

                if (SelectedFramebufferDeviceRenderMode.Is(FramebufferDeviceRenderMode.Partial))
                {
                    choice.Option(FramebufferSize.CustomBuffer, "LV_LINUX_FBDEV_CUSTOM_BUFFER", "Custom-sized buffer");
                }
            });
        }

        if (LvUseLinuxFbdev.Value)
        {
            LvLinuxFbdevBufferCount = this.Config<int>("LV_LINUX_FBDEV_BUFFER_COUNT")
                .Default(0, when: () => SelectedFramebufferSize.Is(FramebufferSize.CustomBuffer))
                .Default(1, when: () => SelectedFramebufferSize.Is(FramebufferSize.SingleBuffer))
                .Default(2, when: () => SelectedFramebufferSize.Is(FramebufferSize.DoubleBuffer));
        }

        if (LvUseLinuxFbdev.Value && SelectedFramebufferSize.Is(FramebufferSize.CustomBuffer))
        {
            LvLinuxFbdevBufferSize = this.Config<int>("LV_LINUX_FBDEV_BUFFER_SIZE")
                .Prompt("Custom partial buffer size (in number of rows)")
                .Default(60);
        }

        LvUseNuttx = this.Config<bool>("LV_USE_NUTTX")
            .Prompt("Use Nuttx to open window and handle touchscreen")
            .Default(false);

        if (LvUseNuttx.Value)
        {
            LvUseNuttxLibuv = this.Config<bool>("LV_USE_NUTTX_LIBUV")
                .Prompt("Use uv loop to replace default timer loop and other fb/indev timers")
                .Default(false);
        }

        if (LvUseNuttx.Value)
        {
            LvUseNuttxCustomInit = this.Config<bool>("LV_USE_NUTTX_CUSTOM_INIT")
                .Prompt("Use Custom Nuttx init API to open window and handle touchscreen")
                .Default(false);
        }

        if (LvUseNuttx.Value)
        {
            LvUseNuttxLcd = this.Config<bool>("LV_USE_NUTTX_LCD")
                .Prompt("Use NuttX LCD device")
                .Default(false);
        }

        if (LvUseNuttxLcd.Value)
        {
            SelectedNuttXLcdBufferSize = this.Choice<NuttXLcdBufferSize>(choice =>
            {
                choice.Prompt("NuttX LCD buffer size");
                choice.Default(NuttXLcdBufferSize.SingleBuffer);

                choice.Option(NuttXLcdBufferSize.SingleBuffer, "LV_NUTTX_LCD_SINGLE_BUFFER", "One screen-sized buffer");

                choice.Option(NuttXLcdBufferSize.DoubleBuffer, "LV_NUTTX_LCD_DOUBLE_BUFFER", "Two screen-sized buffer");

                choice.Option(NuttXLcdBufferSize.CustomBuffer, "LV_NUTTX_LCD_CUSTOM_BUFFER", "Custom-sized buffer");
            });
        }

        if (LvUseNuttxLcd.Value)
        {
            LvNuttxLcdBufferCount = this.Config<int>("LV_NUTTX_LCD_BUFFER_COUNT")
                .Default(0, when: () => SelectedNuttXLcdBufferSize.Is(NuttXLcdBufferSize.CustomBuffer))
                .Default(1, when: () => SelectedNuttXLcdBufferSize.Is(NuttXLcdBufferSize.SingleBuffer))
                .Default(2, when: () => SelectedNuttXLcdBufferSize.Is(NuttXLcdBufferSize.DoubleBuffer));
        }

        if (LvUseNuttxLcd.Value && SelectedNuttXLcdBufferSize.Is(NuttXLcdBufferSize.CustomBuffer))
        {
            LvNuttxLcdBufferSize = this.Config<int>("LV_NUTTX_LCD_BUFFER_SIZE")
                .Prompt("Custom partial buffer size (in number of rows)")
                .Default(60);
        }

        if (LvUseNuttx.Value)
        {
            LvUseNuttxTouchscreen = this.Config<bool>("LV_USE_NUTTX_TOUCHSCREEN")
                .Prompt("Use NuttX touchscreen driver")
                .Default(false);
        }

        LvUseLinuxDrm = this.Config<bool>("LV_USE_LINUX_DRM")
            .Prompt("Use Linux DRM device")
            .Default(false);

        LvUseTftEspi = this.Config<bool>("LV_USE_TFT_ESPI")
            .Prompt("Use TFT_eSPI driver")
            .Default(false);

        LvUseEvdev = this.Config<bool>("LV_USE_EVDEV")
            .Prompt("Use evdev input driver")
            .Default(false);

        LvUseLibinput = this.Config<bool>("LV_USE_LIBINPUT")
            .Prompt("Use libinput input driver")
            .Default(false);

        if (LvUseLibinput.Value)
        {
            LvLibinputBsd = this.Config<bool>("LV_LIBINPUT_BSD")
                .Prompt("Use the BSD variant of the libinput input driver")
                .Default(false);
        }

        if (LvUseLibinput.Value)
        {
            LvLibinputXkb = this.Config<bool>("LV_LIBINPUT_XKB")
                .Prompt("Enable full keyboard support via XKB")
                .Default(false);
        }

        LvUseSt7735 = this.Config<bool>("LV_USE_ST7735")
            .Prompt("Use ST7735 LCD driver")
            .Default(false);

        LvUseSt7789 = this.Config<bool>("LV_USE_ST7789")
            .Prompt("Use ST7789 LCD driver")
            .Default(false);

        LvUseSt7796 = this.Config<bool>("LV_USE_ST7796")
            .Prompt("Use ST7796 LCD driver")
            .Default(false);

        LvUseIli9341 = this.Config<bool>("LV_USE_ILI9341")
            .Prompt("Use ILI9341 LCD driver")
            .Default(false);

        LvUseGenericMipi = this.Config<bool>("LV_USE_GENERIC_MIPI")
            .Prompt("Generic MIPI driver")
            .Default(true, when: () => LvUseSt7735.Value || LvUseSt7789.Value || LvUseSt7796.Value || LvUseIli9341.Value);

        LvUseRenesasGlcdc = this.Config<bool>("LV_USE_RENESAS_GLCDC")
            .Prompt("Use Renesas GLCDC driver")
            .Default(false);

        if (Symbols.LvOsWindows.Value)
        {
            LvUseWindows = this.Config<bool>("LV_USE_WINDOWS")
                .Prompt("Use LVGL Windows backend")
                .Default(false);
        }

        LvUseOpengles = this.Config<bool>("LV_USE_OPENGLES")
            .Prompt("Use GLFW and OpenGL to open window on PC and handle mouse and keyboard")
            .Default(false);

        if (LvUseOpengles.Value)
        {
            LvUseOpenglesDebug = this.Config<bool>("LV_USE_OPENGLES_DEBUG")
                .Prompt("Enable debug mode for OpenGL")
                .Default(false);
        }

        LvUseQnx = this.Config<bool>("LV_USE_QNX")
            .Prompt("Use a QNX Screen window as a display")
            .Default(false);

        if (LvUseQnx.Value)
        {
            LvQnxBufCount = this.Config<int>("LV_QNX_BUF_COUNT")
                .Default(1);
        }
    }
}

internal sealed class LvglExamplesMenu : Menu
{
    public Config<bool> LvBuildExamples { get; private set; } = null!;

    internal LvglExamplesMenu() : base("Examples")
    {
        LvBuildExamples = this.Config<bool>("LV_BUILD_EXAMPLES")
            .Prompt("Enable the examples to be built")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);
    }
}

internal sealed class LvglDemosMenu : Menu
{
    public Config<bool> LvUseDemoWidgets { get; private set; } = null!;
    public Config<bool> LvUseDemoKeypadAndEncoder { get; private set; } = null!;
    public Config<bool> LvUseDemoBenchmark { get; private set; } = null!;
    public Config<bool> LvUseDemoRender { get; private set; } = null!;
    public Config<bool> LvUseDemoScroll { get; private set; } = null!;
    public Config<bool> LvUseDemoStress { get; private set; } = null!;
    public Config<bool> LvUseDemoTransform { get; private set; } = null!;
    public Config<bool> LvUseDemoMusic { get; private set; } = null!;
    public Config<bool> LvDemoMusicSquare { get; private set; } = null!;
    public Config<bool> LvDemoMusicLandscape { get; private set; } = null!;
    public Config<bool> LvDemoMusicRound { get; private set; } = null!;
    public Config<bool> LvDemoMusicLarge { get; private set; } = null!;
    public Config<bool> LvDemoMusicAutoPlay { get; private set; } = null!;
    public Config<bool> LvUseDemoFlexLayout { get; private set; } = null!;
    public Config<bool> LvUseDemoMultilang { get; private set; } = null!;
    public Config<bool> LvUseDemoVectorGraphic { get; private set; } = null!;

    internal LvglDemosMenu() : base("Demos")
    {
        LvUseDemoWidgets = this.Config<bool>("LV_USE_DEMO_WIDGETS")
            .Prompt("Show some widget")
            .Default(false);

        LvUseDemoKeypadAndEncoder = this.Config<bool>("LV_USE_DEMO_KEYPAD_AND_ENCODER")
            .Prompt("Demonstrate the usage of encoder and keyboard")
            .Default(false);

        if (Symbols.LvFontMontserrat14.Value && Symbols.LvFontMontserrat24.Value && LvUseDemoWidgets.Value)
        {
            LvUseDemoBenchmark = this.Config<bool>("LV_USE_DEMO_BENCHMARK")
                .Prompt("Benchmark your system")
                .Default(false);
        }

        LvUseDemoRender = this.Config<bool>("LV_USE_DEMO_RENDER")
            .Prompt("Render test for each primitives. Requires at least 480x272 display")
            .Default(false);

        LvUseDemoScroll = this.Config<bool>("LV_USE_DEMO_SCROLL")
            .Prompt("Scroll settings test for LVGL")
            .Default(false);

        LvUseDemoStress = this.Config<bool>("LV_USE_DEMO_STRESS")
            .Prompt("Stress test for LVGL")
            .Default(false);

        if (Symbols.LvFontMontserrat18.Value)
        {
            LvUseDemoTransform = this.Config<bool>("LV_USE_DEMO_TRANSFORM")
                .Prompt("Transform test for LVGL")
                .Default(false);
        }

        LvUseDemoMusic = this.Config<bool>("LV_USE_DEMO_MUSIC")
            .Prompt("Music player demo")
            .Default(false);

        if (LvUseDemoMusic.Value)
        {
            LvDemoMusicSquare = this.Config<bool>("LV_DEMO_MUSIC_SQUARE")
                .Prompt("Enable Square")
                .Default(false);
        }

        if (LvUseDemoMusic.Value)
        {
            LvDemoMusicLandscape = this.Config<bool>("LV_DEMO_MUSIC_LANDSCAPE")
                .Prompt("Enable Landscape")
                .Default(false);
        }

        if (LvUseDemoMusic.Value)
        {
            LvDemoMusicRound = this.Config<bool>("LV_DEMO_MUSIC_ROUND")
                .Prompt("Enable Round")
                .Default(false);
        }

        if (LvUseDemoMusic.Value)
        {
            LvDemoMusicLarge = this.Config<bool>("LV_DEMO_MUSIC_LARGE")
                .Prompt("Enable Large")
                .Default(false);
        }

        if (LvUseDemoMusic.Value)
        {
            LvDemoMusicAutoPlay = this.Config<bool>("LV_DEMO_MUSIC_AUTO_PLAY")
                .Prompt("Enable Auto play")
                .Default(false);
        }

        LvUseDemoFlexLayout = this.Config<bool>("LV_USE_DEMO_FLEX_LAYOUT")
            .Prompt("Flex layout previewer")
            .Default(false);

        LvUseDemoMultilang = this.Config<bool>("LV_USE_DEMO_MULTILANG")
            .Prompt("multi-language demo")
            .Default(false);

        if (Symbols.LvUseVectorGraphic.Value)
        {
            LvUseDemoVectorGraphic = this.Config<bool>("LV_USE_DEMO_VECTOR_GRAPHIC")
                .Prompt("vector graphic demo")
                .Default(false);
        }
    }
}

internal sealed class LvglLoggingMenu : Menu
{
    public enum DefaultLogVerbosity { Trace, Info, Warn, Error, User, None }
    public Config<bool> LvUseLog { get; private set; } = null!;
    public Choice<DefaultLogVerbosity> SelectedDefaultLogVerbosity { get; private set; } = null!;
    public Config<int> LvLogLevel { get; private set; } = null!;
    public Config<bool> LvLogPrintf { get; private set; } = null!;
    public Config<bool> LvLogUseTimestamp { get; private set; } = null!;
    public Config<bool> LvLogUseFileLine { get; private set; } = null!;
    public Config<bool> LvLogTraceMem { get; private set; } = null!;
    public Config<bool> LvLogTraceTimer { get; private set; } = null!;
    public Config<bool> LvLogTraceIndev { get; private set; } = null!;
    public Config<bool> LvLogTraceDispRefr { get; private set; } = null!;
    public Config<bool> LvLogTraceEvent { get; private set; } = null!;
    public Config<bool> LvLogTraceObjCreate { get; private set; } = null!;
    public Config<bool> LvLogTraceLayout { get; private set; } = null!;
    public Config<bool> LvLogTraceAnim { get; private set; } = null!;
    public Config<bool> LvLogTraceCache { get; private set; } = null!;

    internal LvglLoggingMenu() : base("Logging")
    {
        LvUseLog = this.Config<bool>("LV_USE_LOG")
            .Prompt("Enable the log module");

        SelectedDefaultLogVerbosity = this.Choice<DefaultLogVerbosity>(choice =>
        {
            choice.Prompt("Default log verbosity", when: () => LvUseLog.Value);
            choice.Default(DefaultLogVerbosity.Warn);
            choice.Help("Specify how important log should be added.");

            choice.Option(DefaultLogVerbosity.Trace, "LV_LOG_LEVEL_TRACE", "A lot of logs to give detailed information");

            choice.Option(DefaultLogVerbosity.Info, "LV_LOG_LEVEL_INFO", "Log important events");

            choice.Option(DefaultLogVerbosity.Warn, "LV_LOG_LEVEL_WARN", "Log if something unwanted happened but didn't cause a problem");

            choice.Option(DefaultLogVerbosity.Error, "LV_LOG_LEVEL_ERROR", "Only critical issues, when the system may fail");

            choice.Option(DefaultLogVerbosity.User, "LV_LOG_LEVEL_USER", "Only logs added by the user");

            choice.Option(DefaultLogVerbosity.None, "LV_LOG_LEVEL_NONE", "Do not log anything");
        });

        LvLogLevel = this.Config<int>("LV_LOG_LEVEL")
            .Default(0, when: () => SelectedDefaultLogVerbosity.Is(DefaultLogVerbosity.Trace))
            .Default(1, when: () => SelectedDefaultLogVerbosity.Is(DefaultLogVerbosity.Info))
            .Default(2, when: () => SelectedDefaultLogVerbosity.Is(DefaultLogVerbosity.Warn))
            .Default(3, when: () => SelectedDefaultLogVerbosity.Is(DefaultLogVerbosity.Error))
            .Default(4, when: () => SelectedDefaultLogVerbosity.Is(DefaultLogVerbosity.User))
            .Default(5, when: () => SelectedDefaultLogVerbosity.Is(DefaultLogVerbosity.None));

        LvLogPrintf = this.Config<bool>("LV_LOG_PRINTF")
            .Prompt("Print the log with 'printf'", when: () => LvUseLog.Value)
            .Help("Use printf for log output.\nIf not set the user needs to register a callback with `lv_log_register_print_cb`.");

        if (LvUseLog.Value)
        {
            LvLogUseTimestamp = this.Config<bool>("LV_LOG_USE_TIMESTAMP")
                .Prompt("Enable print timestamp")
                .Default(true);
        }

        if (LvUseLog.Value)
        {
            LvLogUseFileLine = this.Config<bool>("LV_LOG_USE_FILE_LINE")
                .Prompt("Enable print file and line number")
                .Default(true);
        }

        if (LvUseLog.Value)
        {
            LvLogTraceMem = this.Config<bool>("LV_LOG_TRACE_MEM")
                .Prompt("Enable/Disable LV_LOG_TRACE in mem module")
                .Default(true);
        }

        if (LvUseLog.Value)
        {
            LvLogTraceTimer = this.Config<bool>("LV_LOG_TRACE_TIMER")
                .Prompt("Enable/Disable LV_LOG_TRACE in timer module")
                .Default(true);
        }

        if (LvUseLog.Value)
        {
            LvLogTraceIndev = this.Config<bool>("LV_LOG_TRACE_INDEV")
                .Prompt("Enable/Disable LV_LOG_TRACE in indev module")
                .Default(true);
        }

        if (LvUseLog.Value)
        {
            LvLogTraceDispRefr = this.Config<bool>("LV_LOG_TRACE_DISP_REFR")
                .Prompt("Enable/Disable LV_LOG_TRACE in disp refr module")
                .Default(true);
        }

        if (LvUseLog.Value)
        {
            LvLogTraceEvent = this.Config<bool>("LV_LOG_TRACE_EVENT")
                .Prompt("Enable/Disable LV_LOG_TRACE in event module")
                .Default(true);
        }

        if (LvUseLog.Value)
        {
            LvLogTraceObjCreate = this.Config<bool>("LV_LOG_TRACE_OBJ_CREATE")
                .Prompt("Enable/Disable LV_LOG_TRACE in obj create module")
                .Default(true);
        }

        if (LvUseLog.Value)
        {
            LvLogTraceLayout = this.Config<bool>("LV_LOG_TRACE_LAYOUT")
                .Prompt("Enable/Disable LV_LOG_TRACE in layout module")
                .Default(true);
        }

        if (LvUseLog.Value)
        {
            LvLogTraceAnim = this.Config<bool>("LV_LOG_TRACE_ANIM")
                .Prompt("Enable/Disable LV_LOG_TRACE in anim module")
                .Default(true);
        }

        if (LvUseLog.Value)
        {
            LvLogTraceCache = this.Config<bool>("LV_LOG_TRACE_CACHE")
                .Prompt("Enable/Disable LV_LOG_TRACE in cache module")
                .Default(true);
        }
    }
}

internal sealed class LvglAssertsMenu : Menu
{
    public Config<bool> LvUseAssertNull { get; private set; } = null!;
    public Config<bool> LvUseAssertMalloc { get; private set; } = null!;
    public Config<bool> LvUseAssertStyle { get; private set; } = null!;
    public Config<bool> LvUseAssertMemIntegrity { get; private set; } = null!;
    public Config<bool> LvUseAssertObj { get; private set; } = null!;
    public Config<string> LvAssertHandlerInclude { get; private set; } = null!;

    internal LvglAssertsMenu() : base("Asserts")
    {
        LvUseAssertNull = this.Config<bool>("LV_USE_ASSERT_NULL")
            .Prompt("Check if the parameter is NULL. (Very fast, recommended)")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseAssertMalloc = this.Config<bool>("LV_USE_ASSERT_MALLOC")
            .Prompt("Checks if the memory is successfully allocated or no. (Very fast, recommended)")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvUseAssertStyle = this.Config<bool>("LV_USE_ASSERT_STYLE")
            .Prompt("Check if the styles are properly initialized. (Very fast, recommended)");

        LvUseAssertMemIntegrity = this.Config<bool>("LV_USE_ASSERT_MEM_INTEGRITY")
            .Prompt("Check the integrity of `lv_mem` after critical operations. (Slow)");

        LvUseAssertObj = this.Config<bool>("LV_USE_ASSERT_OBJ")
            .Prompt("Check NULL, the object's type and existence (e.g. not deleted). (Slow)");

        LvAssertHandlerInclude = this.Config<string>("LV_ASSERT_HANDLER_INCLUDE")
            .Prompt("Header to include for the custom assert function")
            .Default("assert.h")
            .Help("Add a custom handler when assert happens e.g. to restart the MCU");
    }
}

internal sealed class LvglDebugMenu : Menu
{
    public Config<bool> LvUseRefrDebug { get; private set; } = null!;
    public Config<bool> LvUseLayerDebug { get; private set; } = null!;
    public Config<bool> LvUseParallelDrawDebug { get; private set; } = null!;

    internal LvglDebugMenu() : base("Debug")
    {
        LvUseRefrDebug = this.Config<bool>("LV_USE_REFR_DEBUG")
            .Prompt("Draw random colored rectangles over the redrawn areas");

        LvUseLayerDebug = this.Config<bool>("LV_USE_LAYER_DEBUG")
            .Prompt("Draw a red overlay for ARGB layers and a green overlay for RGB layers");

        LvUseParallelDrawDebug = this.Config<bool>("LV_USE_PARALLEL_DRAW_DEBUG")
            .Prompt("Draw overlays with different colors for each draw_unit's tasks")
            .Help("Also add the index number of the draw unit on white background.\nFor layers add the index number of the draw unit on black background.");
    }
}

internal sealed class LvglOthersMenu2 : Menu
{
    public Config<bool> LvEnableGlobalCustom { get; private set; } = null!;
    public Config<string> LvGlobalCustomInclude { get; private set; } = null!;
    public Config<int> LvCacheDefSize { get; private set; } = null!;
    public Config<int> LvImageHeaderCacheDefCnt { get; private set; } = null!;
    public Config<int> LvGradientMaxStops { get; private set; } = null!;
    public Config<int> LvColorMixRoundOfs { get; private set; } = null!;
    public Config<bool> LvObjStyleCache { get; private set; } = null!;
    public Config<bool> LvUseObjId { get; private set; } = null!;
    public Config<bool> LvObjIdAutoAssign { get; private set; } = null!;
    public Config<bool> LvUseObjIdBuiltin { get; private set; } = null!;
    public Config<bool> LvUseObjProperty { get; private set; } = null!;
    public Config<bool> LvUseObjPropertyName { get; private set; } = null!;
    public Config<bool> LvUseVgLiteThorvg { get; private set; } = null!;
    public Config<bool> LvVgLiteThorvgLvglBlendSupport { get; private set; } = null!;
    public Config<bool> LvVgLiteThorvgYuvSupport { get; private set; } = null!;
    public Config<bool> LvVgLiteThorvgLinearGradientExtSupport { get; private set; } = null!;
    public Config<bool> LvVgLiteThorvg16pixelsAlign { get; private set; } = null!;
    public Config<int> LvVgLiteThorvgBufAddrAlign { get; private set; } = null!;
    public Config<bool> LvVgLiteThorvgThreadRender { get; private set; } = null!;

    internal LvglOthersMenu2() : base("Others")
    {
        LvEnableGlobalCustom = this.Config<bool>("LV_ENABLE_GLOBAL_CUSTOM")
            .Prompt("Enable 'lv_global' customization");

        if (LvEnableGlobalCustom.Value)
        {
            LvGlobalCustomInclude = this.Config<string>("LV_GLOBAL_CUSTOM_INCLUDE")
                .Prompt("Header to include for the custom 'lv_global' function")
                .Default("lv_global.h");
        }

        if (Symbols.LvUseDrawSw.Value)
        {
            LvCacheDefSize = this.Config<int>("LV_CACHE_DEF_SIZE")
                .Prompt("Default image cache size. 0 to disable caching")
                .Default(0)
                .Help("If only the built-in image formats are used there is no real advantage of caching.\n(I.e. no new image decoder is added).\n\nWith complex image decoders (e.g. PNG or JPG) caching can\nsave the continuous open/decode of images.\nHowever the opened images might consume additional RAM.");
        }

        if (Symbols.LvUseDrawSw.Value)
        {
            LvImageHeaderCacheDefCnt = this.Config<int>("LV_IMAGE_HEADER_CACHE_DEF_CNT")
                .Prompt("Default image header cache count. 0 to disable caching")
                .Default(0)
                .Help("If only the built-in image formats are used there is no real advantage of caching.\n(I.e. no new image decoder is added).\n\nWith complex image decoders (e.g. PNG or JPG) caching can\nsave the continuous getting header information of images.\nHowever the records of opened images headers might consume additional RAM.");
        }

        if (Symbols.LvUseDrawSw.Value)
        {
            LvGradientMaxStops = this.Config<int>("LV_GRADIENT_MAX_STOPS")
                .Prompt("Number of stops allowed per gradient")
                .Default(2)
                .Help("Increase this to allow more stops.\nThis adds (sizeof(lv_color_t) + 1) bytes per additional stop");
        }

        LvColorMixRoundOfs = this.Config<int>("LV_COLOR_MIX_ROUND_OFS")
            .Prompt("Adjust color mix functions rounding")
            .Default(128, when: static () => !Symbols.LvColorDepth32.Value)
            .Default(0, when: static () => Symbols.LvColorDepth32.Value)
            .Range(static () => RuleValue.From("0"), static () => RuleValue.From("254"))
            .Help("0: no adjustment, get the integer part of the result (round down)\n64: round up from x.75\n128: round up from half\n192: round up from x.25\n254: round up");

        LvObjStyleCache = this.Config<bool>("LV_OBJ_STYLE_CACHE")
            .Prompt("Use cache to speed up getting object style properties")
            .Default(false)
            .Help("Add 2 x 32 bit variables to each lv_obj_t to speed up getting style properties");

        LvUseObjId = this.Config<bool>("LV_USE_OBJ_ID")
            .Prompt("Add id field to obj")
            .Default(false);

        if (LvUseObjId.Value)
        {
            LvObjIdAutoAssign = this.Config<bool>("LV_OBJ_ID_AUTO_ASSIGN")
                .Prompt("Automatically assign an ID when obj is created")
                .Default(true);
        }

        if (LvUseObjId.Value)
        {
            LvUseObjIdBuiltin = this.Config<bool>("LV_USE_OBJ_ID_BUILTIN")
                .Prompt("Use builtin method to deal with obj ID")
                .Default(false);
        }

        LvUseObjProperty = this.Config<bool>("LV_USE_OBJ_PROPERTY")
            .Prompt("Use obj property set/get API")
            .Default(false);

        if (LvUseObjProperty.Value)
        {
            LvUseObjPropertyName = this.Config<bool>("LV_USE_OBJ_PROPERTY_NAME")
                .Prompt("Use name to access property")
                .Default(false)
                .Help("Add a name table to every widget class, so the property can be accessed by name.\nNote, the const table will increase flash usage.");
        }

        if (Symbols.LvUseThorvg.Value)
        {
            LvUseVgLiteThorvg = this.Config<bool>("LV_USE_VG_LITE_THORVG")
                .Prompt("VG-Lite Simulator")
                .Default(false)
                .Help("Use thorvg to simulate VG-Lite hardware behavior, it's useful\nfor debugging and testing on PC simulator. Enable LV_USE_THORVG,\nEither internal ThorVG or external ThorVG library is required.");
        }

        if (LvUseVgLiteThorvg.Value)
        {
            LvVgLiteThorvgLvglBlendSupport = this.Config<bool>("LV_VG_LITE_THORVG_LVGL_BLEND_SUPPORT")
                .Prompt("Enable LVGL blend mode support")
                .Default(false);
        }

        if (LvUseVgLiteThorvg.Value)
        {
            LvVgLiteThorvgYuvSupport = this.Config<bool>("LV_VG_LITE_THORVG_YUV_SUPPORT")
                .Prompt("Enable YUV color format support")
                .Default(false);
        }

        if (LvUseVgLiteThorvg.Value)
        {
            LvVgLiteThorvgLinearGradientExtSupport = this.Config<bool>("LV_VG_LITE_THORVG_LINEAR_GRADIENT_EXT_SUPPORT")
                .Prompt("Enable linear gradient extension support")
                .Default(false);
        }

        if (LvUseVgLiteThorvg.Value)
        {
            LvVgLiteThorvg16pixelsAlign = this.Config<bool>("LV_VG_LITE_THORVG_16PIXELS_ALIGN")
                .Prompt("Enable 16 pixels alignment")
                .Default(true);
        }

        if (LvUseVgLiteThorvg.Value)
        {
            LvVgLiteThorvgBufAddrAlign = this.Config<int>("LV_VG_LITE_THORVG_BUF_ADDR_ALIGN")
                .Prompt("Buffer address alignment")
                .Default(64);
        }

        if (LvUseVgLiteThorvg.Value)
        {
            LvVgLiteThorvgThreadRender = this.Config<bool>("LV_VG_LITE_THORVG_THREAD_RENDER")
                .Prompt("Enable multi-thread render")
                .Default(false);
        }
    }
}

internal sealed class LvglEnableBuiltInFontsMenu : Menu
{
    public Config<bool> LvFontMontserrat8 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat10 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat12 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat14 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat16 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat18 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat20 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat22 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat24 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat26 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat28 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat30 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat32 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat34 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat36 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat38 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat40 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat42 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat44 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat46 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat48 { get; private set; } = null!;
    public Config<bool> LvFontMontserrat28Compressed { get; private set; } = null!;
    public Config<bool> LvFontDejavu16PersianHebrew { get; private set; } = null!;
    public Config<bool> LvFontSimsun14Cjk { get; private set; } = null!;
    public Config<bool> LvFontSimsun16Cjk { get; private set; } = null!;
    public Config<bool> LvFontUnscii8 { get; private set; } = null!;
    public Config<bool> LvFontUnscii16 { get; private set; } = null!;

    internal LvglEnableBuiltInFontsMenu() : base("Enable built-in fonts")
    {
        LvFontMontserrat8 = this.Config<bool>("LV_FONT_MONTSERRAT_8")
            .Prompt("Enable Montserrat 8");

        LvFontMontserrat10 = this.Config<bool>("LV_FONT_MONTSERRAT_10")
            .Prompt("Enable Montserrat 10");

        LvFontMontserrat12 = this.Config<bool>("LV_FONT_MONTSERRAT_12")
            .Prompt("Enable Montserrat 12");

        LvFontMontserrat14 = this.Config<bool>("LV_FONT_MONTSERRAT_14")
            .Prompt("Enable Montserrat 14")
            .Default(true, when: static () => !Symbols.LvConfMinimal.Value);

        LvFontMontserrat16 = this.Config<bool>("LV_FONT_MONTSERRAT_16")
            .Prompt("Enable Montserrat 16");

        LvFontMontserrat18 = this.Config<bool>("LV_FONT_MONTSERRAT_18")
            .Prompt("Enable Montserrat 18");

        LvFontMontserrat20 = this.Config<bool>("LV_FONT_MONTSERRAT_20")
            .Prompt("Enable Montserrat 20");

        LvFontMontserrat22 = this.Config<bool>("LV_FONT_MONTSERRAT_22")
            .Prompt("Enable Montserrat 22");

        LvFontMontserrat24 = this.Config<bool>("LV_FONT_MONTSERRAT_24")
            .Prompt("Enable Montserrat 24");

        LvFontMontserrat26 = this.Config<bool>("LV_FONT_MONTSERRAT_26")
            .Prompt("Enable Montserrat 26");

        LvFontMontserrat28 = this.Config<bool>("LV_FONT_MONTSERRAT_28")
            .Prompt("Enable Montserrat 28");

        LvFontMontserrat30 = this.Config<bool>("LV_FONT_MONTSERRAT_30")
            .Prompt("Enable Montserrat 30");

        LvFontMontserrat32 = this.Config<bool>("LV_FONT_MONTSERRAT_32")
            .Prompt("Enable Montserrat 32");

        LvFontMontserrat34 = this.Config<bool>("LV_FONT_MONTSERRAT_34")
            .Prompt("Enable Montserrat 34");

        LvFontMontserrat36 = this.Config<bool>("LV_FONT_MONTSERRAT_36")
            .Prompt("Enable Montserrat 36");

        LvFontMontserrat38 = this.Config<bool>("LV_FONT_MONTSERRAT_38")
            .Prompt("Enable Montserrat 38");

        LvFontMontserrat40 = this.Config<bool>("LV_FONT_MONTSERRAT_40")
            .Prompt("Enable Montserrat 40");

        LvFontMontserrat42 = this.Config<bool>("LV_FONT_MONTSERRAT_42")
            .Prompt("Enable Montserrat 42");

        LvFontMontserrat44 = this.Config<bool>("LV_FONT_MONTSERRAT_44")
            .Prompt("Enable Montserrat 44");

        LvFontMontserrat46 = this.Config<bool>("LV_FONT_MONTSERRAT_46")
            .Prompt("Enable Montserrat 46");

        LvFontMontserrat48 = this.Config<bool>("LV_FONT_MONTSERRAT_48")
            .Prompt("Enable Montserrat 48");

        LvFontMontserrat28Compressed = this.Config<bool>("LV_FONT_MONTSERRAT_28_COMPRESSED")
            .Prompt("Enable Montserrat 28 compressed");

        LvFontDejavu16PersianHebrew = this.Config<bool>("LV_FONT_DEJAVU_16_PERSIAN_HEBREW")
            .Prompt("Enable Dejavu 16 Persian, Hebrew, Arabic letters");

        LvFontSimsun14Cjk = this.Config<bool>("LV_FONT_SIMSUN_14_CJK")
            .Prompt("Enable Simsun 14 CJK");

        LvFontSimsun16Cjk = this.Config<bool>("LV_FONT_SIMSUN_16_CJK")
            .Prompt("Enable Simsun 16 CJK");

        LvFontUnscii8 = this.Config<bool>("LV_FONT_UNSCII_8")
            .Prompt("Enable UNSCII 8 (Perfect monospace font)")
            .Default(true, when: static () => Symbols.LvConfMinimal.Value);

        LvFontUnscii16 = this.Config<bool>("LV_FONT_UNSCII_16")
            .Prompt("Enable UNSCII 16 (Perfect monospace font)");
    }
}
