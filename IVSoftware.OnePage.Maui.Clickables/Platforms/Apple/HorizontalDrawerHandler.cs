#if IOS || MACCATALYST
using CoreGraphics;
using UIKit;
using Foundation;
using IVSoftware.OnePage.Portable.Interface.Views;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace IVSoftware.OnePage.Maui.Clickables;

internal sealed class AppleHorizontalDrawerHandler : ViewHandler<HorizontalDrawerView, AppleDrawerView>
{
    private static readonly IPropertyMapper<HorizontalDrawerView, AppleHorizontalDrawerHandler> Properties =
        new PropertyMapper<HorizontalDrawerView, AppleHorizontalDrawerHandler>(ViewMapper)
        {
            [nameof(HorizontalDrawerView.Surface)] = (handler, _) => handler.PlatformView.ApplySurface(),
        };

    public AppleHorizontalDrawerHandler() : base(Properties) { }
    protected override AppleDrawerView CreatePlatformView() => new(VirtualView, MauiContext!);

    protected override void ConnectHandler(AppleDrawerView platformView)
    {
        base.ConnectHandler(platformView);
        VirtualView.Motion = platformView;
        platformView.ApplySurface();
        VirtualView.Owner.OnAppleHorizontalReady(platformView);
    }

    protected override void DisconnectHandler(AppleDrawerView platformView)
    {
        platformView.Disconnect();
        VirtualView.Motion = null;
        base.DisconnectHandler(platformView);
    }
}

/// <summary>
/// UIKit recognizes edge input and scrubs an interruptible native animator over the retained surface.
/// </summary>
internal sealed class AppleDrawerView : UIView, IHorizontalDrawerMotion
{
    // Verified in MAUI 10.0.110 PhoneFlyoutPageRenderer.LayoutChildren:
    // UIView.Animate(0.25, 0, UIViewAnimationOptions.CurveEaseOut, ...).
    private const double FlyoutDuration = .25;
    private readonly HorizontalDrawerView _view;
    private readonly IMauiContext _context;
    private readonly UIView _pane = new() { ClipsToBounds = true };
    private readonly UIView _shade;
    private UIView? _surface, _host;
    private UIScreenEdgePanGestureRecognizer? _left, _right;
    private UIPanGestureRecognizer? _close;
    private UITapGestureRecognizer? _water;
    private UIViewPropertyAnimator? _animator;
    private TaskCompletionSource<bool>? _completion;
    private MenuDrawerEdge _edge;
    private bool _interactive, _targetOpen, _open, _disconnected;
    private int _revision;

    internal AppleDrawerView(HorizontalDrawerView view, IMauiContext context)
    {
        _view = view; _context = context;
        _shade = view.Owner.GetHorizontalShade(context);
        BackgroundColor = UIColor.Clear;
        _pane.Hidden = true;
        AddSubview(_pane);
        _water = new UITapGestureRecognizer(() => _view.Owner.TryDismiss())
        {
            CancelsTouchesInView = false,
            ShouldReceiveTouch = (_, touch) =>
            {
                for (var current = touch.View; current is not null && current != this; current = current.Superview)
                    if (current is UIControl) return false;
                return _view.Owner.IsPresented && _pane.Frame.Contains(touch.LocationInView(this));
            },
        };
        AddGestureRecognizer(_water);
    }

    public override CGSize SizeThatFits(CGSize size)
    {
        var desired = ((ICrossPlatformLayout)_view).CrossPlatformMeasure(size.Width, size.Height);
        return new CGSize(desired.Width, desired.Height);
    }

    public override void LayoutSubviews()
    {
        base.LayoutSubviews();
        ((ICrossPlatformLayout)_view).CrossPlatformArrange(new Rect(0, 0, Bounds.Width, Bounds.Height));
        var width = Math.Min(320, Bounds.Width * .8);
        _pane.Bounds = new CGRect(0, 0, width, Bounds.Height);
        _pane.Center = new CGPoint(_edge == MenuDrawerEdge.Right ? Bounds.Width - width / 2 : width / 2, Bounds.Height / 2);
        if (_animator is null) _pane.Transform = Offset(_open);
    }

