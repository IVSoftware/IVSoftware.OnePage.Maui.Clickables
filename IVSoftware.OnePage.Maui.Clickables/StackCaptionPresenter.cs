using GlyphPosition = Microsoft.Maui.Controls.Button.ButtonContentLayout.ImagePosition;

namespace IVSoftware.OnePage.Maui.Clickables;

/// <summary>
/// Draws a glyph and caption over the button that owns input and visual state.
/// </summary>
internal sealed class StackCaptionPresenter : Grid
{
    private readonly Label _glyph;
    private readonly Label _caption;

    internal StackCaptionPresenter(OPButton owner, GlyphPosition position)
    {
        InputTransparent = true;
        CascadeInputTransparent = true;
        AutomationProperties.SetExcludedWithChildren(this, true);
        Position = position;
        var side = position is GlyphPosition.Left or GlyphPosition.Right;
        HorizontalOptions = side ? LayoutOptions.Fill : LayoutOptions.Center;
        VerticalOptions = LayoutOptions.Center;
        RowSpacing = 0;
        ColumnSpacing = 0;
        SetBinding(IsVisibleProperty, new Binding(nameof(owner.IsVisible), source: owner));
        SetBinding(OpacityProperty, new Binding(nameof(owner.Opacity), source: owner));
        SetBinding(MarginProperty, new Binding(nameof(owner.Margin), source: owner));

        _glyph = CreateLabel(owner);
        _caption = CreateLabel(owner);
        _caption.SetBinding(Label.FontFamilyProperty, new Binding(nameof(owner.FontFamily), source: owner));
        _caption.SetBinding(Label.FontSizeProperty, new Binding(nameof(owner.FontSize), source: owner));
        _caption.SetBinding(Label.FontAttributesProperty, new Binding(nameof(owner.FontAttributes), source: owner));
        // Side presentations fill the common button column. Reserve the same icon slot
        // for every row so neither caption length nor glyph advance shifts its center.
        var inset = new GridLength(side ? 12 : 0);
        var slot = new GridLength(44);
        ColumnDefinitions.Add(new ColumnDefinition(position == GlyphPosition.Left ? slot : inset));
        ColumnDefinitions.Add(new ColumnDefinition(side ? GridLength.Star : GridLength.Auto));
        ColumnDefinitions.Add(new ColumnDefinition(position == GlyphPosition.Right ? slot : inset));
        RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        RowDefinitions.Add(new RowDefinition(GridLength.Auto));

        this.Add(_caption, 1, 1);
        var (column, row) = position switch
        {
            GlyphPosition.Left => (0, 1),
            GlyphPosition.Right => (2, 1),
            GlyphPosition.Top => (1, 0),
            GlyphPosition.Bottom => (1, 2),
            _ => throw new ArgumentOutOfRangeException(nameof(position))
        };
        this.Add(_glyph, column, row);
    }

    private static Label CreateLabel(OPButton owner)
    {
        var label = new Label
        {
            InputTransparent = true,
            HorizontalTextAlignment = TextAlignment.Center,
            VerticalTextAlignment = TextAlignment.Center,
            MaxLines = 1,
            LineBreakMode = LineBreakMode.NoWrap
        };
        label.SetBinding(Label.TextColorProperty, new Binding(nameof(owner.TextColor), source: owner));
        label.SetBinding(Label.FontAutoScalingEnabledProperty, new Binding(nameof(owner.FontAutoScalingEnabled), source: owner));
        return label;
    }

    internal GlyphPosition Position { get; }
    internal string Caption { set => _caption.Text = value; }

    internal void SetGlyph(string? family, string? symbol, double size)
    {
        _glyph.FontFamily = family;
        _glyph.FontSize = size;
        _glyph.Text = symbol;
        _glyph.IsVisible = !string.IsNullOrEmpty(symbol);
    }
}
