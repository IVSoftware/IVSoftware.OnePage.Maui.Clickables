using Android.Content;
using Android.Views;
using Android.Widget;
using AndroidX.DrawerLayout.Widget;
using IVSoftware.OnePage.Portable.Interface.Views;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using AView = Android.Views.View;

namespace IVSoftware.OnePage.Maui.Clickables;

/// <summary>
/// Native DrawerLayout owns gesture admission and settling; its offset drives a stationary crossfade.
/// </summary>
public sealed class AndroidDrawerHost : ContentViewGroup, IHorizontalDrawerMotion
{
    private readonly HorizontalDrawerView _view;
    private readonly IMauiContext _context;
    private readonly DrawerLayout _engine;
    private readonly FrameLayout _left, _right;
    private readonly GestureDetector _taps;
    private AView? _surface, _content;
    private TaskCompletionSource<bool>? _completion;
    private MenuDrawerEdge _edge;
    private bool _asking, _nativeInitiated, _commandedClose, _disconnected;
    private float _leftProgress, _rightProgress;

    internal AndroidDrawerHost(Context context, HorizontalDrawerView view, IMauiContext mauiContext) : base(context)
    {
        _view = view;
        _context = mauiContext;
        _engine = new DrawerLayout(context);
        // DrawerLayout multiplies this existing 42% shade by its native slide offset.
        _engine.SetScrimColor(Android.Graphics.Color.Argb(107, 0, 0, 0));
        _left = new FrameLayout(context);
        _right = new FrameLayout(context);
        _left.Alpha = _right.Alpha = 0;
        _engine.AddView(_left, new DrawerLayout.LayoutParams(1, LayoutParams.MatchParent, (int)GravityFlags.Left));
        _engine.AddView(_right, new DrawerLayout.LayoutParams(1, LayoutParams.MatchParent, (int)GravityFlags.Right));
        _engine.AddDrawerListener(new DrawerEvents(this));
        AddView(_engine, new LayoutParams(LayoutParams.MatchParent, LayoutParams.MatchParent));
        _taps = new GestureDetector(context, new WaterTap(this));
        _view.SurfaceChanged += ApplySurface;
        _view.Motion = this;
    }

    /// <summary>
    /// Installs DeckHost's actual content frame as DrawerLayout's content child.
    /// </summary>
    public void SetContent(AView? content)
    {
        if (ReferenceEquals(_content, content)) return;
        if (_content?.Parent is ViewGroup previous) previous.RemoveView(_content);
        _content = content;
        if (content is not null)
        {
            if (content.Parent is ViewGroup parent) parent.RemoveView(content);
            _engine.AddView(content, 0,
                new DrawerLayout.LayoutParams(LayoutParams.MatchParent, LayoutParams.MatchParent));
        }
        ApplySurface();
        RequestLayout();
    }

    public override bool DispatchTouchEvent(MotionEvent? e)
    {
        if (e is not null && _view.Owner.IsPresented
            && _view.Owner.Edge is MenuDrawerEdge.Left or MenuDrawerEdge.Right)
            _taps.OnTouchEvent(e);
        // DrawerLayout receives the original stream once and arbitrates its real descendants.
        return base.DispatchTouchEvent(e);
    }

    private FrameLayout Pane(MenuDrawerEdge edge) => edge == MenuDrawerEdge.Right ? _right : _left;
    private MenuDrawerEdge EdgeOf(AView? pane) => ReferenceEquals(pane, _right) ? MenuDrawerEdge.Right : MenuDrawerEdge.Left;

    protected override void OnMeasure(int widthMeasureSpec, int heightMeasureSpec)
    {
        base.OnMeasure(widthMeasureSpec, heightMeasureSpec);
        var density = Resources!.DisplayMetrics!.Density;
        var panel = Math.Max(1, (int)Math.Round(Math.Min(320 * density, MeasuredWidth * .8)));
        foreach (var pane in new[] { _left, _right })
        {
            if (pane.LayoutParameters is DrawerLayout.LayoutParams parameters && parameters.Width != panel)
            {
                parameters.Width = panel;
                pane.LayoutParameters = parameters;
            }
        }
        if (_view.Surface is not null)
            ((Microsoft.Maui.IView)_view).Measure(MeasuredWidth / density, MeasuredHeight / density);
        _engine.Measure(MeasureSpec.MakeMeasureSpec(MeasuredWidth, MeasureSpecMode.Exactly),
            MeasureSpec.MakeMeasureSpec(MeasuredHeight, MeasureSpecMode.Exactly));
    }

    protected override void OnLayout(bool changed, int left, int top, int right, int bottom)
    {
        base.OnLayout(changed, left, top, right, bottom);
        if (_view.Surface is not null)
        {
            var density = Resources!.DisplayMetrics!.Density;
            ((Microsoft.Maui.IView)_view).Arrange(new Microsoft.Maui.Graphics.Rect(
                0, 0, (right - left) / density, (bottom - top) / density));
        }
        _engine.Layout(0, 0, right - left, bottom - top);
        ApplyCrossfade(_left, _leftProgress);
        ApplyCrossfade(_right, _rightProgress);
    }

    internal void ApplySurface()
    {
        var next = _view.Surface?.ToPlatform(_context);
        var pane = Pane(_view.Edge);
        if (!ReferenceEquals(_surface, next) || next?.Parent != pane)
        {
            if (_surface?.Parent is ViewGroup previous) previous.RemoveView(_surface);
            _surface = next;
            if (next is not null)
            {
                if (next.Parent is ViewGroup parent) parent.RemoveView(next);
                pane.AddView(next, new FrameLayout.LayoutParams(LayoutParams.MatchParent, LayoutParams.MatchParent));
            }
        }
        Synchronize();
    }

