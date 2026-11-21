using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Libjpeg;

internal sealed class LibjpegMenu : Menu
{
    public Config<bool> Libjpeg { get; private set; } = null!;
    public Config<string> LibjpegVer { get; private set; } = null!;
    public Config<string> LibjpegTempDir { get; private set; } = null!;

    internal LibjpegMenu()
    {
        Libjpeg = this.Config<bool>("LIBJPEG")
            .Prompt("libjpeg")
            .Default(false)
            .Help("Enable libjpeg.\nThis package contains C software to implement JPEG image encoding, decoding,\nand transcoding.  JPEG is a standardized compression method for full-color\nand grayscale images.\nThe distributed programs provide conversion between JPEG JFIF format and\nimage files in PBMPLUS PPM/PGM, GIF, BMP, and Targa file formats.  The\ncore compression and decompression library can easily be reused in other\nprograms, such as image viewers.  The package is highly portable C code;\nwe have tested it on many machines ranging from PCs to Crays.\nlibjpeg is provided from http://www.ijg.org/");

        if (Libjpeg.Value)
        {
            LibjpegVer = this.Config<string>("LIBJPEG_VER")
                .Prompt("libjpeg version")
                .Default("9c");

            LibjpegTempDir = this.Config<string>("LIBJPEG_TEMP_DIR")
                .Prompt("Temporary directory")
                .Default("/mnt/spif/")
                .Help("This is the directory path including the trailing slash '/'\nto store the temporary files created by libjpeg.");
        }
    }
}
