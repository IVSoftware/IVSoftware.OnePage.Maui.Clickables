#if DEBUG
using IVSoftware.OnePage.Maui.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Demo.ClickableStack;
using IVSoftware.Portable;
using Icon = IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageIcons;
using Position = Microsoft.Maui.Controls.Button.ButtonContentLayout.ImagePosition;

namespace IVSoftware.OnePage.Maui.OPClickableStack.Demo;

public partial class MainPage
{
    /// <summary>
    /// Exercises the retained button presentations and leaves the captioned bar visible for inspection.
    /// </summary>
    private void VerifyCaptions(string reportPath)
    {
        static OPButton[] Buttons(Clickables.OPClickableStack stack) => stack.PortableContext.Buttons
            .Select(peer => (OPButton)peer.PlatformContext!).ToArray();

        static bool HasCaption(OPButton button, string caption, Position position, Icon icon) =>
            button.Text == caption &&
            button.ContentLayout.Position == position &&
            button.ImageSource is FontImageSource image && image.Glyph == icon.ToGlyph();

        var checks = new Dictionary<string, bool>();
        var stack = new Clickables.OPClickableStack();
        stack.Configure<AddEditDeleteMore>();
        checks["compact"] = Buttons(stack).Length == 4 &&
            Buttons(stack).All(b => b.WidthTracksHeight) && Buttons(stack)[3].Text == Icon.EllipsisHorizontal.ToGlyph();
        stack.Configure<CaptionOnly>();
        checks["textOnly"] = Buttons(stack) is [{ Text: "Edit", ImageSource: null }];
        stack.Configure<CaptionAbove>();
        var edit = Buttons(stack).Single();
        checks["bottom"] = edit.WidthTracksHeight && HasCaption(edit, "Edit", Position.Bottom, Icon.Edit);
        stack.Orientation = ClickableStackOrientation.Vertical;
        stack.Configure<CaptionAbove>();
        checks["retained"] = !edit.WidthTracksHeight && ReferenceEquals(Buttons(stack).Single(), edit) &&
            HasCaption(edit, "Edit", Position.Bottom, Icon.Edit);
        stack.Configure<ApplyCancel>();
        checks["plain"] = Buttons(stack) is [{ Text: "Apply", ImageSource: null }, { Text: "Cancel", ImageSource: null }];
        stack.Configure<ApplyCancelGOL>();
        checks["left"] = HasCaption(Buttons(stack)[0], "Apply", Position.Left, Icon.Checked);
        stack.Configure<ApplyCancelGOR>();
        checks["right"] = HasCaption(Buttons(stack)[0], "Apply", Position.Right, Icon.Checked);

        // Drive the same lower ellipsis as the user, including the wrap to Hidden.
        var selector = DemoStack.PortableContext.Buttons.Single(b =>
            Equals(b.OnePageId, DemoStackConfig.CommandBarStack));
        void NextPreset()
        {
            selector.PerformClickableEvent(selector, new ClickableEventArgs(selector, ClickableEventType.Pressed));
            selector.PerformClickableEvent(selector, new ClickableEventArgs(selector, ClickableEventType.Released));
        }
        var cycle = new[] { typeof(Blank), typeof(AddEditDeleteMore), typeof(EditorText),
            typeof(EditorTextLink), typeof(EditorLinks), typeof(EditorLinksBottom),
            typeof(EditorActions), typeof(EditorActionsBottom), typeof(Empty) };
        var observed = new List<string>();
        foreach (var expected in cycle)
        {
            NextPreset();
            observed.Add(CommandStack.PortableContext.StackConfig?.Name ?? "");
        }
        checks["cycle"] = observed.SequenceEqual(cycle.Select(t => t.Name));
        foreach (var preset in cycle)
        {
            NextPreset();
            if (preset == typeof(EditorLinks)) break;
        }
        var icons = new[] { Icon.Add, Icon.Edit, Icon.Delete, Icon.EllipsisHorizontal };
        var buttons = Buttons(CommandStack);
        checks["top"] = buttons.Length == icons.Length && buttons.Select((b, i) =>
            HasCaption(b, ((EditorLinks)i).ToString(), Position.Top, icons[i])).All(ok => ok);
        void Measure(object? sender, EventArgs args)
        {
            if (buttons.Any(b => b.Height <= 0 || b.Width <= 0)) return;
            checks["square"] = buttons.Length == 4 && buttons.All(b =>
                b.WidthTracksHeight && Math.Abs(b.Width - b.Height) < 0.5);
            checks["borderless"] = buttons.All(b => b.BackgroundColor?.Alpha == 0 && b.BorderWidth == 0);
            var sizes = buttons.Select(b => new { b.Text, b.Width, b.Height, b.CornerRadius, b.BorderWidth });
            File.WriteAllText(reportPath, System.Text.Json.JsonSerializer.Serialize(new { checks, observed, sizes }));
        }
        foreach (var button in buttons) button.SizeChanged += Measure;
        Measure(null, EventArgs.Empty);
    }
}
#endif
