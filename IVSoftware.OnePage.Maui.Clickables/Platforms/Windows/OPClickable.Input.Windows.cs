using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Events;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml.Input;
using System.Runtime.InteropServices;
using NativeElement = Microsoft.UI.Xaml.FrameworkElement;
using NativePoint = Windows.Foundation.Point;
using NativePointer = Microsoft.UI.Xaml.Input.Pointer;

namespace IVSoftware.OnePage.Maui.Clickables;

public partial class OPClickable
{
    private const double HoverEdgeThickness = 10;
    private NativeElement? _pointerSurface;
    private NativePointer? _capturedPointer;

    partial void AttachNativeInput()
    {
        if (Handler?.PlatformView is not NativeElement surface || ReferenceEquals(surface, _pointerSurface))
            return;

        DetachNativeInput();
        _pointerSurface = surface;
        if (surface is Microsoft.UI.Xaml.Controls.Panel panel && panel.Background is null)
            panel.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
        surface.PointerEntered += OnNativePointerMoved;
        surface.PointerMoved += OnNativePointerMoved;
        surface.PointerExited += OnNativePointerExited;
        surface.PointerPressed += OnNativePointerPressed;
        surface.PointerReleased += OnNativePointerReleased;
        surface.PointerCanceled += OnNativePointerCanceled;
        surface.PointerCaptureLost += OnNativePointerCanceled;
    }

    partial void DetachNativeInput()
    {
        if (_pointerSurface is not { } surface)
            return;

        surface.PointerEntered -= OnNativePointerMoved;
        surface.PointerMoved -= OnNativePointerMoved;
        surface.PointerExited -= OnNativePointerExited;
        surface.PointerPressed -= OnNativePointerPressed;
        surface.PointerReleased -= OnNativePointerReleased;
        surface.PointerCanceled -= OnNativePointerCanceled;
        surface.PointerCaptureLost -= OnNativePointerCanceled;
        ReleaseNativePointer();
        _pointerSurface = null;
    }

    private async void OnNativePointerPressed(object sender, PointerRoutedEventArgs e)
    {
        if (_pointerSurface is not { } surface || _capturedPointer is not null || !IsEnabled)
            return;

        var point = e.GetCurrentPoint(surface.XamlRoot?.Content);
        var mouse = e.Pointer.PointerDeviceType == PointerDeviceType.Mouse;
        var buttons = GetButtonFlags(point.Properties, mouse);
        if (mouse && (buttons & OnePagePointerButton.Left) == 0)
        {
            await ObserveWindowsPointerAsync(e, moved: false);
            return;
        }
        if (!surface.CapturePointer(e.Pointer))
            return;

        _capturedPointer = e.Pointer;
        e.Handled = true;
        var press = BeginInputAsync(new(point.Position.X, point.Position.Y), buttons);
        await Task.WhenAll(press, ObserveWindowsPointerAsync(e, moved: false));
    }

    private async void OnNativePointerMoved(object sender, PointerRoutedEventArgs e)
    {
        var movement = ObserveWindowsPointerAsync(e, moved: true);
        if (_pointerSurface is not { } surface || _capturedPointer?.PointerId != e.Pointer.PointerId)
        {
            await movement;
            return;
        }

        var point = e.GetCurrentPoint(surface.XamlRoot?.Content);
        var mouse = e.Pointer.PointerDeviceType == PointerDeviceType.Mouse;
        var buttons = GetButtonFlags(point.Properties, mouse);
        var position = new OPPoint(point.Position.X, point.Position.Y);
        e.Handled = true;
        if (mouse && (buttons & OnePagePointerButton.Left) == 0)
        {
            // Chording can report a primary-button release as a move.
            var local = e.GetCurrentPoint(surface).Position;
            ReleaseNativePointer();
            await Task.WhenAll(movement, FinishInputAsync(position, buttons, canceled: false,
                allowClick: ContainsPointer(surface, local)));
        }
        else
        {
            await Task.WhenAll(movement, MoveInputAsync(position, buttons));
        }
    }

    private async void OnNativePointerExited(object sender, PointerRoutedEventArgs e)
    {
        if (_pointerSurface is not { } surface || e.Pointer.PointerDeviceType != PointerDeviceType.Mouse)
            return;

        var point = e.GetCurrentPoint(surface.XamlRoot?.Content);
        await ObservePointerAsync(new(point.Position.X, point.Position.Y), GetButtonFlags(point.Properties, mouse: true),
            isOver: false);
    }

