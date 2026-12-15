using System;
using IVSoftware.OnePage.Portable.Interface.Mappable;

namespace IVSoftware.OnePage.Maui.Clickables
{
    /// <summary>
    /// Projects configurable properties from the portable owner for OPClickableStack.
    /// </summary>
    public partial class OPClickableStack
    {
        /// <summary>
        /// Forwards to the portable configuration selection.
        /// </summary>
        public Type? Configuration
        {
            get => ((IOnePageConfigurable)PortableContext).Configuration;
            set => ((IOnePageConfigurable)PortableContext).Configuration = value;
        }

        /// <summary>
        /// Forwards to the portable preset selection.
        /// </summary>
        public Enum? Preset
        {
            get => ((IOnePageConfigurable)PortableContext).Preset;
            set => ((IOnePageConfigurable)PortableContext).Preset = value;
        }
    }
}
