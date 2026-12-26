using IVSoftware.OnePage.Portable.Demo.Templates;
using IVSoftware.OnePage.Maui.Clickables;

namespace IVSoftware.OnePage.Maui.OPButton.Demo;

/// <summary>
/// Keep the drawer button as the sole input target beneath the submenu cue.
/// </summary>
[Microsoft.Maui.Controls.Internals.Preserve(AllMembers = true)]
public sealed class StyleMenuParent : MenuDrawerItemView, IMenuItemWithChildren
{
    protected override void OnItemContextChanged(MenuDrawerItemContext context)
    {
        if (Content is Grid existing && existing.Children.Contains(context.Button))
            return;

        var row = new Grid();
        row.Add(context.Button);
        row.Add(new Label
        {
            Text = "›",
            FontSize = 24,
            Margin = new Thickness(0, 0, 16, 0),
            HorizontalOptions = LayoutOptions.End,
            VerticalOptions = LayoutOptions.Center,
            InputTransparent = true
        });
        Content = row;
    }
}