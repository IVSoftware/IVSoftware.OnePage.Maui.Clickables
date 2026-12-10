using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Mappable.PCI;

namespace IVSoftware.OnePage.Maui.Clickables
{
    public partial class OPClickableStack
    {
        public static readonly BindableProperty VerticalTopPaddingProperty = BindableProperty.Create(
            nameof(VerticalTopPadding), typeof(double), typeof(OPClickableStack), 0d,
            validateValue: (_, value) => value is double padding &&
                !double.IsNaN(padding) && !double.IsInfinity(padding) && padding >= 0,
            propertyChanged: static (bindable, _, _) =>
            {
                var stack = (OPClickableStack)bindable;
                if (stack._portableContext is not null)
                {
                    var auth = stack.PortableContext.PCIAuthorities[nameof(VerticalTopPadding)];
                    using (auth.RequestAuthority(Provenance.Platform))
                    {
                        stack.ConfigurePlatform(auth);
                    }
                }
            });

        /// <summary>
        /// Insets vertical content below the top edge without consuming clickable row height.
        /// </summary>
        /// <remarks>
        /// This native presentation metric is added once to the total stack height.
        /// The library's orientation style supplies eight DIPs; horizontal stacks ignore it.
        /// </remarks>
        public double VerticalTopPadding
        {
            get => (double)GetValue(VerticalTopPaddingProperty);
            set => SetValue(VerticalTopPaddingProperty, value);
        }

        public static readonly BindableProperty ButtonMarginProperty = BindableProperty.Create(
            nameof(ButtonMargin), typeof(Thickness), typeof(OPClickableStack), new Thickness(2),
            defaultBindingMode: BindingMode.TwoWay);

        /// <summary>
        /// Adapts MAUI button spacing to the portable metric.
        /// </summary>
        public Thickness ButtonMargin
        {
            get => ToThickness(PortableContext.ButtonMargin);
            set => PortableContext.ButtonMargin = ToEdgeSpacing(value);
        }

        public static readonly BindableProperty ContainerPaddingProperty = BindableProperty.Create(
            nameof(ContainerPadding), typeof(Thickness), typeof(OPClickableStack), new Thickness(),
            defaultBindingMode: BindingMode.TwoWay);

        /// <summary>
        /// Adapts MAUI container spacing to the portable metric.
        /// </summary>
        public Thickness ContainerPadding
        {
            get => ToThickness(PortableContext.ContainerPadding);
            set => PortableContext.ContainerPadding = ToEdgeSpacing(value);
        }

        /// <summary>
        /// Exposes one visible row's computed height independently of row count; null delegates to styling.
        /// </summary>
        public double? RowHeight => PortableContext.RowHeight;

        private readonly HashSet<Button> _autoSizedButtons = new();
        private readonly HashSet<Button> _autoSizedButtonWidths = new();
        private bool _hasRowHeightRequest;

        /// <summary>
        /// Releases viewport requests from inactive buttons or when automatic sizing is off.
        /// </summary>
        private void ReleaseAutoButtonSizing()
        {
            var activeButtons = PortableContext.EffectiveButtonHeight.HasValue
                ? PortableContext.Buttons.Select(peer => peer.PlatformContext).OfType<Button>().ToArray()
                : Array.Empty<Button>();
            foreach (var button in _autoSizedButtonWidths.ToArray())
            {
                if (!activeButtons.Contains(button) || Orientation == ClickableStackOrientation.Vertical)
                {
                    button.ClearValue(WidthRequestProperty);
                    _autoSizedButtonWidths.Remove(button);
                }
            }
            foreach (var button in _autoSizedButtons.ToArray())
            {
                if (!activeButtons.Contains(button))
                {
                    button.ClearValue(HeightRequestProperty);
                    _autoSizedButtons.Remove(button);
                }
            }
        }

        private static Thickness ToThickness(EdgeSpacing spacing) =>
            new(spacing.Left, spacing.Top, spacing.Right, spacing.Bottom);

        private static EdgeSpacing ToEdgeSpacing(Thickness spacing) =>
            new(spacing.Left, spacing.Top, spacing.Right, spacing.Bottom);
    }
}
