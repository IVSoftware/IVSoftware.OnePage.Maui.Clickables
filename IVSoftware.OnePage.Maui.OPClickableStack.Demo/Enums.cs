#if DEBUG
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using Icon = IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageIcons;

namespace IVSoftware.OnePage.Maui.OPClickableStack.Demo;

[OnePageVButtonAppearance(OnePageVButtonAppearance.GlyphPlusText |
    OnePageVButtonAppearance.GlyphOnBottom | OnePageVButtonAppearance.Link)]
internal enum CaptionAbove
{
    [OnePageGlyph<Icon>(Icon.Edit)]
    Edit
}

[OnePageVButtonAppearance(OnePageVButtonAppearance.GlyphOnBottom)]
internal enum CaptionOnly
{
    [OnePageGlyph<Icon>(Icon.Edit)]
    Edit
}
#endif
