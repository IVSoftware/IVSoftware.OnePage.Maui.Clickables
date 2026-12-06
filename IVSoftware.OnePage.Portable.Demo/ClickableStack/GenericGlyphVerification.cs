#if DEBUG
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using IVSoftware.Portable;

namespace IVSoftware.OnePage.Portable.Demo.ClickableStack
{
    /// <summary>
    /// Verifies generic member declarations from both application and built-in font kits.
    /// </summary>
    public enum GenericGlyphVerification
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Search)]
        Application,

        [OnePageGlyph<GlyphProvider.IconBasics>(GlyphProvider.IconBasics.Search)]
        BuiltIn,
    }
}
#endif
