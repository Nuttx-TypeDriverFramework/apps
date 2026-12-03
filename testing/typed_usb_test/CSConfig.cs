using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedUsbTest;

internal sealed class TypedUsbTestMenu : Menu
{
    public Config<bool> TestingTypedUsbTest { get; private set; } = null!;
    public Config<string> TestingTypedUsbTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedUsbTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedUsbTestStacksize { get; private set; } = null!;

    internal TypedUsbTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedUsbTest = this.Config<bool>("TESTING_TYPED_USB_TEST")
                .Prompt("Typed USB device & composite function verification test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for OS_FAMILY_USB_DEV,\nOS_FAMILY_USB_SERIAL (CDC-ACM), OS_FAMILY_USB_BULK (Vendor Bulk),\nOS_FAMILY_USB_MSC (Card Reader), and OS_FAMILY_USB_NET (CDC-NCM).");

            if (TestingTypedUsbTest.Value)
            {
                TestingTypedUsbTestProgname = this.Config<string>("TESTING_TYPED_USB_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("typed_usb_test");

                TestingTypedUsbTestPriority = this.Config<int>("TESTING_TYPED_USB_TEST_PRIORITY")
                    .Prompt("Typed USB test task priority")
                    .Default(100);

                TestingTypedUsbTestStacksize = this.Config<int>("TESTING_TYPED_USB_TEST_STACKSIZE")
                    .Prompt("Typed USB test stack size")
                    .Default(6144);
            }
        }
    }
}
