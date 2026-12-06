using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using IVSoftware.Portable;
using System.Reflection;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using System;
using System.Collections.Generic;
using System.Text;
using IVSoftware.Portable.Disposable;
using IVSoftware.OnePage.Portable.Clickables.Events;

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

        Grid? _grid = null;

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

        public event EventHandler<ClickableEventArgs>? DescendantClickableEvent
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
                ConfigurePlatform(auth);
                if (auth.Authority == Provenance.Platform &&
                    auth.TryGetValue(nameof(StdProvenanceDictionaryValue.RaiseConfigurationChanged), out var callback) &&
                    callback is Action onConfigurationChanged)
                {
                    onConfigurationChanged();
                }
            }
        }

        private void ConfigurePlatform(AuthorityEpochProvider<Provenance> auth)
        {
            ReleaseAutoButtonSizing();
            Grid.Children.Clear();
            Grid.RowDefinitions.Clear();
            Grid.ColumnDefinitions.Clear();
            Grid.Padding = ContainerPadding;
            if (PortableContext.RowCount > 0)
            {
                Grid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
                var buttons = PortableContext.Buttons;
                for (var column = 0; column < Math.Max(1, buttons.Count); column++)
                {
                    Grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
                }
                for (var column = 0; column < buttons.Count; column++)
                {
                    var peer = buttons[column];
                    var button = peer.PlatformContext as Button ?? new OPButton(peer);
                    if (PortableContext.EffectiveButtonHeight is double height)
                    {
                        button.WidthRequest = height;
                        button.HeightRequest = height;
                        _autoSizedButtons.Add(button);
                    }
                    button.Margin = ButtonMargin;
                    if (button.StyleClass is null)
                    {
                        button.StyleClass = new List<string> { "OPClickableStackButton" };
                    }
                    else if (!button.StyleClass.Contains("OPClickableStackButton"))
                    {
                        button.StyleClass.Add("OPClickableStackButton");
                    }
                    SemanticProperties.SetDescription(button, peer.OnePageId.ToString());

                    button.Text = peer.OnePageId.ToString();
                    if (button is OPButton opButton)
                    {
                        opButton.ApplyGlyph();
                    }
                    Grid.Add(button, column, 0);
                }
            }
            if (PortableContext.StackHeight is double stackHeight)
            {
                HeightRequest = stackHeight;
                _hasRowHeightRequest = true;
            }
            else if (_hasRowHeightRequest)
            {
                ClearValue(HeightRequestProperty);
                _hasRowHeightRequest = false;
            }
            IsVisible = PortableContext.RowCount > 0;
            if (auth.Authority is Provenance.Platform)
            {
                if (auth.TryGetValue(nameof(StdProvenanceDictionaryValue.RaiseConfigurationChanged), out var inpc))
                {
                    (inpc as Action)?.Invoke();
                }
            }
        }

        public void SinkClickableEvent(object sender, ClickableEventArgs e)
        {
            ((IOnePageClickableSink)PortableContext).SinkClickableEvent(sender, e);
        }

        public void Configure(Enum preset)
        {
            ((IOnePageConfigurable)PortableContext).Configure(preset);
        }
    }
}
