using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Nxglyphs;

internal sealed class NxglyphsMenu : Menu
{
    public Config<bool> NxglyphsLargeIcons { get; private set; } = null!;
    public Config<Hex> NxglyphsBackgroundcolor { get; private set; } = null!;

    internal NxglyphsMenu()
    {
        if (Symbols.Nxwidgets.Value)
        {
            NxglyphsLargeIcons = this.Config<bool>("NXGLYPHS_LARGE_ICONS")
                .Default(false);

            NxglyphsBackgroundcolor = this.Config<Hex>("NXGLYPHS_BACKGROUNDCOLOR")
                .Prompt("Background Color")
                .Default(static () => RuleValue.From("0x97"), when: static () => Symbols.NxwidgetsBpp.Raw == RuleValue.From("8"))
                .Default(static () => RuleValue.From("0x95fa"), when: static () => Symbols.NxwidgetsBpp.Raw == RuleValue.From("16"))
                .Default(static () => RuleValue.From("0x94bdd7"), when: static () => Symbols.NxwidgetsBpp.Raw == RuleValue.From("24") | Symbols.NxwidgetsBpp.Raw == RuleValue.From("32"))
                .Help("Normal background color.  Default: RGB(148,189,215)");
        }
    }
}