    public Task PresentAsync(bool presented, MenuDrawerEdge edge)
    {
        if (_disconnected) return Task.CompletedTask;
        _edge = edge;
        _commandedClose = !presented;
        _completion?.TrySetResult(true);
        _completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
        var pending = _completion;
        ApplySurface();
        if (presented)
        {
            if (_engine.IsDrawerOpen(Pane(edge))) pending.TrySetResult(true);
            // A native drag already owns the view when admission asks the app for its configuration.
            else if (!_asking && !_nativeInitiated) _engine.OpenDrawer(Pane(edge), true);
        }
        else
        {
            var visible = _engine.IsDrawerVisible(Pane(edge));
            _engine.CloseDrawer(Pane(edge), true);
            if (!visible) pending.TrySetResult(true);
        }
        return pending.Task;
    }

    public void Synchronize()
    {
        if (_disconnected) return;
        foreach (var edge in new[] { MenuDrawerEdge.Left, MenuDrawerEdge.Right })
        {
            var owner = _view.Owner;
            var horizontal = owner.Edge is MenuDrawerEdge.Left or MenuDrawerEdge.Right;
            var active = owner.IsPresented && horizontal && owner.Edge == edge;
            var mode = !owner.IsGestureEnabled
                ? active ? DrawerLayout.LockModeLockedOpen : DrawerLayout.LockModeLockedClosed
                : owner.IsPresented && (!horizontal || owner.Edge != edge)
                    ? DrawerLayout.LockModeLockedClosed : DrawerLayout.LockModeUnlocked;
            if (_engine.GetDrawerLockMode(Pane(edge)) != mode) _engine.SetDrawerLockMode(mode, Pane(edge));
        }
    }

    private void OnSlide(AView? pane, float offset)
    {
        if (pane is not null)
        {
            if (ReferenceEquals(pane, _right)) _rightProgress = offset;
            else _leftProgress = offset;
            ApplyCrossfade(pane, offset);
        }
        if (_disconnected || offset <= 0 || _view.Owner.IsPresented || _commandedClose || _asking) return;
        _edge = EdgeOf(pane);
        _nativeInitiated = true;
        _asking = true;
        try
        {
            if (_view.Requested?.Invoke(_edge) != true)
            {
                _commandedClose = true;
                _engine.Post(() => _engine.CloseDrawer(Pane(_edge), true));
            }
        }
        finally { _asking = false; }
    }

    /// <summary>
    /// Keeps the pane at its admitted edge while native gesture progress controls opacity.
    /// </summary>
    private void ApplyCrossfade(AView pane, float progress)
    {
        var targetLeft = ReferenceEquals(pane, _right) ? _engine.Width - pane.Width : 0;
        pane.TranslationX = targetLeft - pane.Left;
        pane.Alpha = Math.Clamp(progress, 0, 1);
    }

    private void OnOpened(AView? pane)
    {
        if (_disconnected) return;
        _nativeInitiated = false;
        if (EdgeOf(pane) == _edge) _completion?.TrySetResult(true);
        Synchronize();
    }

    private void OnClosed(AView? pane)
    {
        if (_disconnected || EdgeOf(pane) != _edge) return;
        _nativeInitiated = false;
        _completion?.TrySetResult(true);
        // Native closure can synchronously settle the portable session and reenter PresentAsync(false).
        _view.Owner.NativeHorizontalClosed();
        _commandedClose = false;
        Synchronize();
    }

    private bool InsidePane(float x, float y)
    {
        var pane = Pane(_edge);
        if (!_engine.IsDrawerVisible(pane)) return false;
        var left = pane.Left + pane.TranslationX;
        return x >= left && x < left + pane.Width && y >= pane.Top && y < pane.Bottom;
    }

    private void TapWater(MotionEvent e)
    {
        if (!InsidePane(e.GetX(), e.GetY())) return;
        foreach (var peer in _view.Owner.Buttons)
        {
            if (peer.PlatformContext is Microsoft.Maui.Controls.Button { Handler.PlatformView: AView button })
            {
                var location = new int[2]; button.GetLocationOnScreen(location);
                if (e.RawX >= location[0] && e.RawX < location[0] + button.Width
                    && e.RawY >= location[1] && e.RawY < location[1] + button.Height) return;
            }
        }
        _view.Owner.TryDismiss();
    }

    public void Disconnect()
    {
        _disconnected = true;
        _view.SurfaceChanged -= ApplySurface;
        if (ReferenceEquals(_view.Motion, this)) _view.Motion = null;
        _completion?.TrySetResult(true);
        _taps.Dispose();
    }

    private sealed class WaterTap(AndroidDrawerHost owner) : GestureDetector.SimpleOnGestureListener
    {
        public override bool OnDown(MotionEvent? e) => true;
        public override bool OnSingleTapUp(MotionEvent? e)
        {
            if (e is not null) owner.TapWater(e);
            return false;
        }
    }

    private sealed class DrawerEvents(AndroidDrawerHost owner) : DrawerLayout.SimpleDrawerListener
    {
        public override void OnDrawerSlide(AView drawerView, float slideOffset) => owner.OnSlide(drawerView, slideOffset);
        public override void OnDrawerOpened(AView drawerView) => owner.OnOpened(drawerView);
        public override void OnDrawerClosed(AView drawerView) => owner.OnClosed(drawerView);
    }


}

partial class OPMenuDrawer
{
    /// <summary>
    /// Creates DeckHost's native composition over the retained drawer surface.
    /// </summary>
    public AndroidDrawerHost CreateAndroidDrawerHost(Context context, IMauiContext mauiContext)
        => new(context, _horizontal ?? throw new InvalidOperationException("Drawer composition is not initialized."), mauiContext);
}
