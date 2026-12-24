using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
#if WINDOWS
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace IVSoftware.OnePage.Maui.Clickables;

public partial class OPMenuDrawer
{
    private UIElement? _backKeyRoot;
    private KeyEventHandler? _backKeyHandler;

    partial void AttachNativeBackHandler()
    {
        DetachNativeBackHandler();
        if (Handler?.PlatformView is FrameworkElement native && native.XamlRoot?.Content is UIElement root)
        {
            _backKeyRoot = root;
            _backKeyHandler = OnDrawerKeyDown;
            root.AddHandler(UIElement.PreviewKeyDownEvent, _backKeyHandler, true);
        }
    }

    partial void DetachNativeBackHandler()
    {
        if (_backKeyRoot is { } root && _backKeyHandler is { } handler)
            root.RemoveHandler(UIElement.PreviewKeyDownEvent, handler);
        _backKeyRoot = null;
        _backKeyHandler = null;
    }

    private void OnDrawerKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if ((e.Key == VirtualKey.Escape || e.Key == VirtualKey.GoBack) && TryDismiss())
            e.Handled = true;
    }
}
#endif
