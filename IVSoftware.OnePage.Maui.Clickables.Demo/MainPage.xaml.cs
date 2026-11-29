using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Events;

namespace IVSoftware.OnePage.Maui.Clickables.Demo;

public partial class MainPage : ContentPage
{
    private OPPoint _settledOffset;
    private OPPoint _panDelta;
    private long? _activePan;

    // Code point from the shared onepage-icons Fontello configuration.
    private enum DemoGlyph { EllipsisHorizontal = 0xE803 }

    public MainPage()
    {
        InitializeComponent();

        DragButton.Text = char.ConvertFromUtf32((int)DemoGlyph.EllipsisHorizontal);
        IOnePageClickable clickable = DragButton;
        clickable.PanStarted += OnPanStarted;
        clickable.PanUpdated += OnPanUpdated;
        clickable.PanCompleted += OnPanCompleted;
        clickable.PanCanceled += OnPanCanceled;
        DragButton.SizeChanged += (_, _) => PresentOffset();
        InitializeViewportPointer();
    }

    private void OnPanStarted(object? sender, OnePagePanEventArgs e)
    {
        _activePan = e.GestureId;
        OnPanUpdated(sender, e);
    }

    private void OnPanUpdated(object? sender, OnePagePanEventArgs e)
    {
        if (_activePan != e.GestureId)
            return;

        _panDelta = e.Delta;
        PresentOffset();
    }

    private void OnPanCompleted(object? sender, OnePagePanEventArgs e)
    {
        if (_activePan != e.GestureId)
            return;

        OnPanUpdated(sender, e);
        _settledOffset = new OPPoint(DragButton.TranslationX, DragButton.TranslationY);
        _activePan = null;
        _panDelta = default;
    }

    private void OnPanCanceled(object? sender, OnePagePanEventArgs e)
    {
        if (_activePan != e.GestureId)
            return;

        _activePan = null;
        _panDelta = default;
        PresentOffset();
    }

    private void PresentOffset()
    {
#if false
        if (DragViewport.Width <= 0 || DragViewport.Height <= 0 || DragButton.Width <= 0 || DragButton.Height <= 0)
            return;

        var maxX = Math.Max(0, (DragViewport.Width - DragButton.Width) / 2);
        var maxY = Math.Max(0, (DragViewport.Height - DragButton.Height) / 2);
        var x = Math.Clamp(_settledOffset.X + _panDelta.X, -maxX, maxX);
        var y = Math.Clamp(_settledOffset.Y + _panDelta.Y, -maxY, maxY);
        DragButton.TranslationX = x;
        DragButton.TranslationY = y;
        if (_activePan is null)
            _settledOffset = new OnePagePoint(x, y);
#endif
    }

    partial void InitializeViewportPointer();

    private void OnPressed(object sender, EventArgs e) => Status.Text = $"{nameof(IOnePageClickable.Pressed)}";

    private void OnLongPressed(object sender, EventArgs e) => Status.Text = $"{nameof(IOnePageClickable.LongPressed)}";

    private void OnReleased(object sender, EventArgs e) => Status.Text = $"{nameof(IOnePageClickable.Released)}";
}
