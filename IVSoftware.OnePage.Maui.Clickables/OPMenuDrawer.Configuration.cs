using System;
using IVSoftware.OnePage.Portable.Interface.Mappable;

namespace IVSoftware.OnePage.Maui.Clickables
{
    /// <summary>
    /// Projects configurable properties from the portable owner for OPMenuDrawer.
    /// </summary>
    public partial class OPMenuDrawer : IOnePageBindableConfiguration
    {
        public static readonly BindableProperty ConfigurationProperty =
            BindableProperty.Create(
                nameof(Configuration),
                typeof(Type),
                typeof(OPMenuDrawer),
                defaultValue: null,
                defaultBindingMode: BindingMode.TwoWay);

        /// <summary>
        /// Forwards enum-type configuration to the portable owner.
        /// </summary>
        public Type? Configuration
        {
            get => ((IOnePageBindableConfiguration)PortableContext).Configuration;
            set => ((IOnePageBindableConfiguration)PortableContext).Configuration = value;
        }

        public static readonly BindableProperty PresetProperty =
            BindableProperty.Create(
                nameof(Preset),
                typeof(Enum),
                typeof(OPMenuDrawer),
                defaultValue: null,
                defaultBindingMode: BindingMode.TwoWay);

        /// <summary>
        /// Forwards preset configuration to the portable owner.
        /// </summary>
        public Enum? Preset
        {
            get => ((IOnePageBindableConfiguration)PortableContext).Preset;
            set => ((IOnePageBindableConfiguration)PortableContext).Preset = value;
        }
    }
}
