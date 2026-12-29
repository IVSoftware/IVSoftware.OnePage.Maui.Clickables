using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable;
using System.Reflection;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using System;
using System.Collections.Generic;
using System.Text;
using IVSoftware.Portable.Disposable;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using System.Globalization;

namespace IVSoftware.OnePage.Maui.Clickables
{
    public partial class OPClickableStack : IOnePageClickableStack
    {
        Grid Grid
        {
            get
            {
                if (_grid is null)
                {
                    _grid = new Grid
                    {
                        VerticalOptions = LayoutOptions.Fill,
                        HorizontalOptions = LayoutOptions.Center,
                        MaximumWidthRequest = 500,
                    };
                    _grid.SetBinding(WidthRequestProperty, new Binding(nameof(Width), source: this));
                }
                return _grid;
            }
        }


        public static readonly BindableProperty StackConfigProperty =
            BindableProperty.Create(
                nameof(StackConfig),
                typeof(Type),
                typeof(OPClickableStack),
                propertyChanged: (bindable, oldValue, newValue) =>
                {
                    if (newValue is Type type && type.IsEnum)
                    {
                        ((OPClickableStack)bindable).Configure(type);
                    }
                });

        /// <summary>
        /// Configures the portable stack from an enum type supplied by XAML or code.
        /// </summary>
        public Type? StackConfig
        {
            get => PortableContext.StackConfig;
            internal set => SetValue(StackConfigProperty, value);
        }


        public static readonly BindableProperty OrientationProperty =
        BindableProperty.Create(
            nameof(Orientation),
            typeof(ClickableStackOrientation),
            typeof(OPClickableStack),
            defaultValue: ClickableStackOrientation.Horizontal,
            defaultBindingMode: BindingMode.TwoWay);


        public static readonly BindableProperty AutoRowHeightProperty = BindableProperty.Create(
            nameof(AutoRowHeight), typeof(double?), typeof(OPClickableStack), default(double?),
            defaultBindingMode: BindingMode.TwoWay,
            validateValue: (_, value) => value is null || value is double fraction &&
                !double.IsNaN(fraction) && !double.IsInfinity(fraction) && fraction > 0);

        /// <summary>
        /// Overrides each visible row's height with a viewport fraction; null restores native styling.
        /// </summary>
        /// <remarks>
        /// The height of each row when visible, regardless of the number of rows.
        /// This custom bindable property has no direct native XAML height counterpart;
        /// HeightRequest sizes the entire control. Use 0.07 for seven percent of the
        /// viewport, clamped to 48–72 DIPs per complete row including spacing.
        /// </remarks>
        public double? AutoRowHeight
        {
            get => PortableContext.AutoRowHeight;
            set => PortableContext.AutoRowHeight = value;
        }
        public ClickableStackOrientation Orientation { get => ((IOnePageClickableStack)PortableContext).Orientation; set => ((IOnePageClickableStack)PortableContext).Orientation = value; }

        Grid? _grid = null;

        /// <summary>
        /// Retains the decorative top rule without contributing another clickable row.
        /// </summary>
        private BoxView TopRule => _topRule ??= new BoxView
        {
            InputTransparent = true,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Start,
            StyleClass = new List<string> { "OPClickableStackTopRule" },
        };

        public Task Ready => ((IOnePageMappable)PortableContext).Ready;

        private BoxView? _topRule;

        public event EventHandler ConfigurationChanged
        {
            add
            {
                ((IOnePageConfigurable)PortableContext).ConfigurationChanged += value;
            }

            remove
            {
                ((IOnePageConfigurable)PortableContext).ConfigurationChanged -= value;
            }
        }

        public event ClickableEventHandler? DescendantClickableEvent
        {
            add
            {
                ((IOnePageClickableSink)PortableContext).DescendantClickableEvent += value;
            }

            remove
            {
                ((IOnePageClickableSink)PortableContext).DescendantClickableEvent -= value;
            }
        }

        public void Configure<T>() where T : struct, Enum => Configure(typeof(T));

        public void Configure(Type type)
        {
            var auth = PortableContext.PCIAuthorities[nameof(Configure)];
            using (auth.RequestAuthority(Provenance.Platform))
            {
                if (auth.Authority == Provenance.Platform)
                {
                    PortableContext.Configure(type);
                }
                // Only explicit configuration decides whether the stack has content.
                // Re-measuring a retained stack must preserve its owner's visibility.
                IsVisible = PortableContext.RowCount > 0;
                ConfigurePlatform(auth);
                if (auth.Authority == Provenance.Platform &&
                    auth.TryGetValue(nameof(StdProvenanceDictionaryValue.RaiseConfigurationChanged), out var callback) &&
                    callback is Action onConfigurationChanged)
                {
                    onConfigurationChanged();
                }
            }
        }

