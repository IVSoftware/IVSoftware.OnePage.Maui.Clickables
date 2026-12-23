#if WINDOWS
using IVSoftware.OnePage.Portable.Interface.Views;

namespace IVSoftware.OnePage.Maui.Clickables;

public partial class OPMenuDrawer
{
    static partial void ApplyItemAlignment(Button button, MenuDrawerEdge edge)
    {
        if (button.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.Button native)
            native.HorizontalContentAlignment = edge == MenuDrawerEdge.Left ? Microsoft.UI.Xaml.HorizontalAlignment.Left
                : edge == MenuDrawerEdge.Right ? Microsoft.UI.Xaml.HorizontalAlignment.Right
                : Microsoft.UI.Xaml.HorizontalAlignment.Center;
    }
}
#endif
