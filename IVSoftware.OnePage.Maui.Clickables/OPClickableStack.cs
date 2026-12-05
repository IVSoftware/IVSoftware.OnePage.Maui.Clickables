using IVSoftware.OnePage.Portable.Clickables;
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
                        HorizontalOptions = LayoutOptions.Fill,
                    };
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
                Grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            }
            HeightRequest = PortableContext.StackHeight;
            IsVisible = PortableContext.RowCount > 0;
        }
    }
}
