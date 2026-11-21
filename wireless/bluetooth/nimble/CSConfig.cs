using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Wireless.Bluetooth.Nimble;

internal sealed class NimbleMenu : Menu
{
    public enum NimBLEBleVersion { Value50, Value51, Value52, Value53 }
    public Config<bool> Nimble { get; private set; } = null!;
    public Config<string> NimbleRef { get; private set; } = null!;
    public Config<int> NimbleCalloutThreadStacksize { get; private set; } = null!;
    public Config<bool> NimbleDebugError { get; private set; } = null!;
    public Config<bool> NimbleDebugWarn { get; private set; } = null!;
    public Config<bool> NimbleDebugInfo { get; private set; } = null!;
    public Config<bool> NimbleTinycrypt { get; private set; } = null!;
    public Config<bool> NimbleMesh { get; private set; } = null!;
    public NimbleNimBLERoleConfigurationMenu NimBLERoleConfiguration { get; private set; } = null!;
    public Choice<NimBLEBleVersion> SelectedNimBLEBleVersion { get; private set; } = null!;
    public Config<int> NimbleBleVersion { get; private set; } = null!;
    public NimbleNimBLEBleFeaturesMenu NimBLEBleFeatures { get; private set; } = null!;
    public NimbleNimBLEBleHostConfigurationMenu NimBLEBleHostConfiguration { get; private set; } = null!;
    public Config<int> NimbleBleAttPrefferedMtu { get; private set; } = null!;
    public Config<int> NimbleL2capCocMaxNum { get; private set; } = null!;
    public NimbleNimBLEBlePrivacyAndSecuritySettingsMenu NimBLEBlePrivacyAndSecuritySettings { get; private set; } = null!;
    public NimbleNimBLEMemoryConfigurationMenu NimBLEMemoryConfiguration { get; private set; } = null!;
    public Config<bool> NimblePortingExample { get; private set; } = null!;
    public Config<int> NimblePortingExampleStacksize { get; private set; } = null!;

    internal NimbleMenu()
    {
        if (!Symbols.WirelessBluetoothHost.Value)
        {
            Nimble = this.Config<bool>("NIMBLE")
                .Prompt("Apache NimBLE (BLE host-layer)")
                .Default(false)
                .Help("Enable Apache NimBLE Bluetooth Low Energy\nhost-layer stack.");
        }

        if (Nimble.Value)
        {
            NimbleRef = this.Config<string>("NIMBLE_REF")
                .Prompt("Version")
                .Default("b6831813cfe6da9b25c8be7136b40ce060bf9710")
                .Help("Git ref name to use when downloading from NimBLE repo");

            NimbleCalloutThreadStacksize = this.Config<int>("NIMBLE_CALLOUT_THREAD_STACKSIZE")
                .Prompt("Stack size of NimBLE NPL callout thread")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            if (Symbols.DebugFeatures.Value)
            {
                if (Symbols.DebugError.Value)
                {
                    NimbleDebugError = this.Config<bool>("NIMBLE_DEBUG_ERROR")
                        .Prompt("Apache NimBLE error output")
                        .Default(false);
                }

                if (Symbols.DebugError.Value)
                {
                    NimbleDebugWarn = this.Config<bool>("NIMBLE_DEBUG_WARN")
                        .Prompt("Apache NimBLE warnings output")
                        .Default(false);
                }

                if (Symbols.DebugInfo.Value)
                {
                    NimbleDebugInfo = this.Config<bool>("NIMBLE_DEBUG_INFO")
                        .Prompt("Apache NimBLE informational debug output")
                        .Default(false);
                }
            }

            NimbleTinycrypt = this.Config<bool>("NIMBLE_TINYCRYPT")
                .Prompt("Apache NimBLE tinycrypt support")
                .Default(true);

            if (Symbols.Experimental.Value)
            {
                NimbleMesh = this.Config<bool>("NIMBLE_MESH")
                    .Prompt("Apache NimBLE mesh support")
                    .Default(false);
            }

            NimBLERoleConfiguration = this.Add(new NimbleNimBLERoleConfigurationMenu());

            SelectedNimBLEBleVersion = this.Choice<NimBLEBleVersion>(choice =>
            {
                choice.Prompt("NimBLE BLE version");
                choice.Default(NimBLEBleVersion.Value50);

                choice.Option(NimBLEBleVersion.Value50, "NIMBLE_BLE_VERSION_50", "NimBLE BLE version 5.0");

                choice.Option(NimBLEBleVersion.Value51, "NIMBLE_BLE_VERSION_51", "NimBLE BLE version 5.1");

                choice.Option(NimBLEBleVersion.Value52, "NIMBLE_BLE_VERSION_52", "NimBLE BLE version 5.2");

                choice.Option(NimBLEBleVersion.Value53, "NIMBLE_BLE_VERSION_53", "NimBLE BLE version 5.3");
            });

            NimbleBleVersion = this.Config<int>("NIMBLE_BLE_VERSION")
                .Default(50, when: () => SelectedNimBLEBleVersion.Is(NimBLEBleVersion.Value50))
                .Default(51, when: () => SelectedNimBLEBleVersion.Is(NimBLEBleVersion.Value51))
                .Default(52, when: () => SelectedNimBLEBleVersion.Is(NimBLEBleVersion.Value52))
                .Default(53, when: () => SelectedNimBLEBleVersion.Is(NimBLEBleVersion.Value53));

            NimBLEBleFeatures = this.Add(new NimbleNimBLEBleFeaturesMenu());

            NimBLEBleHostConfiguration = this.Add(new NimbleNimBLEBleHostConfigurationMenu());

            NimbleBleAttPrefferedMtu = this.Config<int>("NIMBLE_BLE_ATT_PREFFERED_MTU")
                .Prompt("NimBLE preferred MTU size")
                .Default(256);

            NimbleL2capCocMaxNum = this.Config<int>("NIMBLE_L2CAP_COC_MAX_NUM")
                .Prompt("NimBLE maximum number of connection oriented channels")
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("9"))
                .Default(0)
                .Help("When set to 0, BLE COC is disabled");

            NimBLEBlePrivacyAndSecuritySettings = this.Add(new NimbleNimBLEBlePrivacyAndSecuritySettingsMenu());

            NimBLEMemoryConfiguration = this.Add(new NimbleNimBLEMemoryConfigurationMenu());

            NimblePortingExample = this.Config<bool>("NIMBLE_PORTING_EXAMPLE")
                .Prompt("Apache NimBLE NuttX porting example")
                .Default(true);

            if (NimblePortingExample.Value)
            {
                NimblePortingExampleStacksize = this.Config<int>("NIMBLE_PORTING_EXAMPLE_STACKSIZE")
                    .Prompt("Apache NimBLE NuttX porting example stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }
        }
    }
}

internal sealed class NimbleNimBLERoleConfigurationMenu : Menu
{
    public Config<bool> NimbleRoleBroadcaster { get; private set; } = null!;
    public Config<bool> NimbleRoleCentral { get; private set; } = null!;
    public Config<bool> NimbleRoleObserver { get; private set; } = null!;
    public Config<bool> NimbleRolePeripheral { get; private set; } = null!;

