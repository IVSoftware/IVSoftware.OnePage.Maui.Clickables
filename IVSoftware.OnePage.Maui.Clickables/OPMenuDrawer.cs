using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Interface;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.Portable.Common.Exceptions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace IVSoftware.OnePage.Maui.Clickables
{
    partial class OPMenuDrawer
        : IOnePageMenuDrawer
    {
        public TaskAwaiter GetAwaiter() => PortableContext.GetAwaiter();

        public long PresentationId => PortableContext.PresentationId;

        public bool TryCompletePresentation(long presentationId)
        {
            if (!PortableContext.TryCompletePresentation(presentationId)) return false;
#if IOS || MACCATALYST
            ParkAppleClosedPresentation(presentationId);
#elif !ANDROID
            if (!IsPresented && presentationId == PresentationId) InputTransparent = true;
#endif
            return true;
        }

        public static readonly BindableProperty DefaultPresentedConfigurationProperty = BindableProperty.Create(
            nameof(DefaultPresentedConfiguration), typeof(Enum), typeof(OPMenuDrawer), default(Enum),
            defaultBindingMode: BindingMode.OneWay);

        public Enum? DefaultPresentedConfiguration
        {
            get => PortableContext.DefaultPresentedConfiguration;
            set => PortableContext.DefaultPresentedConfiguration = value;
        }

        public static readonly BindableProperty DefaultEdgeProperty = BindableProperty.Create(
            nameof(DefaultEdge), typeof(MenuDrawerEdge), typeof(OPMenuDrawer), MenuDrawerEdge.Left);

        public MenuDrawerEdge DefaultEdge
        {
            get => PortableContext.DefaultEdge;
            set => PortableContext.DefaultEdge = value;
        }

        public static readonly BindableProperty IsPresentedProperty = BindableProperty.Create(
            nameof(IsPresented), typeof(bool), typeof(OPMenuDrawer), false,
            defaultBindingMode: BindingMode.TwoWay);

        public bool IsPresented
        {
            get => PortableContext.IsPresented;
            set => PortableContext.IsPresented = value;
        }

        public event EventHandler IsPresentedChanged
        {
            add => PortableContext.IsPresentedChanged += value;
            remove => PortableContext.IsPresentedChanged -= value;
        }

        public static readonly BindableProperty IsGestureEnabledProperty = BindableProperty.Create(
            nameof(IsGestureEnabled), typeof(bool), typeof(OPMenuDrawer), true);

        public bool IsGestureEnabled
        {
            get => PortableContext.IsGestureEnabled;
            set => PortableContext.IsGestureEnabled = value;
        }

        public MenuDrawerEdge Edge => PortableContext.Edge;
        public Type? MenuConfig => PortableContext.MenuConfig;
        public IReadOnlyList<OPButtonImpl> Buttons => PortableContext.Buttons;

        public bool TryDismiss() => PortableContext.TryDismiss();

        public event EventHandler ConfigurationChanged
        {
            add => PortableContext.ConfigurationChanged += value;
            remove => PortableContext.ConfigurationChanged -= value;
        }

        /// <summary>
        /// Use an type { IsEnum : true} to configure the menu based on members of the type.
        /// </summary>
        public void Configure(Type type) => PortableContext.Configure(type);

        /// <summary>
        /// Use an enum T to configure the menu based on members of T.
        /// </summary>
        public void Configure<T>() where T : struct, Enum => PortableContext.Configure<T>();

        /// <summary>
        /// Use an enum member that refers to an enum T to indirectly configure the menu based on members of T.
        /// </summary>
        public void Configure(Enum preset) => PortableContext.Configure(preset);

        private readonly BoxView _dimmer = new()
        {
            Color = new Color(0f, 0f, 0f, 0.42f),
            AutomationId = "MenuDrawer.Dimmer",
        };
        private readonly Grid _surface = new()
        {
            Padding = 12,
            AutomationId = "MenuDrawer.Surface",
        };
        private readonly Grid _viewport = new() { IsClippedToBounds = true, InputTransparent = true, CascadeInputTransparent = false };
        private HorizontalDrawerView? _horizontal;
        private bool _nativeRequest;

        private bool RetainClosedOverlay
        {
            get
            {
#if ANDROID
                // Android's edge engine belongs to DeckHost; no closed overlay is needed.
                return false;
#else
                return _horizontal is not null;
#endif
            }
        }

        /// <summary>
        /// Clips descending content below the host's navigation bar while retaining the full-page dimmer.
        /// </summary>
        public double TopInset { get; set; }

        public IEnumerable<MenuDrawerEdge> Keys => PortableContext.Keys;

        public IEnumerable<Type?> Values => PortableContext.Values;

        public int Count => PortableContext.Count;

        public Task Ready => ((IOnePageMappable)PortableContext).Ready;

        public Type? this[MenuDrawerEdge key] => ((IReadOnlyDictionary<MenuDrawerEdge, Type?>)PortableContext)[key];

        private readonly VerticalStackLayout _items = new() { Spacing = 4 };
        private int _transition;
        private bool _presentationQueued;
        private bool _animateFromEdge = true;
        private double _panelWidth;
        private double _panelHeight;

        /// <summary>
        /// Retains the dimmer, sliding surface, and projected item controls for this drawer lifetime.
        /// </summary>
        private void InitializeDrawerPresentation()
        {
            _surface.SetAppThemeColor(BackgroundColorProperty, Colors.White, Color.FromArgb("#1E1E1E"));
            _surface.Add(new ScrollView { Content = _items });
            SemanticProperties.SetDescription(_surface, "Menu");
            SemanticProperties.SetDescription(_dimmer, "Dismiss menu");
            var dismiss = new TapGestureRecognizer();
            dismiss.Tapped += (_, _) => TryDismiss();
            _dimmer.GestureRecognizers.Add(dismiss);
            var water = new TapGestureRecognizer();
            water.Tapped += (_, e) =>
            {
                if (IsPresented && e.GetPosition(_items) is { } point &&
                    !_items.Children.OfType<View>().Any(item => item.IsVisible && item.Bounds.Contains(point)))
                {
                    TryDismiss();
                }
            };
            _surface.GestureRecognizers.Add(water);
            _surface.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(TranslationX) or nameof(TranslationY))
                    localTrackDimmer();
            };
            var grid = new Grid();
            grid.Add(_dimmer);
            _viewport.Add(_surface);
            grid.Add(_viewport);
#if IOS || MACCATALYST
            _horizontal = new HorizontalDrawerView(this);
            grid.Add(_horizontal);
            _horizontal.Requested = RequestHorizontalDrawer;
            _horizontal.HandlerChanged += (_, _) =>
            {
                if (_horizontal.Motion is not null)
                {
                    base.IsVisible = true;
                    if (Edge is MenuDrawerEdge.Left or MenuDrawerEdge.Right) SizeDrawerSurface();
                    if (IsPresented) QueueDrawerPresentation();
                }
            };
#elif ANDROID
            // Retain the same surface without installing a second full-page native layer.
            _horizontal = new HorizontalDrawerView(this);
            _horizontal.Requested = RequestHorizontalDrawer;
#endif
            Content = grid;
#if IOS || MACCATALYST
            InitializeAppleClosedPresentation();
#elif !ANDROID
            InputTransparent = true;
#endif
            base.IsVisible = RetainClosedOverlay;
            _dimmer.Opacity = 0;
            _dimmer.IsVisible = false;
            _surface.IsVisible = false;
            PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(IsGestureEnabled) or nameof(IsPresented) or nameof(Edge))
                    _horizontal?.Motion?.Synchronize();
            };
            Loaded += (_, _) => AttachNativeBackHandler();
            Unloaded += (_, _) =>
            {
                var presentationId = PresentationId;
                TryDismiss();
                _transition++;
                _surface.CancelAnimations();
                _dimmer.IsVisible = false;
                DetachNativeBackHandler();
                TryCompletePresentation(presentationId);
            };

            #region L o c a l F x
            void localTrackDimmer()
            {
                // Native horizontal drawers own their shade in the same motion transaction.
                if (_horizontal?.Motion is null || Edge is MenuDrawerEdge.Top or MenuDrawerEdge.Bottom)
                {
                    var side = Edge is MenuDrawerEdge.Left or MenuDrawerEdge.Right;
                    var extent = side ? _panelWidth : _panelHeight;
                    var offset = Math.Abs(side ? _surface.TranslationX : _surface.TranslationY);
                    _dimmer.Opacity = extent > 0 ? Math.Clamp(1 - offset / extent, 0, 1) : 0;
                }
            }
            #endregion L o c a l F x
        }

        private void RenderDrawerButtons()
        {
            _items.Children.Clear();
            foreach (var peer in Buttons)
            {
                if (peer.PlatformContext is not Button button)
                {
                    this.ThrowHard<InvalidOperationException>("The menu button factory must supply a native MAUI Button.");
                    return;
                }
                if (button is IVSoftware.OnePage.Maui.Clickables.OPButton opButton)
                {
                    opButton.SetMenuCaption(OPMenuDrawerImpl.GetItemText(peer.OnePageId));
                }
                else
                {
                    button.Text = OPMenuDrawerImpl.GetItemText(peer.OnePageId);
                }
                button.FontSize = 18;
                button.Padding = new Thickness(16, 8);
                button.HeightRequest = 48;
                button.HorizontalOptions = LayoutOptions.Fill;
                if (button.AutomationId is null)
                {
                    button.AutomationId = "MenuDrawer.Item." + peer.OnePageId;
                    var itemEdge = Edge;
                    button.HandlerChanged += (_, _) => ApplyItemAlignment(button, itemEdge);
                }
                ApplyItemAlignment(button, Edge);
                _items.Add(GetDrawerItemView(peer, button));
            }
            _animateFromEdge = true;
            QueueDrawerPresentation();
        }

        private void OnDrawerPresentationChanged()
        {
            if (IsPresented)
            {
#if IOS || MACCATALYST
                PrepareAppleDrawerPresentation();
#elif !ANDROID
                InputTransparent = false;
#endif
                // Acknowledge the request before waiting for layout or an animation frame.
#if ANDROID
                // Native side panes are layers of DeckHost, outside this vertical overlay.
                base.IsVisible = Edge is MenuDrawerEdge.Top or MenuDrawerEdge.Bottom || _horizontal?.Motion is null;
#else
                base.IsVisible = true;
#endif
                // A fresh reveal starts transparent; a reversed animation retains its current shade.
                if (!_surface.IsVisible || _horizontal?.Motion is not null && Edge is MenuDrawerEdge.Left or MenuDrawerEdge.Right)
                    _dimmer.Opacity = 0;
                _dimmer.IsVisible = true;
                _animateFromEdge = true;
                QueueDrawerPresentation();
            }
            else
            {
                _ = AnimateDrawerAsync(false);
            }
        }

        private void QueueDrawerPresentation()
        {
            if (!IsPresented || _presentationQueued) return;
            _presentationQueued = true;
            Dispatcher.Dispatch(() =>
            {
                _presentationQueued = false;
                if (IsPresented && Width > 0 && Height > 0)
                    _ = AnimateDrawerAsync(true);
            });
        }

        private void SizeDrawerSurface()
        {
            var horizontal = Edge is MenuDrawerEdge.Left or MenuDrawerEdge.Right;
            if (_horizontal?.Motion is not null && horizontal)
            {
                if (!ReferenceEquals(_surface.Parent, _horizontal))
                {
                    _viewport.Children.Remove(_surface);
                    _surface.HorizontalOptions = LayoutOptions.Fill;
                    _surface.VerticalOptions = LayoutOptions.Fill;
                }
                _surface.WidthRequest = -1;
                _surface.HeightRequest = -1;
                _surface.TranslationX = _surface.TranslationY = 0;
                _surface.IsVisible = true;
                _horizontal.Adopt(_surface, Edge);
                return;
            }
            if (_horizontal?.Surface is not null)
            {
                _horizontal.Adopt(null, Edge);
                _viewport.Add(_surface);
            }
            // Hidden views have no arranged bounds on the first native drag frame.
            var width = Math.Max(0, Width);
            var height = Math.Max(0, Height);
            if (width <= 0 || height <= 0) return;
            _viewport.Margin = new Thickness(0, Edge == MenuDrawerEdge.Top ? Math.Clamp(TopInset, 0, height) : 0, 0, 0);
            var availableHeight = Math.Max(0, height - _viewport.Margin.Top);
            var side = Edge is MenuDrawerEdge.Left or MenuDrawerEdge.Right;
            _panelWidth = side ? Math.Min(320, width * 0.8) : width;
            var measuredItems = ((Microsoft.Maui.IView)_items).Measure(Math.Max(0, _panelWidth - 24), double.PositiveInfinity);
            var contentHeight = Math.Max(72, measuredItems.Height + 24);
            _panelHeight = side ? height : Math.Min(availableHeight * 0.6, contentHeight);
            _surface.WidthRequest = _panelWidth;
            _surface.HeightRequest = _panelHeight;
            _surface.HorizontalOptions = Edge == MenuDrawerEdge.Right ? LayoutOptions.End : LayoutOptions.Start;
            _surface.VerticalOptions = Edge == MenuDrawerEdge.Bottom ? LayoutOptions.End : LayoutOptions.Start;
        }

        /// <summary>
        /// Settles superseded animations normally and prevents obsolete completions from hiding a reopened drawer.
        /// </summary>
        private async Task AnimateDrawerAsync(bool opening)
        {
            var presentationId = PresentationId;
            var revision = ++_transition;
            _surface.CancelAnimations();
            if (_horizontal?.Motion is { } native && Edge is MenuDrawerEdge.Left or MenuDrawerEdge.Right)
            {
                SizeDrawerSurface();
                _dimmer.IsVisible = true;
                await native.PresentAsync(opening, Edge);
                if (revision == _transition && !IsPresented)
                {
                    _dimmer.IsVisible = false;
                    TryCompletePresentation(presentationId);
                }
                return;
            }
            if (opening && (Width <= 0 || Height <= 0)) return;
            if (!opening && !_surface.IsVisible)
            {
                base.IsVisible = RetainClosedOverlay;
                _dimmer.IsVisible = false;
                TryCompletePresentation(presentationId);
                return;
            }
            SizeDrawerSurface();
            var x = Edge == MenuDrawerEdge.Left ? -_panelWidth
                : Edge == MenuDrawerEdge.Right ? _panelWidth : 0;
            var y = Edge == MenuDrawerEdge.Top ? -_panelHeight
                : Edge == MenuDrawerEdge.Bottom ? _panelHeight : 0;
            if (opening && _animateFromEdge)
            {
                _surface.TranslationX = x;
                _surface.TranslationY = y;
                _animateFromEdge = false;
            }
            _surface.IsVisible = true;
            await _surface.TranslateToAsync(opening ? 0 : x, opening ? 0 : y, 220,
                opening ? Easing.CubicOut : Easing.CubicIn);
            if (revision != _transition) return;
            if (!opening && !IsPresented)
            {
                _surface.IsVisible = false;
                base.IsVisible = RetainClosedOverlay;
                _dimmer.IsVisible = false;
                TryCompletePresentation(presentationId);
            }
        }

        /// <summary>
        /// Supplies native edge admission to the host without transferring configuration ownership.
        /// </summary>
        public event EventHandler<IVSoftware.OnePage.Portable.Interface.Deck.DrawerRequestEventArgs>? NativeDrawerRequested;

        private bool RequestHorizontalDrawer(MenuDrawerEdge edge)
        {
            if (!IsGestureEnabled || IsPresented || _nativeRequest) return false;
            _nativeRequest = true;
            try
            {
                var args = new IVSoftware.OnePage.Portable.Interface.Deck.DrawerRequestEventArgs(edge);
                NativeDrawerRequested?.Invoke(this, args);
                if (!args.Handled || !IsPresented || Edge != edge) return false;
                SizeDrawerSurface();
                return true;
            }
            finally { _nativeRequest = false; }
        }

        internal void NativeHorizontalClosed()
        {
            if (Edge is not (MenuDrawerEdge.Left or MenuDrawerEdge.Right)) return;
            var presentationId = PresentationId;
            TryDismiss();
            _dimmer.IsVisible = IsPresented;
            TryCompletePresentation(presentationId);
        }

        partial void AttachNativeBackHandler();
        partial void DetachNativeBackHandler();
        static partial void ApplyItemAlignment(Button button, MenuDrawerEdge edge);

        public IEnumerator<KeyValuePair<MenuDrawerEdge, Type?>> GetEnumerator()
        {
            return PortableContext.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable)PortableContext).GetEnumerator();
        }

        public bool ContainsKey(MenuDrawerEdge key)
        {
            return ((IReadOnlyDictionary<MenuDrawerEdge, Type?>)PortableContext).ContainsKey(key);
        }

        public bool TryGetValue(MenuDrawerEdge key, [MaybeNullWhen(false)] out Type? value)
        {
            return ((IReadOnlyDictionary<MenuDrawerEdge, Type?>)PortableContext).TryGetValue(key, out value);
        }

        /// <summary>
        /// Projects the portable presentation request; the shield supplies input modality.
        /// </summary>
        public void Present<T>() where T : struct, Enum
        {
            ((IOnePageMenuDrawer)PortableContext).Present<T>();
        }

    }
}
