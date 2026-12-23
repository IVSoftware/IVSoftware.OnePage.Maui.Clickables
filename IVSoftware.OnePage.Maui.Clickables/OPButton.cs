using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Maui.Mappable;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System.Reflection;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.Portable;
using System.Windows.Input;

namespace IVSoftware.OnePage.Maui.Clickables
{
    /// <summary>
    /// Presents the portable button peer through the native MAUI button.
    /// </summary>
    public partial class OPButton 
        : IOnePageButton
        , IOnePageButtonTEA
    {
        public new event EventHandler? Clicked
        {
            add => PortableContext.Clicked += value;
            remove => PortableContext.Clicked -= value;
        }

        public new event EventHandler? Pressed
        {
            add => PortableContext.Pressed += value;
            remove => PortableContext.Pressed -= value;
        }

        public new event EventHandler? Released
        {
            add => PortableContext.Released += value;
            remove => PortableContext.Released -= value;
        }

        public event EventHandler<ClickableEventArgs>? LongPressed
        {
            add => PortableContext.LongPressed += value;
            remove => PortableContext.LongPressed -= value;
        }

        public TimeSpan LongPressDelay { get => PortableContext.LongPressDelay; set => PortableContext.LongPressDelay = value; }
        public bool WidthTracksHeight
        { 
            get => PortableContext.WidthTracksHeight;
            set => PortableContext.WidthTracksHeight = value;
        }

        public bool IsLongPress => PortableContext.IsLongPress;

        public static readonly BindableProperty GlyphProperty =
        BindableProperty.Create(
            nameof(Glyph),
            typeof(Enum),
            typeof(OPButton));

        public Enum? Glyph
        {
            get => PortableContext.Glyph;
            set => PortableContext.Glyph = value;
        }

        public static readonly BindableProperty IsOnePageClickableSourceProperty =
            BindableProperty.Create(
                nameof(IsOnePageClickableSource),
                typeof(bool),
                typeof(OPButton),
                defaultValue: true,
                propertyChanged: static (bindable, _, newValue) =>
                {
                    ((OPButton)bindable).IsOnePageClickableSource = (bool)newValue;

                    if (Equals(bindable.GetValue(IsOnePageClickableSourceProperty), newValue))
                    {
                        // Expecting this relationship is invariant.
                    }
                    else
                    {
#if DEBUG
                        throw new Exception("Expecting invariant.");
#endif
                    }
                });
        public bool IsOnePageClickableSource
        {
            get => PortableContext.IsOnePageClickableSource;
            set => PortableContext.IsOnePageClickableSource = value;
        }

        public static readonly BindableProperty PressedCommandProperty =
            BindableProperty.Create(nameof(PressedCommand), typeof(ICommand), typeof(OPButton));

        public static readonly BindableProperty LongPressedCommandProperty =
            BindableProperty.Create(nameof(LongPressedCommand), typeof(ICommand), typeof(OPButton));

        public static readonly BindableProperty ReleasedCommandProperty =
            BindableProperty.Create(nameof(ReleasedCommand), typeof(ICommand), typeof(OPButton));

        /// <summary>
        /// Handles a press using the inherited CommandParameter.
        /// </summary>
        public ICommand? PressedCommand
        {
            get => (ICommand?)GetValue(PressedCommandProperty);
            set => SetValue(PressedCommandProperty, value);
        }

        /// <summary>
        /// Handles a completed long press using the inherited CommandParameter.
        /// </summary>
        public ICommand? LongPressedCommand
        {
            get => (ICommand?)GetValue(LongPressedCommandProperty);
            set => SetValue(LongPressedCommandProperty, value);
        }

        /// <summary>
        /// Handles a release using the inherited CommandParameter.
        /// </summary>
        public ICommand? ReleasedCommand
        {
            get => (ICommand?)GetValue(ReleasedCommandProperty);
            set => SetValue(ReleasedCommandProperty, value);
        }

        public IOnePagePCIAuthorityDictionary PCIAuthorities => ((IOnePageClickable)PortableContext).PCIAuthorities;

        public static readonly BindableProperty GlyphAutoPaddingProperty =
            BindableProperty.Create(
                nameof(GlyphAutoPadding),
                typeof(double?),
                typeof(OPButton),
                defaultValue: null,
                defaultBindingMode: BindingMode.TwoWay);

        /// <summary>
        /// Fraction of the square available to the glyph. Null leaves font sizing to the style.
        /// </summary>
        public double? GlyphAutoPadding
        {
            get => PortableContext.GlyphAutoPadding;
            set => PortableContext.GlyphAutoPadding = value;
        }

        public Task Ready => PortableContext.Ready;

        private void InitializeComponent()
        {
            ClickableStyles.EnsureDefaults();
            SetDynamicResource(StyleProperty, ClickableStyles.ButtonStyleKey);

            base.Pressed += (sender, nativeArgs) =>
            {
                var e = new ClickableEventArgs(sender, nativeArgs, ClickableEventType.Pressed);
                PerformClickableEvent(this, e);
                if (!e.Handled)
                {
                    ExecutePressedCommand(sender, e);
                }
            };

            base.Clicked += (sender, nativeArgs) =>
            {
                var e = new ClickableEventArgs(nativeArgs, ClickableEventType.Clicked);
                PerformClickableEvent(this, e);
                if (!e.Handled)
                {
                    ExecuteClickedCommand(sender, e);
                }
            };

            base.Released += (sender, nativeArgs) =>
            {
                var e = new ClickableEventArgs(nativeArgs, ClickableEventType.Released);
                PerformClickableEvent(this, e);
                if (!e.Handled)
                {
                    ExecuteReleasedCommand(sender, e);
                }
            };

            // The portable peer has already routed the long press.
            this.LongPressed += (sender, e) =>
            {
                ExecuteLongPressedCommand(this, e);
            };
        }

        private void ExecutePressedCommand(object? sender, EventArgs e) => ExecuteCommand(PressedCommand);

        private void ExecuteLongPressedCommand(object? sender, EventArgs e) => ExecuteCommand(LongPressedCommand);

        private void ExecuteReleasedCommand(object? sender, EventArgs e) => ExecuteCommand(ReleasedCommand);

        /// <summary>
        /// Special handling for MAUI built-in bindable Command. 
        /// </summary>
        /// <remarks>
        /// Ensured that walking the IOnePageClickableSink objects gives them first right of refusal on click.
        /// </remarks>
        private void ExecuteClickedCommand(object? sender, ClickableEventArgs e)
        {
            if (Command is IOPCommand command)
            {
                ExecuteCommand(command.WrappedCommand);
            }
        }

        protected virtual void OnGlyphChanged(EventArgs e)
        {
            OnWidthTracksHeight(e);
        }

        protected virtual void OnWidthTracksHeight(EventArgs e)
        {
            if (WidthTracksHeight)
            {
                _normalValues ??= new NormalButtonValues(this);
                WidthRequest = Height;
                if (_verticalContent)
                {
                    UpdateMenuGlyph();
                    return;
                }
                if (_menuCaption is not null) ImageSource = null;
                var hasGlyph = TryResolveGlyph(out var fontName, out var glyph);
                if (hasGlyph)
                {
                    FontFamily = fontName ?? _normalValues.FontFamily;
                    Text = glyph;
                }
                UpdateGlyphPadding(hasGlyph);
            }
            else
            {
                UpdateGlyphPadding(false);
                _normalValues?.Restore(this);
                if (StackPresenter is not null) Text = string.Empty;
                _normalValues = null;
                UpdateMenuGlyph();
            }
        }

        /// <summary>
        /// Reserve a symmetric inset for square glyphs unless the caller supplies padding.
        /// </summary>
        private void UpdateGlyphPadding(bool hasGlyph)
        {
            if (_autoPadding is { } previous && !Padding.Equals(previous))
                _autoPadding = null;

            if (!hasGlyph || GlyphAutoPadding is not double fraction || !double.IsFinite(Height) || Height <= 0)
            {
                if (_autoPadding is not null)
                {
                    _autoPadding = null;
                    ClearValue(PaddingProperty);
                }
                if (_autoFontSize is double fitted)
                {
                    _autoFontSize = null;
                    if (FontSize.Equals(fitted))
                        ClearValue(FontSizeProperty);
                }
                return;
            }

            if (_autoPadding is not null || Padding.Equals(Thickness.Zero))
            {
                var inset = new Thickness(Height * (1.0 - fraction) / 2.0);
                if (!Padding.Equals(inset))
                {
                    _autoPadding = inset;
                    Padding = inset;
                }
            }

            var before = FontSize;
            if (this.TryAutoSizeFont() && !FontSize.Equals(before))
            {
                _autoFontSize = FontSize;
            }
        }
        private Thickness? _autoPadding;
        private double? _autoFontSize;

        /// <summary>
        /// Apply the stack's presentation after it supplies the full caption.
        /// </summary>
        /// <remarks>
        /// Captioned buttons release the default glyph style so button and link styles can apply.
        /// Keep the button as the accessible input target and let its presenter draw both labels.
        /// </remarks>
        internal void ApplyStackPresentation(ButtonContentLayout.ImagePosition? glyphPosition, bool verticalContent)
        {
            // A horizontal stack still owns square sizing when its buttons include captions.
            if (verticalContent && !_verticalContent && _normalValues is { } normal)
            {
                UpdateGlyphPadding(false);
                FontFamily = normal.FontFamily;
            }
            _verticalContent = verticalContent;
            if (StackPresenter is not null && (IsCompactGlyph || glyphPosition is null))
            {
                StackPresenter = null;
                _menuCaption = null;
            }
            if (!IsCompactGlyph)
            {
                if (Style is null ||
                    (Application.Current?.Resources is { } resources &&
                     resources.TryGetValue(ClickableStyles.ButtonStyleKey, out var defaultStyle) &&
                     ReferenceEquals(Style, defaultStyle)))
                {
                    // ClearValue alone leaves the dynamic glyph style in place.
                    Style = null;
                    _usesNormalStackStyle = true;
                }
                if (glyphPosition is { } position)
                {
                    if (StackPresenter?.Position != position)
                        StackPresenter = new StackCaptionPresenter(this, position);
                    StackPresenter.Caption = _menuCaption = Text;
                    Text = string.Empty;
                    ImageSource = null;
                    UpdateMenuGlyph();
                }
                return;
            }

            if (_usesNormalStackStyle)
            {
                if (Style is null)
                {
                    ClearValue(StyleProperty);
                    SetDynamicResource(StyleProperty, ClickableStyles.ButtonStyleKey);
                }
                _usesNormalStackStyle = false;
            }
            OnWidthTracksHeight(EventArgs.Empty);
        }
        internal StackCaptionPresenter? StackPresenter { get; private set; }
        private bool _verticalContent;
        internal bool IsCompactGlyph => WidthTracksHeight && !_verticalContent;
        private bool _usesNormalStackStyle;

        /// <summary>
        /// Updates the stack presenter or the native image and text for standalone menu buttons.
        /// </summary>
        public void SetMenuCaption(string caption)
        {
            _menuCaption = caption;
            if (StackPresenter is { } presenter)
                presenter.Caption = caption;
            else
            {
                Text = caption;
                ContentLayout = new ButtonContentLayout(ButtonContentLayout.ImagePosition.Left, 12);
            }
            UpdateMenuGlyph();
        }

        private string? _menuCaption;

        private void UpdateMenuGlyph()
        {
            if (_menuCaption is null || IsCompactGlyph) return;

            var resolved = TryResolveGlyph(out var fontName, out var glyph);
            if (StackPresenter is { } presenter)
            {
                presenter.SetGlyph(fontName ?? FontFamily, resolved ? glyph : null, WidthTracksHeight ? 17 : 22);
                return;
            }
            if (!resolved)
            {
                ImageSource = null;
                return;
            }

            var image = new FontImageSource
            {
                FontFamily = fontName ?? FontFamily,
                Glyph = glyph,
                Size = 22,
            };
            image.SetBinding(FontImageSource.ColorProperty, new Binding(nameof(TextColor), source: this));
            ImageSource = image;
        }

        /// <summary>
        /// Resolves button symbols; a successful literal result has no icon font.
        /// </summary>
        private bool TryResolveGlyph(out string? fontName, out string? glyph)
        {
            fontName = null;
            glyph = null;
            if (Glyph is { } explicitGlyph)
            {
                fontName = explicitGlyph.ToCssFontName();
                glyph = explicitGlyph.ToGlyph();
            }
            else if (OnePageId is { } identity)
            {
                var type = identity.GetType();
                var declaration = type.GetField(identity.ToString())
                    ?.GetCustomAttribute<OnePageGlyphAttribute>();
                if (declaration is OnePageGlyphAttribute<GlyphLiteral> literal)
                {
                    glyph = literal.Symbol.ToString();
                    return true;
                }
                if (declaration is not null)
                {
                    fontName = declaration.FontFamily;
                    var glyphType = declaration.GlyphType;
                    _ = GlyphProvider.AppDomainAssemblyCache;
                    var provider = GlyphProvider.Providers[glyphType];
                    glyph = provider?[glyphType.Assembly, declaration.GlyphName];
                }
            }
            return !string.IsNullOrEmpty(fontName) && !string.IsNullOrEmpty(glyph);
        }

        private void ExecuteCommand(ICommand? command)
        {
            var parameter = CommandParameter;
            if (command?.CanExecute(parameter) == true)
            {
                command.Execute(parameter);
            }
        }

        public void PerformClickableEvent(IOnePageClickable sender, ClickableEventArgs e)
        {
            ((IOnePageClickable)PortableContext).PerformClickableEvent(sender, e);
        }

        private sealed class NormalButtonValues
        {
            public NormalButtonValues(Button button)
            {
                WidthRequest = button.WidthRequest;
                FontFamily = button.FontFamily;
                Text = button.Text;
            }

            public double WidthRequest { get; }
            public string? FontFamily { get; }
            public string? Text { get; }

            public void Restore(Button button)
            {
                button.WidthRequest = WidthRequest;
                button.FontFamily = FontFamily;
                button.Text = Text;
            }
        }
        private NormalButtonValues? _normalValues;
    }
}