    internal NimbleNimBLERoleConfigurationMenu() : base("NimBLE role configuration")
    {
        NimbleRoleBroadcaster = this.Config<bool>("NIMBLE_ROLE_BROADCASTER")
            .Prompt("NimBLE broadcaster role")
            .Default(false);

        NimbleRoleCentral = this.Config<bool>("NIMBLE_ROLE_CENTRAL")
            .Prompt("NimBLE central role")
            .Default(false);

        NimbleRoleObserver = this.Config<bool>("NIMBLE_ROLE_OBSERVER")
            .Prompt("NimBLE observer role")
            .Default(false);

        NimbleRolePeripheral = this.Config<bool>("NIMBLE_ROLE_PERIPHERAL")
            .Prompt("NimBLE peripheral role")
            .Default(false);
    }
}

internal sealed class NimbleNimBLEBleFeaturesMenu : Menu
{
    public Config<bool> NimbleBleSubrating { get; private set; } = null!;
    public Config<bool> NimbleBleExtAdv { get; private set; } = null!;
    public Config<int> NimbleBleExtAdvMaxSize { get; private set; } = null!;
    public Config<int> NimbleBleMaxConn { get; private set; } = null!;
    public Config<int> NimbleBleMaxPeriodicSyncs { get; private set; } = null!;
    public Config<int> NimbleBleMultiAdvInstances { get; private set; } = null!;
    public Config<bool> NimbleBlePeriodicAdv { get; private set; } = null!;
    public Config<int> NimbleBlePeriodicAdvSyncTransfer { get; private set; } = null!;
    public Config<bool> NimbleBlePowerControl { get; private set; } = null!;
    public Config<bool> NimbleBleWhitelist { get; private set; } = null!;