    internal void ApplySurface()
    {
        var next = _view.Surface?.ToPlatform(_context);
        if (!ReferenceEquals(_surface, next))
        {
            _surface?.RemoveFromSuperview();
            _surface = next;
            if (next is not null) _pane.AddSubview(next);
        }
        _edge = _view.Edge;
        SetNeedsLayout();
        Synchronize();
    }

    private CGAffineTransform Offset(bool open)
        => CGAffineTransform.MakeTranslation(open ? 0 : (_edge == MenuDrawerEdge.Right ? 1 : -1) * _pane.Bounds.Width, 0);

    public Task PresentAsync(bool presented, MenuDrawerEdge edge)
    {
        if (_disconnected) return Task.CompletedTask;
        _edge = edge;
        ApplySurface();
        if (_interactive)
        {
            _completion ??= new(TaskCreationOptions.RunContinuationsAsynchronously);
            if (!presented && _animator is { } active)
            {
                _interactive = false;
                active.Reversed = _targetOpen;
                active.ContinueAnimation(null, 0);
            }
            return _completion.Task;
        }
        if (_animator is not null && _targetOpen == presented && _completion is { } pending)
            return pending.Task;
        if (_animator is null && _open == presented) return Task.CompletedTask;
        return StartAnimator(presented, false);
    }

    private Task StartAnimator(bool open, bool interactive)
    {
        var revision = ++_revision;
        _completion?.TrySetResult(true);
        if (_animator is { } old)
        {
            old.StopAnimation(false);
            old.FinishAnimation(UIViewAnimatingPosition.Current);
            old.Dispose();
            _animator = null;
        }
        var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        _completion = completion;
        _targetOpen = open;
        _pane.Hidden = false;
        LayoutIfNeeded();
        var startOpen = _open;
        if (interactive) _pane.Transform = Offset(startOpen);
        var animator = new UIViewPropertyAnimator(FlyoutDuration, UIViewAnimationCurve.EaseOut, () =>
        {
            _pane.Transform = Offset(open);
            _shade.Alpha = open ? 1 : 0;
        });
        _animator = animator;
        animator.AddCompletion(position =>
        {
            if (revision != _revision) { completion.TrySetResult(true); return; }
            _open = position == UIViewAnimatingPosition.Start ? startOpen : open;
            _pane.Hidden = !_open;
            _animator = null;
            completion.TrySetResult(true);
            if (!_open) _view.Owner.NativeHorizontalClosed();
            animator.Dispose();
        });
        animator.StartAnimation();
        if (interactive) animator.PauseAnimation();
        return completion.Task;
    }

    internal void Attach(UIView host)
    {
        if (ReferenceEquals(_host, host)) return;
        Detach();
        _host = host;
        _left = EdgePan(UIRectEdge.Left, MenuDrawerEdge.Left);
        _right = EdgePan(UIRectEdge.Right, MenuDrawerEdge.Right);
        host.AddGestureRecognizer(_left); host.AddGestureRecognizer(_right);
        _close = new UIPanGestureRecognizer(pan => Pan(pan, _edge, false))
        {
            CancelsTouchesInView = true, MaximumNumberOfTouches = 1,
            ShouldBegin = gesture => _view.Owner.IsGestureEnabled && _view.Owner.IsPresented
                && _view.Owner.Edge is MenuDrawerEdge.Left or MenuDrawerEdge.Right
                && gesture is UIPanGestureRecognizer pan
                && Math.Abs(pan.VelocityInView(this).X) > Math.Abs(pan.VelocityInView(this).Y),
        };
        _pane.AddGestureRecognizer(_close);
    }

