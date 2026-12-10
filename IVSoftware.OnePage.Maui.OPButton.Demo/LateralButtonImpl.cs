using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Demo.Button;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.Portable;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.ComponentModel;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Maui.OPButton.Demo
{
    /// <summary>
    /// Owns the button behavior through the shared OnePage mappable base.
    /// </summary>
    public class LateralButtonImpl : OPButtonImpl, ILateralButton, IOnePageClickable
    {
        /// <summary>
        /// Discovers the platform peer through the shared construction pipeline.
        /// </summary>
        public LateralButtonImpl() : this(null) { }

        /// <summary>
        /// Retains the supplied platform peer.
        /// </summary>
        public LateralButtonImpl(IOnePagePlatformContext? platformContext)
            : base(platformContext)
        {
            if (DerivedOnePageInterface == typeof(ILateralButton))
            {
                XOP.SetBoundAttributeValue(this, "oplb");
            }
        }

        private new ILateralButton? PlatformContext
        {
            get => (ILateralButton?)base.PlatformContext;
        }
        protected override void OnPressed(ClickableEventArgs e)
        {
            base.OnPressed(e);
            Status = nameof(Pressed);
        }
        protected override void OnLongPressed(ClickableEventArgs e)
        {
            base.OnLongPressed(e);
            Status = nameof(LongPressed);
        }
        protected override void OnReleased(ClickableEventArgs e)
        {
            base.OnReleased(e);
            Status = nameof(Released);
        }

        public bool? IsChecked
        {
            get => _isChecked;
            set
            {
                if (!Equals(_isChecked, value))
                {
                    _isChecked = value;
                    OnPropertyChanged();
                }
            }
        }
        bool? _isChecked = null;

        public string Text
        {
            get => PlatformContext?.Text ?? string.Empty;
            set => PlatformContext?.Text = value ?? string.Empty;
        }

        public string Status
        {
            get => _status;
            private set
            {
                if (!Equals(_status, value))
                {
                    _status = value;
                    OnPropertyChanged();
                }
            }
        }
        string _status = string.Empty;

        [Canonical("Authoritative: Receives all property changes regardless of provenance. Request portable authority")]
        protected override void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            var auth = PCIAuthorities[e.PropertyName ?? string.Empty];
            using (auth.RequestAuthority(Provenance.Portable))
            {
                base.OnPropertyChanged(sender, e);

                // Listen to all published events, regardless of provenance.
                switch (e.PropertyName)
                {
                    case nameof(IsChecked): OnCheckedChanged(); break;
                    case nameof(OnePageId): OnOnePageIdChanged(); break;
                }
            }
        }

        private void OnOnePageIdChanged()
        {
            // If the OPID itself is a glyph then assign it to Glyph property
            if (OnePageId.ToGlyph() is not null)
            {
                Glyph = OnePageId;
            }
        }

        private void OnCheckedChanged()
        {
            switch (IsChecked)
            {
                case true:
                    Glyph = GlyphProvider.IconBasics.Checked;
                    break;
                case false:
                    Glyph = GlyphProvider.IconBasics.Unchecked;
                    break;
                default:
                    break;
            }
        }


    }
}
