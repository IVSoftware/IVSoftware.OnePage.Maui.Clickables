using System;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Maui.OPClickableStack.Demo.OnePage
{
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
}
