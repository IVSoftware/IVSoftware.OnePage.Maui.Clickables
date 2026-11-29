using Android.Views;
using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Events;
using NativeView = Android.Views.View;

namespace IVSoftware.OnePage.Maui.Clickables;

public partial class OPClickable
{
    private NativeView? _touchSurface;
    private int? _touchPointer;
    private bool _ownsTouchSequence;
    private OnePagePointerButton _androidMouseButtons;
    private OnePageModifier _androidModifiers;

    partial void AttachNativeInput()
    {
        if (Handler?.PlatformView is not NativeView surface || ReferenceEquals(surface, _touchSurface))
            return;

        DetachNativeInput();
        _touchSurface = surface;
        surface.Touch += OnNativeTouch;
    }

    partial void DetachNativeInput()
    {
        if (_touchSurface is { } surface)
        {
            surface.Touch -= OnNativeTouch;
            if (_ownsTouchSequence)
                surface.Parent?.RequestDisallowInterceptTouchEvent(false);
        }
        _touchSurface = null;
        _touchPointer = null;
        _ownsTouchSequence = false;
        _androidMouseButtons = OnePagePointerButton.None;
        _androidModifiers = default;
    }

    partial void ReadNativeMouseButtons(ref OnePagePointerButton buttons) => buttons = _androidMouseButtons;
    partial void ReadNativeModifiers(ref OnePageModifier modifiers) => modifiers = _androidModifiers;

    private async void OnNativeTouch(object? sender, NativeView.TouchEventArgs e)
    {
        if (sender is not NativeView surface || e.Event is not { } input || !IsEnabled)
            return;

        var density = surface.Resources?.DisplayMetrics?.Density ?? 1;
        // Raw coordinates stay fixed when the demo moves this control under the finger.
        var position = new OPPoint(input.RawX / density, input.RawY / density);
        var buttons = OnePagePointerButton.None;
        if (input.PointerCount != 0 && input.GetToolType(0) == MotionEventToolType.Mouse)
        {
            var nativeButtons = input.ButtonState;
            if ((nativeButtons & MotionEventButtonState.Primary) != 0) buttons |= OnePagePointerButton.Left;
            if ((nativeButtons & MotionEventButtonState.Secondary) != 0) buttons |= OnePagePointerButton.Right;
            if ((nativeButtons & MotionEventButtonState.Tertiary) != 0) buttons |= OnePagePointerButton.Middle;
            if ((nativeButtons & MotionEventButtonState.Back) != 0) buttons |= OnePagePointerButton.XButton1;
            if ((nativeButtons & MotionEventButtonState.Forward) != 0) buttons |= OnePagePointerButton.XButton2;
        }
        _androidMouseButtons = buttons;
        var metaState = input.MetaState;
        _androidModifiers = default;
        if ((metaState & MetaKeyStates.ShiftOn) != 0) _androidModifiers |= OnePageModifier.Shift;
        if ((metaState & MetaKeyStates.CtrlOn) != 0) _androidModifiers |= OnePageModifier.Control;
        if ((metaState & MetaKeyStates.AltOn) != 0) _androidModifiers |= OnePageModifier.Alt;
        var isOver = input.GetX() >= 0 && input.GetX() < surface.Width
            && input.GetY() >= 0 && input.GetY() < surface.Height;

        switch (input.ActionMasked)
        {
            case MotionEventActions.Down:
                _touchPointer = input.GetPointerId(0);
                _ownsTouchSequence = e.Handled = true;
                surface.Parent?.RequestDisallowInterceptTouchEvent(true);
                var press = BeginInputAsync(position, buttons);
                await Task.WhenAll(press, ObservePointerAsync(position, buttons, isOver));
                break;
            case MotionEventActions.Move when _ownsTouchSequence:
                e.Handled = true;
                if (_touchPointer == input.GetPointerId(0))
                {
                    var pan = MoveInputAsync(position, buttons);
                    await Task.WhenAll(pan, ObservePointerAsync(position, buttons, isOver, moved: true));
                }
                break;
            case MotionEventActions.PointerDown when _ownsTouchSequence:
                e.Handled = true;
                _touchPointer = null;
                var cancel = FinishInputAsync(_lastInputPosition, buttons, canceled: true);
                await Task.WhenAll(cancel, ObservePointerAsync(position, buttons, isOver: false));
                break;
            case MotionEventActions.Up or MotionEventActions.Cancel when _ownsTouchSequence:
                e.Handled = true;
                _touchPointer = null;
                _ownsTouchSequence = false;
                surface.Parent?.RequestDisallowInterceptTouchEvent(false);
                var release = FinishInputAsync(position, buttons,
                    canceled: input.ActionMasked == MotionEventActions.Cancel, allowClick: isOver);
                await Task.WhenAll(release, ObservePointerAsync(position, buttons, isOver: false));
                break;
            case MotionEventActions.PointerUp when _ownsTouchSequence:
                e.Handled = true;
                break;
        }
    }
}
