using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Nxwidgets.UnitTests;

internal sealed class UnitTestsMenu : Menu
{
    public UnitTestsUnitTestsMenu UnitTests { get; private set; } = null!;

    internal UnitTestsMenu()
    {
        UnitTests = this.Add(new UnitTestsUnitTestsMenu());
    }
}

internal sealed class UnitTestsUnitTestsMenu : Menu
{
    public Config<Tristate> NxwidgetsUnittestCbutton { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestCbuttonarray { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestCcheckbox { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestCglyphbutton { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestCglyphsliderhorizontal { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestCimage { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestCkeypad { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestClabel { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestClatchbutton { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestClatchbuttonarray { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestClistbox { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestCprogressbar { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestCradiobutton { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestCscrollbarhorizontal { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestCscrollbarvertical { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestCsliderhorizonal { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestCslidervertical { get; private set; } = null!;
    public Config<Tristate> NxwidgetsUnittestCtextbox { get; private set; } = null!;

    internal UnitTestsUnitTestsMenu() : base("Unit Tests")
    {
        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestCbutton = this.Config<Tristate>("NXWIDGETS_UNITTEST_CBUTTON")
                .Prompt("CButton")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestCbuttonarray = this.Config<Tristate>("NXWIDGETS_UNITTEST_CBUTTONARRAY")
                .Prompt("CButtonArray")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestCcheckbox = this.Config<Tristate>("NXWIDGETS_UNITTEST_CCHECKBOX")
                .Prompt("CCheckBox")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestCglyphbutton = this.Config<Tristate>("NXWIDGETS_UNITTEST_CGLYPHBUTTON")
                .Prompt("CGlyphButton")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestCglyphsliderhorizontal = this.Config<Tristate>("NXWIDGETS_UNITTEST_CGLYPHSLIDERHORIZONTAL")
                .Prompt("CGlyphSliderHorizontal")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestCimage = this.Config<Tristate>("NXWIDGETS_UNITTEST_CIMAGE")
                .Prompt("CImage")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestCkeypad = this.Config<Tristate>("NXWIDGETS_UNITTEST_CKEYPAD")
                .Prompt("CKeypad")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestClabel = this.Config<Tristate>("NXWIDGETS_UNITTEST_CLABEL")
                .Prompt("CLabel")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestClatchbutton = this.Config<Tristate>("NXWIDGETS_UNITTEST_CLATCHBUTTON")
                .Prompt("CLatchButton")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestClatchbuttonarray = this.Config<Tristate>("NXWIDGETS_UNITTEST_CLATCHBUTTONARRAY")
                .Prompt("CLatchButtonArray")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestClistbox = this.Config<Tristate>("NXWIDGETS_UNITTEST_CLISTBOX")
                .Prompt("CListBox")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestCprogressbar = this.Config<Tristate>("NXWIDGETS_UNITTEST_CPROGRESSBAR")
                .Prompt("CProgressBar")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestCradiobutton = this.Config<Tristate>("NXWIDGETS_UNITTEST_CRADIOBUTTON")
                .Prompt("CRadioButton")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestCscrollbarhorizontal = this.Config<Tristate>("NXWIDGETS_UNITTEST_CSCROLLBARHORIZONTAL")
                .Prompt("CScrollbarHorizontal")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestCscrollbarvertical = this.Config<Tristate>("NXWIDGETS_UNITTEST_CSCROLLBARVERTICAL")
                .Prompt("CScrollbarVertical")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestCsliderhorizonal = this.Config<Tristate>("NXWIDGETS_UNITTEST_CSLIDERHORIZONAL")
                .Prompt("CSliderHorizontal")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestCslidervertical = this.Config<Tristate>("NXWIDGETS_UNITTEST_CSLIDERVERTICAL")
                .Prompt("CSliderVertical")
                .Default(static () => false);
        }

        if (Symbols.Nxwidgets.Value)
        {
            NxwidgetsUnittestCtextbox = this.Config<Tristate>("NXWIDGETS_UNITTEST_CTEXTBOX")
                .Prompt("CTextBox")
                .Default(static () => false);
        }
    }
}