    private async void OnNativePointerReleased(object sender, PointerRoutedEventArgs e)
    {
        var hover = ObserveWindowsPointerAsync(e, moved: false);
        if (_pointerSurface is not { } surface || _capturedPointer?.PointerId != e.Pointer.PointerId)
        {
            await hover;
            return;
        }

        var point = e.GetCurrentPoint(surface.XamlRoot?.Content);
        var buttons = GetButtonFlags(point.Properties, e.Pointer.PointerDeviceType == PointerDeviceType.Mouse);
        if ((buttons & OnePagePointerButton.Left) != 0)
        {
            await hover;
            return;
        }
        var local = e.GetCurrentPoint(surface).Position;
        e.Handled = true;
        ReleaseNativePointer();
        var release = FinishInputAsync(new(point.Position.X, point.Position.Y), buttons, canceled: false,
            allowClick: ContainsPointer(surface, local));
        await Task.WhenAll(release, hover);
    }

    private async void OnNativePointerCanceled(object sender, PointerRoutedEventArgs e)
    {
        if (_capturedPointer?.PointerId != e.Pointer.PointerId)
            return;

        ReleaseNativePointer();
        await FinishInputAsync(_lastInputPosition, OnePagePointerButton.None, canceled: true);
    }

    private Task ObserveWindowsPointerAsync(PointerRoutedEventArgs e, bool moved)
    {
        if (_pointerSurface is not { } surface || e.Pointer.PointerDeviceType != PointerDeviceType.Mouse)
            return Task.CompletedTask;

        var point = e.GetCurrentPoint(surface.XamlRoot?.Content);
        var local = e.GetCurrentPoint(surface).Position;
        var buttons = GetButtonFlags(point.Properties, mouse: true);
        var isOver = ContainsPointer(surface, local);
        var nearEdges = OnePagePointerEdge.None;
        if (isOver && buttons == OnePagePointerButton.None)
        {
            if (local.X < HoverEdgeThickness) nearEdges |= OnePagePointerEdge.Left;
            if (local.X >= surface.ActualWidth - HoverEdgeThickness) nearEdges |= OnePagePointerEdge.Right;
            if (local.Y < HoverEdgeThickness) nearEdges |= OnePagePointerEdge.Top;
            if (local.Y >= surface.ActualHeight - HoverEdgeThickness) nearEdges |= OnePagePointerEdge.Bottom;
        }
        return ObservePointerAsync(new(point.Position.X, point.Position.Y), buttons, isOver, moved, nearEdges);
    }

    private void ReleaseNativePointer()
    {
        var pointer = _capturedPointer;
        _capturedPointer = null;
        if (pointer is not null)
            _pointerSurface?.ReleasePointerCapture(pointer);
    }

    private static bool ContainsPointer(NativeElement surface, NativePoint position) =>
        position.X >= 0 && position.X < surface.ActualWidth && position.Y >= 0 && position.Y < surface.ActualHeight;

    private static OnePagePointerButton GetButtonFlags(PointerPointProperties point, bool mouse)
    {
        if (!mouse)
            return OnePagePointerButton.None;

        var buttons = OnePagePointerButton.None;
        if (point.IsLeftButtonPressed) buttons |= OnePagePointerButton.Left;
        if (point.IsRightButtonPressed) buttons |= OnePagePointerButton.Right;
        if (point.IsMiddleButtonPressed) buttons |= OnePagePointerButton.Middle;
        if (point.IsXButton1Pressed) buttons |= OnePagePointerButton.XButton1;
        if (point.IsXButton2Pressed) buttons |= OnePagePointerButton.XButton2;
        return buttons;
    }

    partial void ReadNativeMouseButtons(ref OnePagePointerButton buttons)
    {
        // A request must read the current state even while the mouse is outside this surface.
        if (GetAsyncKeyState(0x01) < 0) buttons |= OnePagePointerButton.Left;
        if (GetAsyncKeyState(0x02) < 0) buttons |= OnePagePointerButton.Right;
        if (GetAsyncKeyState(0x04) < 0) buttons |= OnePagePointerButton.Middle;
        if (GetAsyncKeyState(0x05) < 0) buttons |= OnePagePointerButton.XButton1;
        if (GetAsyncKeyState(0x06) < 0) buttons |= OnePagePointerButton.XButton2;
    }

    partial void ReadNativeModifiers(ref OnePageModifier modifiers)
    {
        if (GetAsyncKeyState(0x10) < 0) modifiers |= OnePageModifier.Shift;
        if (GetAsyncKeyState(0x11) < 0) modifiers |= OnePageModifier.Control;
        if (GetAsyncKeyState(0x12) < 0) modifiers |= OnePageModifier.Alt;
    }

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern short GetAsyncKeyState(int virtualKey);
}
