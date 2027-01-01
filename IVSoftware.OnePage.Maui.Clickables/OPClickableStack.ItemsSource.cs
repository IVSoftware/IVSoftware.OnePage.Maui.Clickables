using System.Collections.Specialized;

namespace IVSoftware.OnePage.Maui.Clickables
{
    public partial class OPClickableStack
    {
        public static readonly BindableProperty ItemsSourceProperty =
            BindableProperty.Create(nameof(ItemsSource), typeof(INotifyCollectionChanged),
                typeof(OPClickableStack), defaultBindingMode: BindingMode.OneWay);

        public INotifyCollectionChanged? ItemsSource
        {
            get => PortableContext.ItemsSource;
            set => PortableContext.ItemsSource = value;
        }
    }
}
