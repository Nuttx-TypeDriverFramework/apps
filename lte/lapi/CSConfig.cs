using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Lte.Lapi;

internal sealed class LapiMenu : Menu
{
    public Config<bool> LteLapi { get; private set; } = null!;
    public Config<bool> LteLapiDebugMsg { get; private set; } = null!;
    public Config<bool> LteLapiKeepCompatibility { get; private set; } = null!;
    public Config<bool> LteLapiLogAccess { get; private set; } = null!;
    public Config<bool> LteLapiEnableDeprecatedApi { get; private set; } = null!;

    internal LapiMenu()
    {
        LteLapi = this.Config<bool>("LTE_LAPI", isMenu: true)
            .Prompt("LTE Configuration Library")
            .Default(false)
            .Help("Enable the LTE Configuration Library.");

        if (LteLapi.Value)
        {
            if (Symbols.DebugNetError.Value)
            {
                LteLapiDebugMsg = this.Config<bool>("LTE_LAPI_DEBUG_MSG")
                    .Prompt("Enable debug output messages")
                    .Default(false);
            }

            LteLapiKeepCompatibility = this.Config<bool>("LTE_LAPI_KEEP_COMPATIBILITY")
                .Prompt("Keep the LTE library compatible.")
                .Default(false)
                .Help("lte_get_operator_sync, lte_get_imsi_sync, lte_get_imei_sync, lte_get_phoneno_sync,\nthese functions have changed their specifications to specify the length of the\nargument string. Functions in the old spec will be discarded, but enabling this\noption makes you be able to use them.\nFurthermore, this option will be removed in the near future, and functions in\nthe old spec will be completely discarded.");

            LteLapiLogAccess = this.Config<bool>("LTE_LAPI_LOG_ACCESS")
                .Prompt("Enable the log access API")
                .Default(false)
                .Help("Enable these log access APIs: lte_log_open, lte_log_close,\nlte_log_read, lte_log_lseek, lte_log_remove.");

            LteLapiEnableDeprecatedApi = this.Config<bool>("LTE_LAPI_ENABLE_DEPRECATED_API")
                .Prompt("Enable deprecated API")
                .Default(true)
                .Help("If your application does not use the deprecated APIs,\nthis option can help to reduce memory usage.\nDeprecated APIs are asynchronous APIs except lte_activate_pdn.\nSee include/lte/lte_api.h for a list of asynchronous APIs.\nDeprecated APIs will be removed in the future,\nplease use the synchronous API instead.");
        }
    }
}
