using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Events;

namespace IVSoftware.OnePage.Maui.Clickables;

public partial class OPClickable
{
    private const double PanThreshold = 8;
    private OPPoint? _pressPosition;
    private OPPoint _lastInputPosition;
    private long _inputGestureId;
    private bool _inputPanning;
    private OPPoint? _lastPointerPosition;
    private OnePagePointerEdge _nearEdges;

    private void InitializeInput()
    {
        Framework.RegisterEventHandler((typeof(MouseButtonsRequestEventArgs), static (sender, e) =>
        {
            if (sender is IOnePageMappable { PlatformContext: OPClickable source }
                && e is MouseButtonsRequestEventArgs request)
            {
                var buttons = OnePagePointerButton.None;
                source.ReadNativeMouseButtons(ref buttons);
                request.MouseButtons = buttons;
            }
        }));
        Framework.RegisterEventHandler((typeof(ModifiersRequestEventArgs), static (sender, e) =>
        {
            if (sender is IOnePageMappable { PlatformContext: OPClickable source }
                && e is ModifiersRequestEventArgs request)
            {
                var modifiers = default(OnePageModifier);
                source.ReadNativeModifiers(ref modifiers);
                request.Modifiers = modifiers;
            }
        }));

        Loaded += (_, _) =>
        {
            if (IsEnabled) AttachNativeInput();
        };
        Unloaded += async (_, _) => await DetachInputAsync();
        HandlerChanging += async (_, _) => await DetachInputAsync();
        HandlerChanged += (_, _) =>
        {
            if (IsEnabled) AttachNativeInput();
        };
        ((BindableObject)this).PropertyChanged += async (_, e) =>
        {
            if (e.PropertyName == nameof(IsEnabled))
            {
                if (!IsEnabled)
                    await DetachInputAsync();
                else if (IsLoaded)
                    AttachNativeInput();
            }
        };
    }

    private Task BeginInputAsync(OPPoint position, OnePagePointerButton buttons)
    {
        _inputGestureId++;
        _pressPosition = _lastInputPosition = position;
        _inputPanning = false;
        return PerformClickableEvent(this, new(new OnePagePointerEventArgs
        {
            Position = position,
            MouseButtons = buttons,
        }, ClickableEventType.Pressed));
    }

    private Task MoveInputAsync(OPPoint position, OnePagePointerButton buttons)
    {
        if (_pressPosition is not { } origin)
            return Task.CompletedTask;

        _lastInputPosition = position;
        var threshold = Math.Max(Math.Abs(position.X - origin.X), Math.Abs(position.Y - origin.Y));
        if (!_inputPanning && threshold < PanThreshold)
            return Task.CompletedTask;

        var kind = _inputPanning ? ClickableEventType.PanUpdated : ClickableEventType.PanStarted;
        _inputPanning = true;
        return PerformClickableEvent(this, new(new OnePagePanEventArgs
        {
            GestureId = _inputGestureId,
            Origin = origin,
            Position = position,
            MouseButtons = buttons,
        }, kind));
    }

    private async Task FinishInputAsync(
        OPPoint position, OnePagePointerButton buttons, bool canceled, bool allowClick = false)
    {
        if (_pressPosition is not { } origin)
            return;

        var gestureId = _inputGestureId;
        var wasPanning = _inputPanning;
        _pressPosition = null;
        _inputPanning = false;

        var releaseArgs = new OnePagePointerEventArgs { Position = position, MouseButtons = buttons };
        var released = PerformClickableEvent(this, new(releaseArgs, ClickableEventType.Released));
        if (wasPanning)
        {
            var settled = PerformClickableEvent(this, new(new OnePagePanEventArgs
            {
                GestureId = gestureId,
                Position = position,
                MouseButtons = buttons,
            }, canceled ? ClickableEventType.PanCanceled : ClickableEventType.PanCompleted));
            await Task.WhenAll(released, settled);
        }
        else
        {
            await released;
            var displacement = Math.Max(Math.Abs(position.X - origin.X), Math.Abs(position.Y - origin.Y));
            if (allowClick && !canceled && displacement < PanThreshold && gestureId == _inputGestureId && IsEnabled && IsLoaded)
                await PerformClickableEvent(this, new(releaseArgs, ClickableEventType.Clicked));
        }
    }

    /// <summary>
    /// Dispatches keyboard, accessibility, or a native tap as a fresh activation.
    /// </summary>
    internal async Task PerformNativeActivationAsync()
    {
        if (!IsEnabled || _pressPosition.HasValue)
            return;

        var gestureId = ++_inputGestureId;
        var pressed = PerformClickableEvent(this, new(ClickableEventType.Pressed));
        var released = PerformClickableEvent(this, new(ClickableEventType.Released));
        await Task.WhenAll(pressed, released);
        if (gestureId == _inputGestureId && IsEnabled)
            await PerformClickableEvent(this, new(ClickableEventType.Clicked));
    }

    private async Task DetachInputAsync()
    {
        // Invalidate a tap if its release sink was still pending when the surface detached.
        _inputGestureId += _pressPosition.HasValue ? 0 : 1;
        DetachNativeInput();
        var release = FinishInputAsync(_lastInputPosition, OnePagePointerButton.None, canceled: true);
        var exited = ObservePointerAsync(_lastPointerPosition ?? _lastInputPosition,
            OnePagePointerButton.None, isOver: false);
        await Task.WhenAll(release, exited);
    }

    private async Task ObservePointerAsync(
        OPPoint position, OnePagePointerButton buttons, bool isOver, bool moved = false,
        OnePagePointerEdge nearEdges = OnePagePointerEdge.None)
    {
        var direction = OnePagePointerDirection.None;
        if (_lastPointerPosition is { } previous)
        {
            if (position.X < previous.X) direction |= OnePagePointerDirection.Left;
            if (position.X > previous.X) direction |= OnePagePointerDirection.Right;
            if (position.Y < previous.Y) direction |= OnePagePointerDirection.Up;
            if (position.Y > previous.Y) direction |= OnePagePointerDirection.Down;
        }
        var presenceChanged = IsPointerOver != isOver;
        var proximityChanged = _nearEdges != nearEdges;
        _lastPointerPosition = isOver ? position : null;
        _nearEdges = nearEdges;
        if (!presenceChanged && !moved && !proximityChanged)
            return;

        var sample = new OnePagePointerEventArgs
        {
            Position = position,
            MouseButtons = buttons,
            Direction = direction,
            NearEdges = nearEdges,
        };
        var presence = presenceChanged
            ? PerformClickableEvent(this, new(sample, isOver ? ClickableEventType.PointerEntered : ClickableEventType.PointerExited))
            : Task.CompletedTask;
        var movement = moved
            ? PerformClickableEvent(this, new(sample, ClickableEventType.PointerMoved))
            : Task.CompletedTask;
        var proximity = proximityChanged
            ? PerformClickableEvent(this, new(sample, ClickableEventType.PointerProximityChanged))
            : Task.CompletedTask;
        await Task.WhenAll(presence, movement, proximity);
    }

    partial void AttachNativeInput();
    partial void DetachNativeInput();
    partial void ReadNativeMouseButtons(ref OnePagePointerButton buttons);
    partial void ReadNativeModifiers(ref OnePageModifier modifiers);
}
