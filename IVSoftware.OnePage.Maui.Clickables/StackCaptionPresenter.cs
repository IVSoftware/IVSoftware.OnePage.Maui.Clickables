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
        HorizontalOptions = LayoutOptions.Center;
        VerticalOptions = LayoutOptions.Center;
        RowSpacing = 0;
        ColumnSpacing = 12;
        SetBinding(IsVisibleProperty, new Binding(nameof(owner.IsVisible), source: owner));
        SetBinding(OpacityProperty, new Binding(nameof(owner.Opacity), source: owner));
        SetBinding(MarginProperty, new Binding(nameof(owner.Margin), source: owner));

        _glyph = CreateLabel(owner);
        _caption = CreateLabel(owner);
        _caption.SetBinding(Label.FontFamilyProperty, new Binding(nameof(owner.FontFamily), source: owner));
        _caption.SetBinding(Label.FontSizeProperty, new Binding(nameof(owner.FontSize), source: owner));
        _caption.SetBinding(Label.FontAttributesProperty, new Binding(nameof(owner.FontAttributes), source: owner));
        if (position is GlyphPosition.Top or GlyphPosition.Bottom)
        {
            RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var glyphRow = position == GlyphPosition.Top ? 0 : 1;
            this.Add(_glyph, 0, glyphRow);
            this.Add(_caption, 0, 1 - glyphRow);
        }
        else
        {
            ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            var glyphColumn = position == GlyphPosition.Left ? 0 : 1;
            this.Add(_glyph, glyphColumn, 0);
            this.Add(_caption, 1 - glyphColumn, 0);
        }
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
