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
                    Content = _grid;
                }
                return _grid;
            }
        }

        public Type? StackConfig => ((IOnePageClickableStack)PortableContext).StackConfig;

        Grid? _grid = null;

        public void Configure<T>() where T : struct, Enum
        {
            var auth = PortableContext.PCIAuthorities[nameof(Configure) ?? string.Empty];
            using (auth.RequestAuthority(Provenance.Platform))
            {
                if (auth.Authority == Provenance.Platform)
                {
                    PortableContext.Configure<T>();
                }
                ConfigurePlatform();
            }
        }

        public void Configure(Type? type)
        {
            var auth = PortableContext.PCIAuthorities[nameof(Configure) ?? string.Empty];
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

        }
    }
}
