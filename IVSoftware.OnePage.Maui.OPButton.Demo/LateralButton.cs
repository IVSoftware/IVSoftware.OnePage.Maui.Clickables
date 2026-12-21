using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Demo.Button;
using MauiOPButton = IVSoftware.OnePage.Maui.Clickables.OPButton;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.Portable;
using IVSoftware.Portable.Common.Attributes;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace IVSoftware.OnePage.Maui.OPButton.Demo
{
    class LateralButton
        : MauiOPButton
        , ILateralButton
    {
        public LateralButton() : base(static platform => new LateralButtonImpl(platform)) { }

        public LateralButton(IOnePagePortableContext portable) : base(portable) { }

        private LateralButtonImpl ButtonImpl => (LateralButtonImpl)PortableContext;

#if true
        // Rely on the native OPC to update portable. Reacting here will be too late.
        public static readonly BindableProperty IsCheckedProperty =
            BindableProperty.Create(
                nameof(IsChecked),
                typeof(bool?),
                typeof(LateralButton),
                defaultValue: null,
                defaultBindingMode: BindingMode.TwoWay);
#else
        // Rely on the native OPC to update portable. Reacting here will be too late.
        public static readonly BindableProperty IsCheckedProperty =
            BindableProperty.Create(
                nameof(IsChecked),
                typeof(bool?),
                typeof(LateralButton),
                defaultValue: null,
                defaultBindingMode: BindingMode.TwoWay,
                propertyChanged: (BindableObject bindable, object oldValue, object newValue) =>
                {
                    (bindable as LateralButton)?.IsChecked = (bool?)newValue;
                });
#endif

        public string Status => ButtonImpl.Status;
        public bool? IsChecked
        {
            get => ButtonImpl.IsChecked;
            set => ButtonImpl.IsChecked = value;
        }

#if DEBUG
        [Canonical("MAUI ONLY: Override the MAUI native property change stream. Request native authority")]
        protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            switch (propertyName)
            {
                case nameof(IsChecked):
                    if (Equals(IsChecked, GetValue(IsCheckedProperty)))
                    { }
                    else
                    { }
                    break;
            }
            base.OnPropertyChanged(propertyName);
            switch (propertyName)
            {
                case nameof(IsChecked):
                    if (Equals(IsChecked, GetValue(IsCheckedProperty)))
                    { }
                    else
                    { }
                    break;
            }
        }
#endif
        protected override void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            var auth = PortableContext.PCIAuthorities[e.PropertyName ?? string.Empty];
            using (auth.RequestAuthority(Provenance.Platform))
            {
                base.OnPropertyChanged(sender, e);

                switch (e.PropertyName)
                {
                    case nameof(Glyph):
                        OnGlyphChanged();
                        break;
                }
            }
#if DEBUG
            switch (e.PropertyName)
            {
                case nameof(IsChecked):
                    if(Equals(IsChecked, GetValue(IsCheckedProperty)))
                    { }
                    else 
                    { }
                    break;
            }
#endif
        }

        private void OnGlyphChanged()
        {
            switch (IsChecked)
            {
                case true:
                    Glyph = GlyphProvider.IconBasics.Checked;
                    break;
                case false:
                    Glyph = GlyphProvider.IconBasics.Unchecked;
                    break;
                case null:
                default:
                    break;
            }
        }
    }
}
