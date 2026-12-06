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
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Add)]
        Add,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Edit)]
        Edit,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Delete)]
        Delete,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.EllipsisHorizontal)]
        More,
    }

    public enum DemoStackConfig
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.HelpCircledAlt)]
        // [OnePageInfoText("*", "Welcome")]
        // [OnePageHint]
        InfoOverlay,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Search)]
        NavSearchBar,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Doc)]
        ContentDeck,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.EllipsisHorizontal)]
        CommandBarStack,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.EllipsisVertical)]
        ModalStack,
    }
}
