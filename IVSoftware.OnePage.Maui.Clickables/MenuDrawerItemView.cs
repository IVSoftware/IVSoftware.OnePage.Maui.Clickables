using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Views;

namespace IVSoftware.OnePage.Maui.Clickables
{
    /// <summary>
    /// Supplies retained item identity and the drawer's actual edge to native presentation.
    /// </summary>
    public sealed class MenuDrawerItemContext
    {
        public MenuDrawerItemContext(IOnePageButton item, Button button, string title, MenuDrawerEdge edge)
        {
            Item = item;
            Button = button;
            Title = title;
            Edge = edge;
        }

        public IOnePageButton Item { get; }
        public Button Button { get; }
        public string Title { get; }
        public MenuDrawerEdge Edge { get; }
    }

    /// <summary>
    /// Retains one item presentation without taking over its native button or application context.
    /// </summary>
    public abstract class MenuDrawerItemView : ContentView
    {
        public MenuDrawerItemContext? ItemContext { get; private set; }

        /// <summary>
        /// Refreshes the presentation context without replacing the application BindingContext.
        /// </summary>
        public void ApplyItemContext(MenuDrawerItemContext context)
        {
            ItemContext = context;
            OnItemContextChanged(context);
        }

        protected abstract void OnItemContextChanged(MenuDrawerItemContext context);
    }
}
