using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System.Windows.Input;

namespace IVSoftware.OnePage.Maui.Clickables
{
    public partial class OPClickableStack
    {
        public static readonly BindableProperty ItemClickedCommandProperty =
            BindableProperty.Create(
                nameof(ItemClickedCommand),
                typeof(ICommand),
                typeof(OPClickableStack),
                defaultBindingMode: BindingMode.TwoWay);

        /// <summary>
        /// Exposes the portable stack's item command through MAUI binding and PCI.
        /// </summary>
        /// <remarks>
        /// The portable peer retains the command and owns its execution. This wrapper
        /// participates in the existing PCI stream without adding a native event handler.
        /// </remarks>
        public ICommand? ItemClickedCommand
        {
            get => PortableContext.ItemClickedCommand;
            set => PortableContext.ItemClickedCommand = value;
        }
    }
}
