using IVSoftware.OnePage.Portable.Interface.Views;
using Microsoft.Maui.Layouts;

namespace IVSoftware.OnePage.Maui.Clickables;

/// <summary>
/// Retains the existing item surface while a platform adapter owns horizontal motion.
/// </summary>
internal sealed class HorizontalDrawerView : Layout
{
    internal HorizontalDrawerView(OPMenuDrawer owner) => Owner = owner;
    internal OPMenuDrawer Owner { get; }
    internal View? Surface { get; private set; }
    internal MenuDrawerEdge Edge { get; private set; }
    internal IHorizontalDrawerMotion? Motion { get; set; }
    internal double PanelWidth { get; private set; }
    internal Func<MenuDrawerEdge, bool>? Requested { get; set; }
    internal event Action? SurfaceChanged;

    internal void Adopt(View? surface, MenuDrawerEdge edge)
    {
        if (!ReferenceEquals(Surface, surface))
        {
            Children.Clear();
            Surface = surface;
            if (surface is not null) Children.Add(surface);
        }
        Edge = edge;
        Handler?.UpdateValue(nameof(Surface));
        InvalidateMeasure();
        SurfaceChanged?.Invoke();
    }

    protected override ILayoutManager CreateLayoutManager() => new SurfaceLayout(this);

    private sealed class SurfaceLayout(HorizontalDrawerView view) : LayoutManager(view)
    {
        public override Size Measure(double widthConstraint, double heightConstraint)
        {
            var width = double.IsFinite(widthConstraint) ? Math.Max(0, widthConstraint) : Math.Max(0, view.Owner.Width);
            var height = double.IsFinite(heightConstraint) ? Math.Max(0, heightConstraint) : Math.Max(0, view.Owner.Height);
            view.PanelWidth = Math.Min(320, width * .8);
            view.Surface?.Measure(view.PanelWidth, height);
            return new Size(width, height);
        }

        public override Size ArrangeChildren(Rect bounds)
        {
            view.PanelWidth = Math.Min(320, Math.Max(0, bounds.Width) * .8);
            view.Surface?.Arrange(new Rect(0, 0, view.PanelWidth, bounds.Height));
            return bounds.Size;
        }
    }
}

internal interface IHorizontalDrawerMotion
{
    Task PresentAsync(bool presented, MenuDrawerEdge edge);
    void Synchronize();
    void Disconnect();
}

public static class HorizontalDrawerRegistration
{
    /// <summary>
    /// Installs native presentation for the retained horizontal drawer surface.
    /// </summary>
    public static MauiAppBuilder UseOnePageHorizontalDrawers(this MauiAppBuilder builder)
    {
#if IOS || MACCATALYST
        builder.ConfigureMauiHandlers(handlers => handlers.AddHandler<HorizontalDrawerView, AppleHorizontalDrawerHandler>());
#endif
        return builder;
    }
}
