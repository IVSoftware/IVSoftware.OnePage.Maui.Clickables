using GlyphPosition = Microsoft.Maui.Controls.Button.ButtonContentLayout.ImagePosition;

namespace IVSoftware.OnePage.Maui.Clickables;

public partial class OPButton
{
    private Grid? _presenter;
    private Label _caption = null!;
    private Label _symbol = null!;
    private GlyphPosition _position;

    /// <summary>
    /// Place the returned grid over this button in the same cell, with or without a caption.
    /// </summary>
    /// <remarks>
    /// Reuses the same grid when the presentation changes. The button owns input and accessibility.
    /// </remarks>
    public Grid PresentContent(string? caption, GlyphPosition position = GlyphPosition.Left)
    {
        _presenter ??= CreatePresenter();
        _position = position;
        _menuCaption = caption ?? string.Empty;
        Text = string.Empty;
        ImageSource = null;
        UpdateMenuGlyph();
        return _presenter;
    }

    /// <summary>
    /// Release a detached overlay before returning to native button content.
    /// </summary>
    protected void ReleasePresenter()
    {
        _presenter = null;
        _caption = _symbol = null!;
        _menuCaption = null;
    }

    /// <summary>
    /// Supplies the glyph size for the captioned layout.
    /// </summary>
    protected virtual double PresenterGlyphSize => WidthTracksHeight ? 17 : 22;

    private Grid CreatePresenter()
    {
        var grid = new Grid
        {
            InputTransparent = true,
            CascadeInputTransparent = true,
            VerticalOptions = LayoutOptions.Center,
            RowSpacing = 0,
            ColumnSpacing = 0
        };
        AutomationProperties.SetExcludedWithChildren(grid, true);
        grid.SetBinding(IsVisibleProperty, new Binding(nameof(IsVisible), source: this));
        grid.SetBinding(OpacityProperty, new Binding(nameof(Opacity), source: this));
        grid.SetBinding(MarginProperty, new Binding(nameof(Margin), source: this));
        for (int i = 0; i < 3; i++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        }

        _caption = CreatePresenterLabel();
        _caption.SetBinding(Label.FontFamilyProperty, new Binding(nameof(FontFamily), source: this));
        _caption.SetBinding(Label.FontSizeProperty, new Binding(nameof(FontSize), source: this));
        _caption.SetBinding(Label.FontAttributesProperty, new Binding(nameof(FontAttributes), source: this));
        _symbol = CreatePresenterLabel();
        grid.Add(_caption, 1, 1);
        grid.Add(_symbol, 1, 1);
        return grid;
    }

    private void UpdatePresenter(Grid grid, string? family, string? glyph)
    {
        _caption.Text = _menuCaption;
        _caption.IsVisible = !string.IsNullOrEmpty(_menuCaption);
        _symbol.Text = glyph;
        _symbol.IsVisible = !string.IsNullOrEmpty(glyph);
        _symbol.FontFamily = family ?? FontFamily;
        _symbol.FontSize = PresenterGlyphSize;

        var (column, row) = _caption.IsVisible && _symbol.IsVisible
            ? _position switch
            {
                GlyphPosition.Left => (0, 1),
                GlyphPosition.Right => (2, 1),
                GlyphPosition.Top => (1, 0),
                GlyphPosition.Bottom => (1, 2),
                _ => (1, 1)
            }
            : (1, 1);
        Grid.SetColumn(_symbol, column);
        Grid.SetRow(_symbol, row);

        // Center the whole group. Only the caption inside a side layout aligns to the leading edge.
        grid.HorizontalOptions = LayoutOptions.Center;
        _caption.HorizontalTextAlignment = column == 1 ? TextAlignment.Center : TextAlignment.Start;
        _caption.TranslationY = column == 1 ? 0 : -2;
        _symbol.WidthRequest = column == 1 ? -1 : 24;
        _symbol.Margin = column switch
        {
            0 => new Thickness(0, 0, 10, 0),
            2 => new Thickness(10, 0, 0, 0),
            _ => Thickness.Zero
        };
        if (column == 1)
            grid.ColumnDefinitions[1].Width = GridLength.Auto;
    }

    internal Label? SideCaption =>
        _presenter is not null && Grid.GetColumn(_symbol) != 1 ? _caption : null;

    private Label CreatePresenterLabel()
    {
        var label = new Label
        {
            InputTransparent = true,
            HorizontalTextAlignment = TextAlignment.Center,
            VerticalTextAlignment = TextAlignment.Center,
            MaxLines = 1,
            LineBreakMode = LineBreakMode.NoWrap
        };
        label.SetBinding(Label.TextColorProperty, new Binding(nameof(TextColor), source: this));
        label.SetBinding(Label.FontAutoScalingEnabledProperty, new Binding(nameof(FontAutoScalingEnabled), source: this));
        return label;
    }
}
