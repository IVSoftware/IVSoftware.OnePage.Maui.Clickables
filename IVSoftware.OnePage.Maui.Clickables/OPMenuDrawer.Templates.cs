using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System.Diagnostics;
using System.Reflection;

namespace IVSoftware.OnePage.Maui.Clickables
{
    partial class OPMenuDrawer
    {
        private readonly Dictionary<Type, Func<MenuDrawerItemView>> _itemTemplates = new();
        private readonly Dictionary<Enum, (Type Marker, MenuDrawerItemView View)> _itemTemplateViews = new();
        private readonly HashSet<Type> _missingItemTemplates = new();

        /// <summary>
        /// Registers this drawer's native presentation for a portable template identity.
        /// </summary>
        public void RegisterItemTemplate<TMarker>(Func<MenuDrawerItemView> createView)
        {
            ArgumentNullException.ThrowIfNull(createView);
            _itemTemplates.Add(typeof(TMarker), createView);
        }

        private View GetDrawerItemView(OPButtonImpl item, Button button)
        {
            var marker = item.OnePageId.GetType().GetField(item.OnePageId.ToString())
                ?.GetCustomAttribute<OnePageTypeAttribute>()?.Type;
            if (marker is null) return button;

            if (!_itemTemplates.TryGetValue(marker, out var createView))
            {
                if (_missingItemTemplates.Add(marker))
                    Trace.TraceWarning("No drawer item template registered for {0}; using its retained button.", marker.FullName);
                return button;
            }

            if (!_itemTemplateViews.TryGetValue(item.OnePageId, out var retained) || retained.Marker != marker)
            {
                var view = createView();
                if (view is null)
                {
                    if (_missingItemTemplates.Add(marker))
                        Trace.TraceWarning("Drawer item template {0} returned no view; using its retained button.", marker.FullName);
                    return button;
                }
                retained = (marker, view);
                _itemTemplateViews[item.OnePageId] = retained;
            }

            retained.View.ApplyItemContext(new MenuDrawerItemContext(item, button,
                OPMenuDrawerImpl.GetItemText(item.OnePageId), Edge));
            return retained.View;
        }
    }
}
