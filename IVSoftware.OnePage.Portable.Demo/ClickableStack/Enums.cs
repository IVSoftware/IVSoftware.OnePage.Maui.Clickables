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
        [OnePageGlyph(typeof(StdOnePageIcons), nameof(StdOnePageIcons.Add))]
        Add,

        [OnePageGlyph(typeof(StdOnePageIcons), nameof(StdOnePageIcons.Edit))]
        Edit,

        [OnePageGlyph(typeof(StdOnePageIcons), nameof(StdOnePageIcons.Delete))]
        Delete,

        [OnePageGlyph(typeof(StdOnePageIcons), nameof(StdOnePageIcons.EllipsisHorizontal))]
        More,
    }

    public enum DemoStackConfig
    {
        [OnePageGlyph(typeof(StdOnePageIcons), nameof(StdOnePageIcons.HelpCircledAlt))]
        // [OnePageInfoText("*", "Welcome")]
        // [OnePageHint]
        InfoOverlay,

        [OnePageGlyph(typeof(StdOnePageIcons), nameof(StdOnePageIcons.Search))]
        NavSearchBar,

        [OnePageGlyph(typeof(StdOnePageIcons), nameof(StdOnePageIcons.Doc))]
        ContentDeck,

        [OnePageGlyph(typeof(StdOnePageIcons), nameof(StdOnePageIcons.EllipsisHorizontal))]
        CommandBarStack,

        [OnePageGlyph(typeof(StdOnePageIcons), nameof(StdOnePageIcons.EllipsisVertical))]
        ModalStack,
    }
}
