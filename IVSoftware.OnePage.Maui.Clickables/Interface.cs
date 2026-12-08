using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Views;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Maui.Clickables
{
    public interface IOnePageButtonTEA : IOnePageTypeExchangeAbstraction
    {
        [OnePageTypeExchangeAbstraction<IOnePageButton>(nameof(IOnePageButton.IsVisible), hasNativeBinding: true)]
        bool IsVisible { get; set; }
    }
}
