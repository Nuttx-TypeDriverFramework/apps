using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedGfx2dTest;

internal sealed class TypedGfx2dTestMenu : Menu
{
    public Config<bool> TestingTypedGfx2dTest { get; private set; } = null!;
    public Config<string> TestingTypedGfx2dTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedGfx2dTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedGfx2dTestStacksize { get; private set; } = null!;

    internal TypedGfx2dTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedGfx2dTest = this.Config<bool>("TESTING_TYPED_GFX2D_TEST")
                .Prompt("Typed 2D graphics accelerator (DMA2D) verification test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for OS_FAMILY_GFX2D\n(e.g. STM32H7 DMA2D): inspect capabilities/state, verify R2M fill,\nM2M/PFC blit with byte-granular padded RGB888 stride, Porter-Duff\nSrcOver blending, multi-chunk tinted A8 mask batches, memory bandwidth\nbenchmarks, live LTDC visual demo, and concurrent DMA2D+LTDC stress.");

            if (TestingTypedGfx2dTest.Value)
            {
                TestingTypedGfx2dTestProgname = this.Config<string>("TESTING_TYPED_GFX2D_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("gfx2d_test");

                TestingTypedGfx2dTestPriority = this.Config<int>("TESTING_TYPED_GFX2D_TEST_PRIORITY")
                    .Prompt("Typed gfx2d test task priority")
                    .Default(100);

                TestingTypedGfx2dTestStacksize = this.Config<int>("TESTING_TYPED_GFX2D_TEST_STACKSIZE")
                    .Prompt("Typed gfx2d test stack size")
                    .Default(4096);
            }
        }
    }
}
