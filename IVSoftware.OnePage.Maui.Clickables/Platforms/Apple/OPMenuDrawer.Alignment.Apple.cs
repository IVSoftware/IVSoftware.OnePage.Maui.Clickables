#if IOS || MACCATALYST
using IVSoftware.OnePage.Portable.Interface.Views;

namespace IVSoftware.OnePage.Maui.Clickables;

public partial class OPMenuDrawer
{
    static partial void ApplyItemAlignment(Button button, MenuDrawerEdge edge)
    {
        if (button.Handler?.PlatformView is UIKit.UIButton native)
        {
            native.HorizontalAlignment = edge == MenuDrawerEdge.Left ? UIKit.UIControlContentHorizontalAlignment.Left
                : edge == MenuDrawerEdge.Right ? UIKit.UIControlContentHorizontalAlignment.Right
                : UIKit.UIControlContentHorizontalAlignment.Center;
            if (native.TitleLabel is { } title)
                title.TextAlignment = edge == MenuDrawerEdge.Left ? UIKit.UITextAlignment.Left
                    : edge == MenuDrawerEdge.Right ? UIKit.UITextAlignment.Right : UIKit.UITextAlignment.Center;
        }
    }
}
#endif
