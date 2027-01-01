using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Maui.Mappable;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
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

        public static readonly BindableProperty BehaviorProperty = BindableProperty.Create(
            nameof(Behavior), typeof(OnePageButtonBehavior), typeof(OPButton), OnePageButtonBehavior.Momentary);
        public OnePageButtonBehavior Behavior { get => PortableContext.Behavior; set => PortableContext.Behavior = value; }

        public static readonly BindableProperty IsCheckedProperty = BindableProperty.Create(
            nameof(IsChecked), typeof(bool?), typeof(OPButton), defaultBindingMode: BindingMode.TwoWay);
        public bool? IsChecked { get => PortableContext.IsChecked; set => PortableContext.IsChecked = value; }

        public static readonly BindableProperty GlyphTrueProperty =
            BindableProperty.Create(nameof(GlyphTrue), typeof(Enum), typeof(OPButton));
        public static readonly BindableProperty GlyphFalseProperty =
            BindableProperty.Create(nameof(GlyphFalse), typeof(Enum), typeof(OPButton));
        public static readonly BindableProperty GlyphIndeterminateProperty =
            BindableProperty.Create(nameof(GlyphIndeterminate), typeof(Enum), typeof(OPButton));
        public Enum? GlyphTrue { get => PortableContext.GlyphTrue; set => PortableContext.GlyphTrue = value; }
        public Enum? GlyphFalse { get => PortableContext.GlyphFalse; set => PortableContext.GlyphFalse = value; }
        public Enum? GlyphIndeterminate { get => PortableContext.GlyphIndeterminate; set => PortableContext.GlyphIndeterminate = value; }
        public Enum? EffectiveGlyph => PortableContext.EffectiveGlyph;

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
                DispatchInput(this, e, () => ExecutePressedCommand(sender, e));
            };

            base.Clicked += (sender, nativeArgs) =>
            {
                var e = new ClickableEventArgs(nativeArgs, ClickableEventType.Clicked);
                DispatchInput(this, e, () => ExecuteClickedCommand(sender, e));
            };

            base.Released += (sender, nativeArgs) =>
            {
                var e = new ClickableEventArgs(nativeArgs, ClickableEventType.Released);
                DispatchInput(this, e, () => ExecuteReleasedCommand(sender, e));
            };

        }

        private void ExecutePressedCommand(object? sender, EventArgs e) => ExecuteCommand(PressedCommand);

        private void ExecuteLongPressedCommand(object? sender, EventArgs e) => ExecuteCommand(LongPressedCommand);

        private void ExecuteReleasedCommand(object? sender, EventArgs e) => ExecuteCommand(ReleasedCommand);

        /// <summary>
        /// Special handling for MAUI built-in bindable Command. 
        /// </summary>
        /// <remarks>
        /// Local handlers and eligible sinks receive the click before the native command.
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
                if (_verticalContent || _presenter is not null)
                {
                    _wdtGlyphFit?.StartOrRestart();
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
                if (hasGlyph && GlyphAutoPadding is not null)
                    WDTGlyphFit.StartOrRestart();
                else
                    _wdtGlyphFit?.StartOrRestart();
            }
            else
            {
                _wdtGlyphFit?.StartOrRestart();
                _normalValues?.Restore(this);
                if (_presenter is not null) Text = string.Empty;
                _normalValues = null;
                UpdateMenuGlyph();
            }
        }

        /// <summary>
        /// Wait for the last size change before computing the inset and measuring the glyph.
        /// </summary>
        [OnePageSkill("Encapsulate WatchdogTimer settlement",
            "Create one WDT per owner in an explicit factory getter. Place its nullable backing field immediately below the property.",
            "Keep completion in the getter's LFX region as a local function. Dispatch UI work to the owning thread and recheck the current state.",
            "Restart the WDT on each relevant change, including animation frames that change width or height.",
            "Let the settled callback alone apply or clear automatic glyph padding, then fit the glyph to the current content area.")]
        private WatchdogTimer WDTGlyphFit
        {
            get
            {
                if (_wdtGlyphFit is null)
                {
                    var dispatcher = Dispatcher;
                    _wdtGlyphFit = new WatchdogTimer(defaultCompleteAction: () => dispatcher.Dispatch(localUpdateGlyphPadding))
                    {
                        Interval = TimeSpan.FromMilliseconds(75)
                    };
                }
                return _wdtGlyphFit;

                #region L o c a l F x
                void localUpdateGlyphPadding()
                {
                    // A size change can restart the timer while UI dispatch is pending.
                    if (WDTGlyphFit.Running || Handler is null)
                        return;

                    if (_autoPadding is { } previous && !Padding.Equals(previous))
                        _autoPadding = null;

                    if (!IsCompactGlyph || GlyphAutoPadding is not double fraction ||
                        !double.IsFinite(Height) || Height <= 0 || !TryResolveGlyph(out _, out _))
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
                #endregion
            }
        }
        private WatchdogTimer? _wdtGlyphFit = null;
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
                _wdtGlyphFit?.StartOrRestart();
                FontFamily = normal.FontFamily;
            }
            _verticalContent = verticalContent;
            if (_presenter is not null && (WidthTracksHeight && !_verticalContent || glyphPosition is null))
            {
                ReleasePresenter();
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
                    PresentContent(Text, position);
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
        internal Grid? Presenter => _presenter;
        private bool _verticalContent;
        internal bool IsCompactGlyph => WidthTracksHeight && !_verticalContent && _presenter is null;
        private bool _usesNormalStackStyle;

        /// <summary>
        /// Updates the stack presenter or the native image and text for standalone menu buttons.
        /// </summary>
        public void SetMenuCaption(string caption)
        {
            _menuCaption = caption;
            if (_presenter is null)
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
            if (_presenter is { } presenter)
            {
                UpdatePresenter(presenter, fontName, resolved ? glyph : null);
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
            var effective = EffectiveGlyph;
            if (effective is GlyphLiteral literal)
            {
                glyph = ((char)literal).ToString();
                return true;
            }
            if (effective is { } explicitGlyph)
            {
                fontName = explicitGlyph.ToCssFontName();
                glyph = explicitGlyph.ToGlyph();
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
            if (e.EventType == ClickableEventType.LongPressed)
                DispatchInput(sender, e, () => ExecuteLongPressedCommand(this, e));
            else
                PortableContext.PerformClickableEvent(sender, e);
        }

        private async void DispatchInput(IOnePageClickable sender, ClickableEventArgs e, Action executeDefault)
        {
            try
            {
                if (PortableContext is OPClickableImpl owner)
                {
                    owner.PerformClickableEvent(sender, e, executeDefault);
                    await e;
                }
                else
                {
                    PortableContext.PerformClickableEvent(sender, e);
                    await e;
                    if (e.CanExecuteDefault) executeDefault();
                }
            }
            catch (OperationCanceledException)
            {
                // A canceled walk has no native default action.
            }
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
