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
        _symbol.FontSize = WidthTracksHeight ? 17 : 22;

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

        // Keep side glyphs aligned across buttons with different caption lengths.
        var side = column != 1;
        grid.HorizontalOptions = side ? LayoutOptions.Fill : LayoutOptions.Center;
        grid.ColumnDefinitions[0].Width = side ? new GridLength(column == 0 ? 44 : 12) : GridLength.Auto;
        grid.ColumnDefinitions[1].Width = side ? GridLength.Star : GridLength.Auto;
        grid.ColumnDefinitions[2].Width = side ? new GridLength(column == 2 ? 44 : 12) : GridLength.Auto;
    }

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
