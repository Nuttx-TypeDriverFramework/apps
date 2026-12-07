using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedJpegTest;

internal sealed class TypedJpegTestMenu : Menu
{
    public Config<bool> TestingTypedJpegTest { get; private set; } = null!;
    public Config<string> TestingTypedJpegTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedJpegTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedJpegTestStacksize { get; private set; } = null!;

    internal TypedJpegTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedJpegTest = this.Config<bool>("TESTING_TYPED_JPEG_TEST")
                .Prompt("Typed hardware JPEG codec verification test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for OS_FAMILY_JPEG\n(e.g. STM32H743 JPGDEC + MDMA): inspect codec capabilities and\ncounters, verify encode/probe/decode roundtrips across chroma\nsubsamplings, pixel formats, odd dimensions, and crop/clip rects,\nbenchmark full-frame throughput, render a live decoded scene onto\nOS_ALIAS_DISPLAY, and decode VFS .jpg files.");

            if (TestingTypedJpegTest.Value)
            {
                TestingTypedJpegTestProgname = this.Config<string>("TESTING_TYPED_JPEG_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("jpeg_test");

                TestingTypedJpegTestPriority = this.Config<int>("TESTING_TYPED_JPEG_TEST_PRIORITY")
                    .Prompt("Typed jpeg test task priority")
                    .Default(100);

                TestingTypedJpegTestStacksize = this.Config<int>("TESTING_TYPED_JPEG_TEST_STACKSIZE")
                    .Prompt("Typed jpeg test stack size")
                    .Default(6144);
            }
        }
    }
}