        /// <summary>
        /// Share the widest natural caption across visible side-glyph buttons in this vertical stack.
        /// </summary>
        protected override Size MeasureOverride(double widthConstraint, double heightConstraint)
        {
            if (_grid is not null && _portableContext is not null && Orientation == ClickableStackOrientation.Vertical)
            {
                // Measure the labels independently of the previous column width so the group can shrink.
                double widest = 0;
                foreach (var child in _grid.Children)
                {
                    if (child is OPButton { IsVisible: true, SideCaption: { } caption })
                    {
                        var size = ((IView)caption).Measure(double.PositiveInfinity, double.PositiveInfinity);
                        widest = Math.Max(widest, size.Width);
                    }
                }

                var width = widest > 0 ? new GridLength(Math.Ceiling(widest)) : GridLength.Auto;
                foreach (var child in _grid.Children)
                {
                    if (child is OPButton { SideCaption: not null, Presenter: { } presenter })
                        presenter.ColumnDefinitions[1].Width = width;
                }
            }
            return base.MeasureOverride(widthConstraint, heightConstraint);
        }

        /// <summary>
        /// Share horizontal space among visible commands while keeping each presenter in its button's cell.
        /// </summary>
        private sealed class CommandColumnWidth : IValueConverter
        {
            internal static readonly CommandColumnWidth Instance = new();

            public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
                value is true ? GridLength.Star : new GridLength(0);

            public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
                Binding.DoNothing;
        }

