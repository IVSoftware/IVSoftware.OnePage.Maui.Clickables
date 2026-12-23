#if ANDROID
using IVSoftware.OnePage.Portable.Interface.Views;

namespace IVSoftware.OnePage.Maui.Clickables;

public partial class OPMenuDrawer
{
    static partial void ApplyItemAlignment(Button button, MenuDrawerEdge edge)
    {
        if (button.Handler?.PlatformView is Android.Widget.Button native)
            native.Gravity = Android.Views.GravityFlags.CenterVertical |
                (edge == MenuDrawerEdge.Left ? Android.Views.GravityFlags.Left
                : edge == MenuDrawerEdge.Right ? Android.Views.GravityFlags.Right
                : Android.Views.GravityFlags.CenterHorizontal);
    }
}
#endif
