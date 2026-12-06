#if DEBUG
using IVSoftware.OnePage.Portable.Mappable.Attributes;

namespace IVSoftware.OnePage.Portable.Demo.ClickableStack
{
    /// <summary>
    /// Supplies conflicting declarations for the opt-in demo font-precedence check.
    /// </summary>
    [OnePageFontFamily("icon-basics")]
    public enum MemberFontPrecedenceVerification
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Search)]
        Generic,

        [OnePageGlyph(typeof(StdOnePageIcons), nameof(StdOnePageIcons.Search))]
        Typed,

        [OnePageGlyph("onepage-icons", "search")]
        String,

        [OnePageGlyph("search", FontFamily = "onepage-icons")]
        Named,
    }

    /// <summary>
    /// Proves that a member without its own family inherits the enum's declaration.
    /// </summary>
    [OnePageFontFamily("icon-basics")]
    public enum EnumFontFallbackVerification
    {
        [OnePageGlyph("search")]
        Search,
    }
}
#endif