using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Codecs;

internal sealed class CodecsMenu : Menu
{
    public Config<bool> NetutilsCodecs { get; private set; } = null!;
    public Config<bool> CodecsBase64 { get; private set; } = null!;
    public Config<bool> CodecsHashMd5 { get; private set; } = null!;
    public Config<bool> CodecsUrlcode { get; private set; } = null!;
    public Config<bool> CodecsUrlcodeNewmemory { get; private set; } = null!;
    public Config<bool> CodecsAvrUrlcode { get; private set; } = null!;

    internal CodecsMenu()
    {
        NetutilsCodecs = this.Config<bool>("NETUTILS_CODECS")
            .Prompt("CODEC Library")
            .Default(false)
            .Help("Enables the netutils/code library: Base64 coding, URL coding, MD5.");

        if (NetutilsCodecs.Value)
        {
            CodecsBase64 = this.Config<bool>("CODECS_BASE64")
                .Prompt("Base 64 Support")
                .Default(false)
                .Help("Enables support for the following interfaces: base64_encode(),\nbase64_decode(), base64w_encode(), and base64w_decode(),\n\nContributed NuttX by Darcy Gong.");

            CodecsHashMd5 = this.Config<bool>("CODECS_HASH_MD5")
                .Prompt("MD5 Support")
                .Default(false)
                .Help("Enables support for the following interfaces: md5_init(),\nmd5_update(), md5_final(), md5_transform(), md5_sum() and\nmd5_hash()\n\nContributed NuttX by Darcy Gong.");

            CodecsUrlcode = this.Config<bool>("CODECS_URLCODE")
                .Prompt("URL Decode Support")
                .Default(false)
                .Help("Enables support for the following interfaces: urlencode() and\nurldecode()\n\nContributed NuttX by Darcy Gong.");

            CodecsUrlcodeNewmemory = this.Config<bool>("CODECS_URLCODE_NEWMEMORY")
                .Prompt("URL Allocating Decode Support")
                .Default(false)
                .Help("Enables support for the following interfaces: url_encode() and\nurl_decode()\n\nContributed NuttX by Darcy Gong.");

            CodecsAvrUrlcode = this.Config<bool>("CODECS_AVR_URLCODE")
                .Prompt("URL Raw Decode Support")
                .Default(false)
                .Help("Enables support for the following interfaces: urlrawdecode() and\nurlrawencode()\n\nContributed NuttX by Darcy Gong.");
        }
    }
}