        private void ConfigurePlatform(AuthorityEpochProvider<Provenance> auth)
        {
            ReleaseAutoButtonSizing();
            Grid.Children.Clear();
            Grid.RowDefinitions.Clear();
            Grid.ColumnDefinitions.Clear();
            Grid.Padding = ContainerPadding;
            var rowCount = PortableContext.RowCount;
            var isVertical = Orientation == ClickableStackOrientation.Vertical;
            var config = PortableContext.StackConfig;
            var isLink = false;
            Button.ButtonContentLayout.ImagePosition? glyphPosition = null;
            if (config?.GetCustomAttribute<OnePageHButtonAppearanceAttribute>()?.Style is { } appearance)
            {
                isLink = appearance.HasFlag(OnePageHButtonAppearance.Link);
                if (appearance.HasFlag(OnePageHButtonAppearance.GlyphPlusText))
                {
                    glyphPosition = appearance.HasFlag(OnePageHButtonAppearance.GlyphOnRight)
                        ? Button.ButtonContentLayout.ImagePosition.Right
                        : Button.ButtonContentLayout.ImagePosition.Left;
                }
            }
            // Content direction is independent of the stack's row/column layout.
            var verticalContent = config?.GetCustomAttribute<OnePageVButtonAppearanceAttribute>();
            if (verticalContent is { Style: var style })
            {
                isLink = style.HasFlag(OnePageVButtonAppearance.Link);
                glyphPosition = !style.HasFlag(OnePageVButtonAppearance.GlyphPlusText)
                    ? null
                    : style.HasFlag(OnePageVButtonAppearance.GlyphOnBottom)
                        ? Button.ButtonContentLayout.ImagePosition.Bottom
                        : Button.ButtonContentLayout.ImagePosition.Top;
            }
            // Center the auto-sized command row within the stack's minimum height.
            // Keep the button and its presenter in the same coordinate space.
            Grid.VerticalOptions = !isVertical && verticalContent is not null && !RowHeight.HasValue
                ? LayoutOptions.Center
                : LayoutOptions.Fill;
            var topPadding = isVertical && rowCount > 0 ? VerticalTopPadding : 0;
            var contentRowOffset = topPadding > 0 ? 1 : 0;
            if (rowCount > 0)
            {
                var buttons = PortableContext.Buttons;
                if (contentRowOffset > 0)
                {
                    Grid.RowDefinitions.Add(new RowDefinition(new GridLength(topPadding)));
                }
                // Styled buttons size their rows in either orientation unless auto sizing owns the height.
                var rowHeight = GridLength.Auto;
                if (RowHeight.HasValue)
                {
                    rowHeight = GridLength.Star;
                }
                else if (buttons.Count == 0)
                {
                    // Blank rows have no button to measure; retain their styled reservation.
                    rowHeight = isVertical
                        ? new GridLength(Math.Max(0, MinimumHeightRequest))
                        : GridLength.Star;
                }
                for (var row = 0; row < rowCount; row++)
                {
                    Grid.RowDefinitions.Add(new RowDefinition(rowHeight));
                }
                // One content-sized button column with flexible gutters; the rule spans the surface.
                var columnCount = isVertical ? 3 : Math.Max(1, buttons.Count);
                for (var column = 0; column < columnCount; column++)
                {
                    var columnWidth = isVertical && column == 1 ? GridLength.Auto : GridLength.Star;
                    Grid.ColumnDefinitions.Add(new ColumnDefinition(columnWidth));
                }
                for (var index = 0; index < buttons.Count; index++)
                {
                    var peer = buttons[index];
                    var button = peer.PlatformContext as Button ?? new OPButton(peer);
                    if (!isVertical)
                    {
                        Grid.ColumnDefinitions[index].SetBinding(ColumnDefinition.WidthProperty,
                            Binding.Create(static (Button command) => command.IsVisible,
                                mode: BindingMode.OneWay, converter: CommandColumnWidth.Instance, source: button));
                    }
                    if (PortableContext.EffectiveButtonHeight is double height)
                    {
                        if (!isVertical && button is not OPButton)
                        {
                            button.WidthRequest = height;
                            _autoSizedButtonWidths.Add(button);
                        }
                        button.HeightRequest = height;
                        _autoSizedButtons.Add(button);
                    }
                    button.Margin = ButtonMargin;
                    var styleClasses = button.StyleClass?.ToList() ?? new List<string>();
                    styleClasses.Remove("OPStackCaption");
                    styleClasses.Remove("OPStackCaptionLink");
                    if (verticalContent is not null)
                    {
                        styleClasses.Remove("OPClickableStackButton");
                        styleClasses.Remove("OPHorizontalGlyph");
                        styleClasses.Remove("OPVerticalStackButton");
                        styleClasses.Remove("OPVerticalStackLink");
                        styleClasses.Add(isLink ? "OPStackCaptionLink" : "OPStackCaption");
                    }
                    else if (isVertical)
                    {
                        styleClasses.Remove("OPClickableStackButton");
                        styleClasses.Remove("OPHorizontalGlyph");
                        styleClasses.Remove("OPVerticalStackButton");
                        styleClasses.Remove("OPVerticalStackLink");
                        styleClasses.Add(isLink
                            ? "OPVerticalStackLink"
                            : "OPVerticalStackButton");
                    }
                    else
                    {
                        styleClasses.Remove("OPVerticalStackButton");
                        styleClasses.Remove("OPVerticalStackLink");
                        if (!styleClasses.Contains("OPClickableStackButton"))
                        {
                            styleClasses.Add("OPClickableStackButton");
                        }
                        if (button is OPButton && !styleClasses.Contains("OPHorizontalGlyph"))
                        {
                            styleClasses.Add("OPHorizontalGlyph");
                        }
                    }
                    styleClasses.Remove("OPCaptionLinkFeedback");
                    if (button is OPButton && isLink && glyphPosition is not null)
                        styleClasses.Add("OPCaptionLinkFeedback");
                    button.StyleClass = styleClasses;
                    SemanticProperties.SetDescription(button, peer.OnePageId.ToText());

                    button.Text = peer.OnePageId.ToString();
                    if (button is OPButton opButton)
                    {
                        opButton.ApplyStackPresentation(glyphPosition, verticalContent is not null);
                    }
                    var buttonColumn = isVertical ? 1 : index;
                    var buttonRow = (isVertical ? index : 0) + contentRowOffset;
                    Grid.Add(button, buttonColumn, buttonRow);
                    if (button is OPButton { Presenter: { } presenter })
                        Grid.Add(presenter, buttonColumn, buttonRow);
                }
                if (isVertical)
                {
                    Grid.AddWithSpan(TopRule, row: 0, column: 0, rowSpan: 1, columnSpan: columnCount);
                }
            }
            if (PortableContext.StackHeight is double stackHeight)
            {
                HeightRequest = stackHeight + topPadding;
                _hasRowHeightRequest = true;
            }
            else if (_hasRowHeightRequest)
            {
                ClearValue(HeightRequestProperty);
                _hasRowHeightRequest = false;
            }
            if (auth.Authority is Provenance.Platform)
            {
                if (auth.TryGetValue(nameof(StdProvenanceDictionaryValue.RaiseConfigurationChanged), out var inpc))
                {
                    (inpc as Action)?.Invoke();
                }
            }
        }

        public void SinkClickableEvent(IOnePageClickable sender, ClickableEventArgs e)
        {
            ((IOnePageClickableSink)PortableContext).SinkClickableEvent(sender, e);
        }

        public void Configure(Enum preset)
        {
            ((IOnePageConfigurable)PortableContext).Configure(preset);
        }
    }
}