    internal NimbleNimBLEBleFeaturesMenu() : base("NimBLE BLE features")
    {
        NimbleBleSubrating = this.Config<bool>("NIMBLE_BLE_SUBRATING")
            .Prompt("NimBLE connection subrating support")
            .Default(false);

        NimbleBleExtAdv = this.Config<bool>("NIMBLE_BLE_EXT_ADV")
            .Prompt("NimBLE extended advertising support")
            .Default(false);

        if (NimbleBleExtAdv.Value)
        {
            NimbleBleExtAdvMaxSize = this.Config<int>("NIMBLE_BLE_EXT_ADV_MAX_SIZE")
                .Prompt("NimBLE extended advertising maximum size")
                .Range(static () => RuleValue.From("31"), static () => RuleValue.From("1650"))
                .Default(31);
        }

        NimbleBleMaxConn = this.Config<int>("NIMBLE_BLE_MAX_CONN")
            .Prompt("NimBLE maximum number of connections")
            .Default(1);

        NimbleBleMaxPeriodicSyncs = this.Config<int>("NIMBLE_BLE_MAX_PERIODIC_SYNCS")
            .Prompt("NimBLE maximum number of period syncs")
            .Default(1);

        NimbleBleMultiAdvInstances = this.Config<int>("NIMBLE_BLE_MULTI_ADV_INSTANCES")
            .Prompt("NimBLE number of multi-advertising instances")
            .Default(0)
            .Help("The total number of advertising instances is this number plus 1");

        NimbleBlePeriodicAdv = this.Config<bool>("NIMBLE_BLE_PERIODIC_ADV")
            .Prompt("NimBLE periodic advertising support")
            .Default(false);

        if ((RuleValue)(NimbleBlePeriodicAdv.Value) & Symbols.NimbleBleVersion.Raw > RuleValue.From("50"))
        {
            NimbleBlePeriodicAdvSyncTransfer = this.Config<int>("NIMBLE_BLE_PERIODIC_ADV_SYNC_TRANSFER")
                .Prompt("NimBLE periodic advertising sync transfer support")
                .Default(0);
        }

        if (Symbols.NimbleBleVersion.Raw > RuleValue.From("51"))
        {
            NimbleBlePowerControl = this.Config<bool>("NIMBLE_BLE_POWER_CONTROL")
                .Prompt("NimBLE BLE LE power control support")
                .Default(false);
        }

        NimbleBleWhitelist = this.Config<bool>("NIMBLE_BLE_WHITELIST")
            .Prompt("NimBLE BLE whitelist support")
            .Default(false);
    }
}

internal sealed class NimbleNimBLEBleHostConfigurationMenu : Menu
{
    public Config<bool> NimbleHsFlowCtrl { get; private set; } = null!;

    internal NimbleNimBLEBleHostConfigurationMenu() : base("NimBLE BLE Host configuration")
    {
        NimbleHsFlowCtrl = this.Config<bool>("NIMBLE_HS_FLOW_CTRL")
            .Prompt("NimBLE Host flow control enable")
            .Default(false);
    }
}

internal sealed class NimbleNimBLEBlePrivacyAndSecuritySettingsMenu : Menu
{
    public Config<int> NimbleBleRpaTimeout { get; private set; } = null!;
    public Config<bool> NimbleBleSmBonding { get; private set; } = null!;
    public Config<bool> NimbleBleSmLegacy { get; private set; } = null!;
    public Config<bool> NimbleBleSmSc { get; private set; } = null!;
    public Config<bool> NimbleBleSmScDebug { get; private set; } = null!;
    public Config<bool> NimbleBleSmScOnly { get; private set; } = null!;

    internal NimbleNimBLEBlePrivacyAndSecuritySettingsMenu() : base("NimBLE BLE privacy and security settings")
    {
        NimbleBleRpaTimeout = this.Config<int>("NIMBLE_BLE_RPA_TIMEOUT")
            .Prompt("NimBLE BLE RPA timeout")
            .Default(300)
            .Help("The rate that new random addresses should be generated (seconds)");

        NimbleBleSmBonding = this.Config<bool>("NIMBLE_BLE_SM_BONDING")
            .Prompt("NimBLE BLE bonding enable")
            .Default(true)
            .Help("Enables bonding (persistence and restoration of secure links)");

        NimbleBleSmLegacy = this.Config<bool>("NIMBLE_BLE_SM_LEGACY")
            .Prompt("NimBLE security manager legacy pairing")
            .Default(true);

        NimbleBleSmSc = this.Config<bool>("NIMBLE_BLE_SM_SC")
            .Prompt("NimBLE security manager secure connections")
            .Default(true);

        if (NimbleBleSmSc.Value)
        {
            NimbleBleSmScDebug = this.Config<bool>("NIMBLE_BLE_SM_SC_DEBUG")
                .Prompt("NimBLE secure connections debug mode")
                .Default(false);

            NimbleBleSmScOnly = this.Config<bool>("NIMBLE_BLE_SM_SC_ONLY")
                .Prompt("NimBLE secure connections pairing only")
                .Default(false);
        }
    }
}

internal sealed class NimbleNimBLEMemoryConfigurationMenu : Menu
{
    public Config<int> NimbleMsys1BlockCount { get; private set; } = null!;
    public Config<int> NimbleMsys1BlockSize { get; private set; } = null!;
    public Config<int> NimbleMsys2BlockCount { get; private set; } = null!;
    public Config<int> NimbleMsys2BlockSize { get; private set; } = null!;

    internal NimbleNimBLEMemoryConfigurationMenu() : base("NimBLE memory configuration")
    {
        NimbleMsys1BlockCount = this.Config<int>("NIMBLE_MSYS_1_BLOCK_COUNT")
            .Prompt("NimBLE MSYS_1 block count")
            .Default(12);

        NimbleMsys1BlockSize = this.Config<int>("NIMBLE_MSYS_1_BLOCK_SIZE")
            .Prompt("NimBLE MSYS_1 block size")
            .Default(292);

        NimbleMsys2BlockCount = this.Config<int>("NIMBLE_MSYS_2_BLOCK_COUNT")
            .Prompt("NimBLE MSYS_2 block count")
            .Default(0);

        NimbleMsys2BlockSize = this.Config<int>("NIMBLE_MSYS_2_BLOCK_SIZE")
            .Prompt("NimBLE MSYS_2 block size")
            .Default(0);
    }
}
