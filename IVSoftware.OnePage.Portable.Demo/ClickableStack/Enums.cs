using IVSoftware.OnePage.Portable.Mappable.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Demo.ClickableStack
{
    public enum OPComponents
    {
        ModalStack,
        CommandBarStack,
        DemoStack,
    }

    public enum AddEditDeleteMore
    {
        [OnePageGlyph("onepage-icons", "add")]
        Add,

        [OnePageGlyph("onepage-icons", "edit")]
        Edit,

        [OnePageGlyph("onepage-icons", "delete")]
        Delete,

        [OnePageGlyph("onepage-icons", "ellipsis-horizontal")]
        More,
    }

    public enum DemoStackConfig
    {
        [OnePageGlyph(FontFamily = "onepage-icons", GlyphName = "help-circled-alt")]
        // [OnePageInfoText("*", "Welcome")]
        // [OnePageHint]
        InfoOverlay,

        [OnePageGlyph(FontFamily = "onepage-icons", GlyphName = "search")]
        NavSearchBar,

        [OnePageGlyph(FontFamily = "onepage-icons", GlyphName = "doc")]
        ContentDeck,

        [OnePageGlyph(FontFamily = "onepage-icons", GlyphName = "ellipsis-horizontal")]
        CommandBarStack,

        [OnePageGlyph(FontFamily = "onepage-icons", GlyphName = "ellipsis-vertical")]
        ModalStack,
    }
}
