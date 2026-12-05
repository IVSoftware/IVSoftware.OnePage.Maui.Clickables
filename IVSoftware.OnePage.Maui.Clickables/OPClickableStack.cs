using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using IVSoftware.Portable;
using System.Reflection;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using System;
using System.Collections.Generic;
using System.Text;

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

        public Type? StackConfig => ((IOnePageClickableStack)PortableContext).StackConfig;

        Grid? _grid = null;

        public void Configure<T>() where T : struct, Enum => Configure(typeof(T));

        public void Configure(Type? type)
        {
            var auth = PortableContext.PCIAuthorities[nameof(Configure)];
            using (auth.RequestAuthority(Provenance.Platform))
            {
                if (auth.Authority == Provenance.Platform)
                {
                    PortableContext.Configure(type);
                }
                ConfigurePlatform();
            }
        }

        private void ConfigurePlatform()
        {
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
                    button.WidthRequest = ButtonHeight;
                    button.HeightRequest = ButtonHeight;
                    button.MinimumWidthRequest = PortableContext.ButtonMinimumHeight;
                    button.MinimumHeightRequest = PortableContext.ButtonMinimumHeight;
                    button.Margin = ButtonMargin;
                    button.Padding = new Thickness();
                    button.HorizontalOptions = LayoutOptions.Center;
                    button.VerticalOptions = LayoutOptions.Center;
                    SemanticProperties.SetDescription(button, peer.OnePageId.ToString());

                    var assembly = peer.OnePageId.GetType().Assembly;
                    var glyph = peer.OnePageId.GetType().GetField(peer.OnePageId.ToString())
                        ?.GetCustomAttribute<OnePageGlyphAttribute>();
                    button.Text = peer.OnePageId.ToString();
                    if (glyph is not null)
                    {
                        // Use HW's family/name declaration with the maintained font index.
                        _ = GlyphProvider.AppDomainAssemblyCache;
                        var provider = GlyphProvider.Providers[$"{assembly.GetName().Name}.{glyph.FontFamily}"];
                        if (provider is not null)
                        {
                            button.FontFamily = glyph.FontFamily;
                            button.Text = provider[assembly, glyph.GlyphName];
                        }
                    }
                    Grid.Add(button, column, 0);
                }
            }
            HeightRequest = PortableContext.StackHeight;
            IsVisible = PortableContext.RowCount > 0;
        }
    }
}