    private UIScreenEdgePanGestureRecognizer EdgePan(UIRectEdge nativeEdge, MenuDrawerEdge edge)
    {
        var pan = new UIScreenEdgePanGestureRecognizer
        {
            Edges = nativeEdge, CancelsTouchesInView = true,
            // UIKit owns recognition, including directional hysteresis and touch slop.
            ShouldBegin = _ => _view.Owner.IsGestureEnabled && !_view.Owner.IsPresented,
        };
        // Register after construction so the binding retains the callback target.
        pan.AddTarget(sender => Pan((UIPanGestureRecognizer)sender, edge, true));
        return pan;
    }

    private void Pan(UIPanGestureRecognizer pan, MenuDrawerEdge edge, bool opening)
    {
        var inward = edge == MenuDrawerEdge.Left ? 1d : -1d;
        switch (pan.State)
        {
            case UIGestureRecognizerState.Began:
                _edge = edge; _interactive = true;
                if (opening && _view.Requested?.Invoke(edge) != true) { _interactive = false; return; }
                _ = StartAnimator(opening, true);
                break;
            case UIGestureRecognizerState.Changed when _interactive:
                var distance = (double)pan.TranslationInView(_host).X * inward * (opening ? 1 : -1);
                if (_animator is not null) _animator.FractionComplete = (System.Runtime.InteropServices.NFloat)Math.Clamp(distance / Math.Max(1, (double)_pane.Bounds.Width), 0, 1);
                break;
            case UIGestureRecognizerState.Ended when _interactive:
            case UIGestureRecognizerState.Cancelled when _interactive:
            case UIGestureRecognizerState.Failed when _interactive:
                _interactive = false;
                if (_animator is not { } animator) return;
                var velocity = (double)pan.VelocityInView(_host).X * inward;
                var progress = opening ? (double)animator.FractionComplete : 1 - (double)animator.FractionComplete;
                var open = pan.State != UIGestureRecognizerState.Ended ? !opening
                    : Math.Abs(velocity) >= 400 ? velocity > 0 : progress >= .5;
                animator.Reversed = open != _targetOpen;
                // Continue the native animator with its original BCL duration and curve.
                animator.ContinueAnimation(null, 0);
                break;
        }
    }

    public void Synchronize()
    {
        if (!_view.Owner.IsGestureEnabled && _interactive && _animator is { } animator)
        {
            _interactive = false;
            animator.Reversed = true;
            animator.ContinueAnimation(null, 0);
        }
    }

    public override UIView? HitTest(CGPoint point, UIEvent? uievent)
        => !_pane.Hidden && _pane.Frame.Contains(point) ? base.HitTest(point, uievent) : null;

    internal void Detach()
    {
        if (_left is not null) { _host?.RemoveGestureRecognizer(_left); _left.Dispose(); _left = null; }
        if (_right is not null) { _host?.RemoveGestureRecognizer(_right); _right.Dispose(); _right = null; }
        if (_close is not null) { _pane.RemoveGestureRecognizer(_close); _close.Dispose(); _close = null; }
        _host = null;
    }

    public void Disconnect()
    {
        _disconnected = true;
        ++_revision;
        Detach();
        if (_water is not null) { RemoveGestureRecognizer(_water); _water.Dispose(); _water = null; }
        _animator?.StopAnimation(true); _animator?.Dispose(); _animator = null;
        _completion?.TrySetResult(true);
    }
}

partial class OPMenuDrawer
{
    internal UIView GetHorizontalShade(IMauiContext context) => _dimmer.ToPlatform(context);
    private UIView? _appleGestureHost;
    private AppleDrawerView? AppleMotion => _horizontal?.Handler?.PlatformView as AppleDrawerView;
    public void AttachHorizontalGestures(UIView host)
    {
        _appleGestureHost = host;
        AppleMotion?.Attach(host);
    }
    public void DetachHorizontalGestures() { AppleMotion?.Detach(); _appleGestureHost = null; }
    internal void OnAppleHorizontalReady(AppleDrawerView view)
    {
        if (_appleGestureHost is { } host) view.Attach(host);
    }
}
#endif
