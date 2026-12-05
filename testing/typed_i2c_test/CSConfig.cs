using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedI2cTest;

internal sealed class TypedI2cTestMenu : Menu
{
    public Config<bool> TestingTypedI2cTest { get; private set; } = null!;
    public Config<string> TestingTypedI2cTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedI2cTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedI2cTestStacksize { get; private set; } = null!;

    internal TypedI2cTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedI2cTest = this.Config<bool>("TESTING_TYPED_I2C_TEST")
                .Prompt("Typed I2C bus diagnostic and transfer test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for OS_FAMILY_I2C:\ninfo/state inspection, 7-bit address scan, register write/read, and 9-clock bus recovery.");

            if (TestingTypedI2cTest.Value)
            {
                TestingTypedI2cTestProgname = this.Config<string>("TESTING_TYPED_I2C_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("typed_i2c_test");

                TestingTypedI2cTestPriority = this.Config<int>("TESTING_TYPED_I2C_TEST_PRIORITY")
                    .Prompt("Typed I2C test task priority")
                    .Default(100);

                TestingTypedI2cTestStacksize = this.Config<int>("TESTING_TYPED_I2C_TEST_STACKSIZE")
                    .Prompt("Typed I2C test stack size")
                    .Default(4096);
            }
        }
    }
}
