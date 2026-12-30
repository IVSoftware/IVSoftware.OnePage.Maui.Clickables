using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Platform;
using System.ComponentModel;

namespace IVSoftware.OnePage.Maui.Clickables
{
    /// <summary>
    /// Presents a parent entry while its source-owned native button retains the complete hit surface.
    /// </summary>
    [Microsoft.Maui.Controls.Internals.Preserve(AllMembers = true)]
    public sealed class MenuItemWithChildrenCard : MenuItemCard, IOnePageMenuItemWithChildren { }

    /// <summary>
    /// Standard drawer card. The original button retains input, commands and accessibility.
    /// </summary>
    public class MenuItemCard : MenuDrawerItemView
    {
        private const double ChevronWidth = 16;
        private const double ChevronSpacing = 16;
        private readonly Grid _surface = new();
        private readonly Grid _header = new()
        {
            AutomationId = "MenuDrawer.ParentHeader",
            ColumnSpacing = 0,
            RowSpacing = 4,
            ColumnDefinitions = { new ColumnDefinition(), new ColumnDefinition(), new ColumnDefinition() },
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto) },
            InputTransparent = true,
            CascadeInputTransparent = true,
        };
        private readonly Image _glyph = new()
        {
            AutomationId = "MenuDrawer.ParentGlyph",
            Aspect = Aspect.AspectFit,
            VerticalOptions = LayoutOptions.Center,
            InputTransparent = true,
        };
        private readonly Label _title = new() { FontSize = 18, FontAttributes = FontAttributes.None, LineBreakMode = LineBreakMode.NoWrap };
        private readonly Label _chevron = new()
        {
            AutomationId = "MenuDrawer.ParentChevron",
            FontSize = 14,
            WidthRequest = ChevronWidth,
            VerticalOptions = LayoutOptions.Center,
            HorizontalTextAlignment = TextAlignment.Center,
        };
        private readonly Label _captionMeasure = new() { LineBreakMode = LineBreakMode.NoWrap };
        private readonly BoxView _underscore = new()
        {
            AutomationId = "MenuDrawer.ParentRule",
            HeightRequest = 1,
            Opacity = 0.6,
        };
        private readonly VerticalStackLayout _decoration;
        private Button? _button;
        private ImageSource? _glyphImage;
        private string _sourceCaption = string.Empty;
        private bool _projectingGlyph;

        private readonly Border _border;
        private readonly bool _hasChildren;
        private bool? _highlighted;
        internal OnePageMenuItemStyle? MenuItemStyle { get; set; }

        public MenuItemCard()
        {
            _hasChildren = this is IOnePageMenuItemWithChildren;
            AutomationId = _hasChildren ? "MenuDrawer.ParentCard" : "MenuDrawer.ItemCard";
            _chevron.IsVisible = _underscore.IsVisible = _hasChildren;
            if (!_hasChildren) _header.RowSpacing = 0;
            _title.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#173F49"), Color.FromArgb("#E5F3F3"));
            _chevron.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#173F49"), Color.FromArgb("#E5F3F3"));
            _underscore.SetAppThemeColor(BoxView.ColorProperty, Color.FromArgb("#527A80"), Color.FromArgb("#94B6BB"));
            _header.Add(_glyph);
            _header.Add(_title);
            _header.Add(_chevron);
            _header.AddWithSpan(_underscore, row: 1, column: 0, columnSpan: 3);
            _title.HandlerChanged += (_, _) => UpdateSiblingGeometry();
            _title.Loaded += (_, _) => UpdateSiblingGeometry();
            _title.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(Label.FontSize) or nameof(Label.FontFamily)
                    or nameof(Label.FontAttributes) or nameof(Label.CharacterSpacing)
                    or nameof(Label.FontAutoScalingEnabled))
                    UpdateSiblingGeometry();
            };
            _decoration = new VerticalStackLayout
            {
                Padding = new Thickness(16, 0),
                VerticalOptions = LayoutOptions.Center,
                Spacing = 5,
                InputTransparent = true,
                CascadeInputTransparent = true,
                Children = { _header },
            };
            _border = new Border
            {
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 12 },
                Content = _surface,
            };
            SetHighlighted(false);
            Content = _border;
            _surface.Add(_decoration);
        }

        internal void SetHighlighted(bool highlighted)
        {
            if (_highlighted == highlighted) return;
            _highlighted = highlighted;
            _border.SetAppThemeColor(BackgroundColorProperty,
                Color.FromArgb(highlighted ? "#CDEAFF" : "#EEF5F5"),
                Color.FromArgb(highlighted ? "#225C79" : "#10343E"));
        }

        protected override void OnItemContextChanged(MenuDrawerItemContext context)
        {
            if (!ReferenceEquals(_button, context.Button))
            {
                if (_button is not null)
                {
                    _button.PropertyChanged -= OnButtonPropertyChanged;
                    if (_button is OPButton previous) previous.SetMenuCaption(_sourceCaption);
                    else
                    {
                        _button.Text = _sourceCaption;
                        _button.ImageSource = _glyphImage;
                    }
                    _surface.Children.Remove(_button);
                }
                _button = context.Button;
                _glyphImage = _button.ImageSource;
                _button.PropertyChanged += OnButtonPropertyChanged;
                _surface.Children.Insert(0, _button);
            }

            _sourceCaption = context.Title;
            HeightRequest = context.Button.HeightRequest;
            _button.BackgroundColor = Colors.Transparent;
            _button.BorderWidth = 0;
            _button.CornerRadius = 12;
            _button.HorizontalOptions = LayoutOptions.Fill;
            _button.VerticalOptions = LayoutOptions.Fill;
            SemanticProperties.SetDescription(_button, context.Title);
            _title.Text = context.Title;
            var right = context.Edge == MenuDrawerEdge.Right;
            var left = context.Edge == MenuDrawerEdge.Left;
            _title.HorizontalTextAlignment = right ? TextAlignment.End : left ? TextAlignment.Start : TextAlignment.Center;
            _title.HorizontalOptions = right ? LayoutOptions.End : left ? LayoutOptions.Start : LayoutOptions.Center;
            _header.HorizontalOptions = right ? LayoutOptions.End : left ? LayoutOptions.Start : LayoutOptions.Center;
            _glyph.HorizontalOptions = right ? LayoutOptions.End : LayoutOptions.Start;
            _chevron.HorizontalOptions = right ? LayoutOptions.Start : LayoutOptions.End;
            _chevron.IsVisible = _hasChildren || MenuItemStyle.HasValue;
            _chevron.Text = MenuItemStyle == OnePageMenuItemStyle.Ellipsis ? "…"
                : right ? "<" : left ? ">" : context.Edge == MenuDrawerEdge.Top ? "⌄" : "⌃";
            Grid.SetColumn(_glyph, right ? 2 : 0);
            Grid.SetColumn(_title, 1);
            Grid.SetColumn(_chevron, right ? 0 : 2);
            PresentGlyph(refreshSource: true);
        }

        private void OnButtonPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (_projectingGlyph || _button is null) return;
            if (e.PropertyName == nameof(Button.ImageSource))
            {
                _glyphImage = _button.ImageSource;
                PresentGlyph(refreshSource: false);
            }
            else if (e.PropertyName == nameof(IOnePageButton.Glyph))
                PresentGlyph(refreshSource: true);
        }

        /// <summary>
        /// Reuses the button's existing glyph projection in the header without duplicating its native image.
        /// </summary>
        private void PresentGlyph(bool refreshSource)
        {
            if (_button is null || _projectingGlyph) return;
            _projectingGlyph = true;
            try
            {
                if (refreshSource && _button is OPButton source)
                {
                    source.SetMenuCaption(_sourceCaption);
                    _glyphImage = source.ImageSource;
                }
                _glyph.Source = _glyphImage;
                _button.ImageSource = null;
                _button.Text = string.Empty;
            }
            finally { _projectingGlyph = false; }
            UpdateSiblingGeometry();
        }

        /// <summary>
        /// Derives shared caption geometry from the authoritative XML siblings and current native typography.
        /// </summary>
        private void UpdateSiblingGeometry()
        {
            if (ItemContext is not { } context) return;

            // Reserve decoration slots before handlers or native font measurements exist.
            var glyphSize = (_glyphImage as FontImageSource)?.Size ?? (_glyphImage is null ? 0 : 22);
            _glyph.IsVisible = _glyphImage is not null;
            _glyph.WidthRequest = _glyph.HeightRequest = glyphSize;
            var glyphSlot = glyphSize > 0 ? glyphSize + (_button?.ContentLayout.Spacing ?? 12) : 0;
            var chevronSlot = _chevron.IsVisible ? ChevronWidth + ChevronSpacing : 0;
            var right = context.Edge == MenuDrawerEdge.Right;
            _header.ColumnDefinitions[0].Width = new GridLength(right ? chevronSlot : glyphSlot);
            _header.ColumnDefinitions[2].Width = new GridLength(right ? glyphSlot : chevronSlot);
            _header.ColumnDefinitions[1].Width = GridLength.Auto;
            _header.WidthRequest = -1;
            if (_title.Handler?.MauiContext is not { } mauiContext) return;

            _captionMeasure.FontSize = _title.FontSize;
            _captionMeasure.FontFamily = _title.FontFamily;
            _captionMeasure.FontAttributes = _title.FontAttributes;
            _captionMeasure.CharacterSpacing = _title.CharacterSpacing;
            _captionMeasure.FontAutoScalingEnabled = _title.FontAutoScalingEnabled;
            if (_captionMeasure.Handler is null) _captionMeasure.ToHandler(mauiContext);
#if ANDROID
            // The retained measuring label is detached, so no parent assigns its native layout parameters.
            if (_captionMeasure.Handler?.PlatformView is Android.Widget.TextView native && native.LayoutParameters is null)
                native.LayoutParameters = new Android.Views.ViewGroup.LayoutParams(
                    Android.Views.ViewGroup.LayoutParams.WrapContent, Android.Views.ViewGroup.LayoutParams.WrapContent);
#endif

            var captions = context.Item.XOP.Parent?.Elements(context.Item.XOP.Name)
                .Select(sibling => sibling.ToOPID()).OfType<Enum>()
                .Select(OPMenuDrawerImpl.GetItemText) ?? Enumerable.Empty<string>();
            var width = 0d;
            foreach (var caption in captions.DefaultIfEmpty(context.Title))
            {
                _captionMeasure.Text = caption;
                width = Math.Max(width, ((Microsoft.Maui.IView)_captionMeasure)
                    .Measure(double.PositiveInfinity, double.PositiveInfinity).Width);
            }
            var captionWidth = Math.Ceiling(width);
            if (!double.IsFinite(captionWidth) || captionWidth <= 0) return;
            _header.ColumnDefinitions[1].Width = new GridLength(captionWidth);
            _header.WidthRequest = glyphSlot + captionWidth + chevronSlot;
        }
    }
}
