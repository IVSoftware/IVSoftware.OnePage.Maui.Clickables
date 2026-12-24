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

        private string _caption = "Click me";
        private ButtonContentLayout.ImagePosition? _position;
        private Grid? _overlay;

        string ILateralButton.Text
        {
            get => _caption;
            set
            {
                _caption = value;
                if (_position is { } position)
                    PresentContent(value, position);
                else
                    Text = value;
                SemanticProperties.SetDescription(this, value);
            }
        }

        protected override double PresenterGlyphSize =>
            WidthTracksHeight && GlyphAutoPadding is double fraction
                ? 52 * fraction
                : WidthTracksHeight ? base.PresenterGlyphSize : 18;

        internal void ShowStyle(Enum style, Grid surface)
        {
            if (_overlay is not null)
            {
                surface.Children.Remove(_overlay);
                ReleasePresenter();
                _overlay = null;
            }
            WidthTracksHeight = false;
            Text = _caption;
            var square = style is HButtonStyles;
            var link = style is HButtonStyles.LinkTop or HButtonStyles.LinkBottom
                or VButtonStyles.LinkLeft or VButtonStyles.LinkRight;
            _position = style switch
            {
                HButtonStyles.GlyphOnTop or HButtonStyles.LinkTop => ButtonContentLayout.ImagePosition.Top,
                HButtonStyles.GlyphOnBottom or HButtonStyles.LinkBottom => ButtonContentLayout.ImagePosition.Bottom,
                VButtonStyles.GlyphOnLeft or VButtonStyles.LinkLeft => ButtonContentLayout.ImagePosition.Left,
                VButtonStyles.GlyphOnRight or VButtonStyles.LinkRight => ButtonContentLayout.ImagePosition.Right,
                _ => null
            };

            Glyph = square
                ? (Enum)(IsChecked == true ? GlyphProvider.IconBasics.Checked : GlyphProvider.IconBasics.Unchecked)
                : IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageIcons.Add;
            // Leaving icon mode clears the local inset and exposes the wide style's fixed padding.
            // Opt back into automatic sizing before WidthTracksHeight fits the next square glyph.
            if (square)
                Padding = Thickness.Zero;

            HeightRequest = square ? 108 : 48;
            WidthRequest = square ? 108 : 200;
            FontSize = square ? 12 : 18;
            BorderWidth = link || style is HButtonStyles.IconOnly ? 0 : 1;
            surface.SetAppThemeColor(BackgroundColorProperty,
                link ? Colors.Transparent : Color.FromArgb("#EDF7F5"),
                link ? Colors.Transparent : Color.FromArgb("#113A45"));
            SemanticProperties.SetDescription(this, square ? "Toggle checkbox" : _caption);

            if (_position is { } position)
            {
                _overlay = PresentContent(_caption, position);
                surface.Children.Insert(0, _overlay);
            }
            WidthTracksHeight = square;
        }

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
                    case nameof(Width) when WidthTracksHeight && _position is null && Width == Height:
                        // On a wide-to-square transition the final width can arrive after the height.
                        OnWidthTracksHeight(EventArgs.Empty);
                        break;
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
            if (!WidthTracksHeight) return;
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
