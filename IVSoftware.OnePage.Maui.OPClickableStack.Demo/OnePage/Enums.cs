using System;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Maui.OPClickableStack.Demo.OnePage
{
    enum OPComponents
    {
        ModalStack,
        CommandBarStack,
        DemoStack,
    }

    enum AddEditDeleteMore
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

    enum DemoStackConfig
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
