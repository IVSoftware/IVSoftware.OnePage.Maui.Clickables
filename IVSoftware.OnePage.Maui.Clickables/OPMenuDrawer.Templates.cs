using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Views.Attributes;
using System.Diagnostics;
using static IVSoftware.Portable.Common.Common;

namespace IVSoftware.OnePage.Maui.Clickables
{
    partial class OPMenuDrawer
    {
        private readonly Dictionary<Enum, (Type Marker, MenuDrawerItemView View)> _itemTemplateViews = new();
        private readonly HashSet<Type> _missingItemTemplates = new();

        private View GetDrawerItemView(OPButtonImpl item, Button button)
        {
            var declaration = item.OnePageId.GetOnePageAttribute<OnePageTypeAttribute>();
            var marker = declaration?.Type;
            var useCard = declaration?.MenuItemStyle != null
                || item.OnePageId.GetType().GetOnePageAttribute<OnePageMenuHighlightAttribute>() != null
                || item.OnePageId.GetOnePageAttribute<OnePageMenuHighlightAttribute>() != null;
            if (marker is null && !useCard) return button;
            marker ??= typeof(MenuItemCard);

            if (!_itemTemplateViews.TryGetValue(item.OnePageId, out var retained) || retained.Marker != marker)
            {
                // Infer native presentation from the portable contract using Common's
                // shared inventory, without an application-owned mapping registry.
                var candidates = marker == typeof(MenuItemCard) ? Type.EmptyTypes : TypeCache.Values.Where(type =>
                    type.IsClass && !type.IsAbstract && !type.ContainsGenericParameters &&
                    marker.IsAssignableFrom(type) &&
                    typeof(MenuDrawerItemView).IsAssignableFrom(type)).Distinct().ToArray();
                // A destination's OnePageType can identify a page rather than a drawer template.
                MenuDrawerItemView? view;
                if (candidates.Length == 0 && useCard)
                    view = new MenuItemCard();
                else if (candidates.Length == 1 && candidates[0].GetConstructor(Type.EmptyTypes) != null)
                    view = (MenuDrawerItemView?)Activator.CreateInstance(candidates[0]);
                else
                {
                    if (_missingItemTemplates.Add(marker))
                        Trace.TraceWarning("Drawer item contract {0} requires one constructible native presentation; found {1}. Using its retained button.",
                            marker.FullName, candidates.Length);
                    return button;
                }
                if (view is null)
                {
                    if (_missingItemTemplates.Add(marker))
                        Trace.TraceWarning("Drawer item template {0} returned no view; using its retained button.", marker.FullName);
                    return button;
                }
                retained = (marker, view);
                _itemTemplateViews[item.OnePageId] = retained;
            }

            if (retained.View is MenuItemCard card)
            {
                card.MenuItemStyle = declaration?.MenuItemStyle;
                card.SetHighlighted(Equals(item.OnePageId, PortableContext.HighlightedItem));
            }
            retained.View.ApplyItemContext(new MenuDrawerItemContext(item, button,
                OPMenuDrawerImpl.GetItemText(item.OnePageId), Edge));
            return retained.View;
        }

        private void RefreshMenuHighlight()
        {
            foreach (var entry in _itemTemplateViews)
                if (entry.Value.View is MenuItemCard card)
                    card.SetHighlighted(Equals(entry.Key, PortableContext.HighlightedItem));
        }
    }
}
