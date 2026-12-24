#if DEBUG
using IVSoftware.OnePage.Maui.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Demo.ClickableStack;
using IVSoftware.Portable;
using Icon = IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageIcons;
using DemoRight = IVSoftware.OnePage.Portable.Interface.Clickables.Staged.ApplyCancelGOR;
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

        static int Row(View view) => (int)view.GetValue(Grid.RowProperty);
        static int Column(View view) => (int)view.GetValue(Grid.ColumnProperty);

        static bool HasCaption(OPButton button, string caption, Position position, Icon icon)
        {
            if (button.Parent is not Grid host || !string.IsNullOrEmpty(button.Text) ||
                button.ImageSource is not null || SemanticProperties.GetDescription(button) != caption)
                return false;

            var presenter = host.Children.OfType<Grid>().SingleOrDefault(grid =>
                Row(grid) == Row(button) && Column(grid) == Column(button));
            if (presenter is not { InputTransparent: true, CascadeInputTransparent: true } ||
                AutomationProperties.GetExcludedWithChildren(presenter) != true)
                return false;

            var labels = presenter.Children.OfType<Label>().Where(label => label.InputTransparent).ToArray();
            var glyph = labels.SingleOrDefault(label => label.Text == icon.ToGlyph());
            var text = labels.SingleOrDefault(label => label.Text == caption);
            if (labels.Length != 2 || glyph is null || text is null ||
                presenter.RowDefinitions.Count != 3 || presenter.ColumnDefinitions.Count != 3 ||
                Row(text) != 1 || Column(text) != 1) return false;

            return (Column(glyph) - Column(text), Row(glyph) - Row(text)) == (position switch
            {
                Position.Top => (0, -1),
                Position.Bottom => (0, 1),
                Position.Left => (-1, 0),
                Position.Right => (1, 0),
                _ => (0, 0)
            });
        }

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
        if (Environment.GetEnvironmentVariable("ONEPAGE_VERIFY_GOB") == "1")
        {
            NextPreset();
            buttons = Buttons(CommandStack);
            checks["bottomRow"] = buttons.Length == icons.Length && buttons.Select((b, i) =>
                HasCaption(b, ((EditorLinksBottom)i).ToString(), Position.Bottom, icons[i])).All(ok => ok);
        }
        var link = buttons[0];
        var normal = link.TextColor;
        bool CheckState(string state) =>
            VisualStateManager.GoToState(link, state) && !Equals(normal, link.TextColor) &&
            ((Grid)link.Parent).Children.OfType<Grid>().Where(grid => Column(grid) == Column(link))
                .SelectMany(grid => grid.Children.OfType<Label>())
                .Count(label => Equals(label.TextColor, link.TextColor)) == 2;

        checks["hover"] = CheckState("PointerOver");
        checks["pressed"] = CheckState("Pressed");
        checks["normal"] = VisualStateManager.GoToState(link, "Normal") && Equals(normal, link.TextColor);

        var verifyRight = Environment.GetEnvironmentVariable("ONEPAGE_VERIFY_GOR") == "1";
        if (verifyRight)
        {
            var modal = DemoStack.PortableContext.Buttons.Single(b => Equals(b.OnePageId, DemoStackConfig.ModalStack));
            for (var i = 0; i < 12 && ModalStack.PortableContext.StackConfig != typeof(DemoRight); i++)
            {
                modal.PerformClickableEvent(modal, new ClickableEventArgs(modal, ClickableEventType.Pressed));
                modal.PerformClickableEvent(modal, new ClickableEventArgs(modal, ClickableEventType.Released));
            }
        }

        var rightGlyphs = Buttons(ModalStack).Select(b => (Grid)b.Parent).Distinct()
            .SelectMany(host => host.Children.OfType<Grid>())
            .SelectMany(grid => grid.Children.OfType<Label>())
            .Where(label => Column(label) == 2).ToArray();

        void Measure(object? sender, EventArgs args)
        {
            if (buttons.Any(b => b.Height <= 0 || b.Width <= 0)) return;
            if (verifyRight)
            {
                var centers = rightGlyphs.Select(label => ((Grid)label.Parent).X + label.X + label.Width / 2).ToArray();
                checks["rightAligned"] = ModalStack.PortableContext.StackConfig == typeof(DemoRight) &&
                    centers.Length == 2 && rightGlyphs.All(label => label.Width > 0) &&
                    Math.Abs(centers[0] - centers[1]) < 0.5;
            }
            checks["square"] = buttons.Length == 4 && buttons.All(b =>
                b.WidthTracksHeight && Math.Abs(b.Width - b.Height) < 0.5);
            checks["borderless"] = buttons.All(b => b.BackgroundColor?.Alpha == 0 && b.BorderWidth == 0);
            var sizes = buttons.Select(b => new { Text = SemanticProperties.GetDescription(b), b.Width, b.Height, b.CornerRadius, b.BorderWidth });
            File.WriteAllText(reportPath, System.Text.Json.JsonSerializer.Serialize(new { checks, observed, sizes }));
        }
        foreach (var button in buttons) button.SizeChanged += Measure;
        foreach (var glyph in rightGlyphs) glyph.SizeChanged += Measure;
        Measure(null, EventArgs.Empty);
    }
}
#endif
