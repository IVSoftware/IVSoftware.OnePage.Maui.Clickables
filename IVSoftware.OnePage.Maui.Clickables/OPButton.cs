using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using System.Reflection;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Clickables.Events;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.Portable;
using System.Windows.Input;

namespace IVSoftware.OnePage.Maui.Clickables
{
    /// <summary>
    /// Presents the portable button peer through the native MAUI button.
    /// </summary>
    public partial class OPButton : IOnePageButton, IOnePagePlatformContext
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

        public Enum? Glyph
        {
            get => PortableContext.Glyph;
            set => PortableContext.Glyph = value;
        }

        public static readonly BindableProperty GlyphProperty =
        BindableProperty.Create(
            nameof(Glyph),
            typeof(Enum),
            typeof(OPButton));

        public static readonly BindableProperty IsOnePageClickableSourceProperty =
            BindableProperty.Create(
                nameof(IsOnePageClickableSource),
                typeof(bool),
                typeof(OPButton),
                defaultValue: false,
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

        public PCIAuthorityDictionary PCIAuthorities => ((IOnePageClickable)PortableContext).PCIAuthorities;

        private void InitializeComponent()
        {
            ClickableStyles.EnsureDefaults();
            SetDynamicResource(StyleProperty, ClickableStyles.ButtonStyleKey);

            base.Pressed += (sender, nativeArgs) =>
            {
                var e = new ClickableEventArgs(nativeArgs, ClickableEventType.Pressed);
                PerformClickableEvent(sender, e);
                if (!e.Handled)
                {
                    ExecutePressedCommand(sender, e);
                }
            };

            base.Clicked += (sender, nativeArgs) =>
            {
                var e = new ClickableEventArgs(nativeArgs, ClickableEventType.Clicked);
                PerformClickableEvent(sender, e);
                if (!e.Handled)
                {
                    ExecuteClickedCommand(sender, e);
                }
            };

            base.Released += (sender, nativeArgs) =>
            {
                var e = new ClickableEventArgs(nativeArgs, ClickableEventType.Released);
                PerformClickableEvent(sender, e);
                if (!e.Handled)
                {
                    ExecuteReleasedCommand(sender, e);
                }
            };

            // The portable peer has already routed the long press.
            this.LongPressed += (sender, e) =>
            {
                ExecuteLongPressedCommand(sender, e);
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

        /// <summary>
        /// Re-evaluates compact presentation when the platform font services become available.
        /// </summary>
        protected override void OnHandlerChanged()
        {
            base.OnHandlerChanged();
            if (_portableContext is not null)
            {
                OnWidthTracksHeight();
            }
        }

        protected virtual void OnGlyphChanged()
        {
            OnWidthTracksHeight();
        }

        protected virtual void OnWidthTracksHeight()
        {
            if (WidthTracksHeight)
            {
                _normalValues ??= new NormalButtonValues(this);
                WidthRequest = Height;
                var fontRegistrar = Handler?.MauiContext?.Services.GetService(typeof(IFontRegistrar)) as IFontRegistrar;
                if (TryResolveGlyph(out var fontName, out var glyph) &&
                    !string.IsNullOrEmpty(fontName) &&
                    !string.IsNullOrEmpty(fontRegistrar?.GetFont(fontName)))
                {
                    FontFamily = fontName;
                    Text = glyph;
                }
                else
                {
                    // Render the identity initial with the saved text font, never the icon font.
                    FontFamily = _normalValues.FontFamily;
                    var identity = OnePageId?.ToString();
                    Text = string.IsNullOrEmpty(identity) ? string.Empty : identity.Substring(0, 1).ToUpper();
                }
                Padding = new();
                FontSize = 22;
            }
            else
            {
                _normalValues?.Restore(this);
                _normalValues = null;
            }
        }

        /// <summary>
        /// Selects declared glyphs or normal text styling for this retained stack button.
        /// </summary>
        /// <remarks>
        /// Vertical stacks release the default glyph style and generated icon font so
        /// the app's normal Button style can apply. Explicit per-button styles remain.
        /// The stack supplies the full text before calling this method.
        /// </remarks>
        internal void ApplyGlyph(bool useGlyph = true)
        {
            if (!useGlyph)
            {
                if (Style is null ||
                    (Application.Current?.Resources is { } resources &&
                     resources.TryGetValue(ClickableStyles.ButtonStyleKey, out var defaultStyle) &&
                     ReferenceEquals(Style, defaultStyle)))
                {
                    // A manual null releases the dynamic glyph style as well as its current value.
                    // ClearValue alone leaves the DynamicResource-priority style in place.
                    Style = null;
                    _usesNormalStackStyle = true;
                }
                if (_hasStackGlyphFont)
                {
                    ClearValue(FontFamilyProperty);
                    _hasStackGlyphFont = false;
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
            if (TryResolveGlyph(out var fontName, out var glyph))
            {
                FontFamily = fontName;
                Text = glyph;
                _hasStackGlyphFont = true;
            }
        }
        private bool _usesNormalStackStyle;
        private bool _hasStackGlyphFont;

        /// <summary>
        /// Resolves explicit glyphs or the OPID's generic member glyph declaration.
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
                if (declaration is not null)
                {
                    fontName = declaration.FontFamily;
                    var glyphType = declaration.GlyphType;
                    _ = GlyphProvider.AppDomainAssemblyCache;
                    var provider = GlyphProvider.Providers[$"{glyphType.Assembly.GetName().Name}.{fontName}"];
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

        public void PerformClickableEvent(object? sender, ClickableEventArgs e)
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
                Padding = button.Padding;
                FontSize = button.FontSize;
            }

            public double WidthRequest { get; }
            public string? FontFamily { get; }
            public string? Text { get; }
            public Thickness Padding { get; }
            public double FontSize { get; }

            public void Restore(Button button)
            {
                button.WidthRequest = WidthRequest;
                button.FontFamily = FontFamily;
                button.Text = Text;
                button.Padding = Padding;
                button.FontSize = FontSize;
            }
        }
        private NormalButtonValues? _normalValues;
    }
}
