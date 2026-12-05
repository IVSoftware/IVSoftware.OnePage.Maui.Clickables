using IVSoftware.OnePage.Portable.Clickables;

namespace IVSoftware.OnePage.Maui.Clickables
{
    public partial class OPClickableStack
    {
        public static readonly BindableProperty ButtonHeightProperty = BindableProperty.Create(
            nameof(ButtonHeight), typeof(double), typeof(OPClickableStack), 50d,
            defaultBindingMode: BindingMode.TwoWay);

        /// <summary>
        /// Forwards the button-height metric to its portable owner.
        /// </summary>
        public double ButtonHeight
        {
            get => PortableContext.ButtonHeight;
            set => PortableContext.ButtonHeight = value;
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
        /// Exposes the portable owner's computed command-row height.
        /// </summary>
        public double RowHeight => PortableContext.RowHeight;

        private static Thickness ToThickness(EdgeSpacing spacing) =>
            new(spacing.Left, spacing.Top, spacing.Right, spacing.Bottom);

        private static EdgeSpacing ToEdgeSpacing(Thickness spacing) =>
            new(spacing.Left, spacing.Top, spacing.Right, spacing.Bottom);
    }
}
