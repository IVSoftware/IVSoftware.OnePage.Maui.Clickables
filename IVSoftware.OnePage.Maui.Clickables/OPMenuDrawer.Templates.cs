using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System.Diagnostics;
using System.Reflection;
using static IVSoftware.Portable.Common.Common;

namespace IVSoftware.OnePage.Maui.Clickables
{
    partial class OPMenuDrawer
    {
        private readonly Dictionary<Enum, (Type Marker, MenuDrawerItemView View)> _itemTemplateViews = new();
        private readonly HashSet<Type> _missingItemTemplates = new();

        private View GetDrawerItemView(OPButtonImpl item, Button button)
        {
            var marker = item.OnePageId.GetType().GetField(item.OnePageId.ToString())
                ?.GetCustomAttribute<OnePageTypeAttribute>()?.Type;
            if (marker is null) return button;

            if (!_itemTemplateViews.TryGetValue(item.OnePageId, out var retained) || retained.Marker != marker)
            {
                // Infer native presentation from the portable contract using Common's
                // shared inventory, without an application-owned mapping registry.
                var candidates = TypeCache.Values.Where(type =>
                    type.IsClass && !type.IsAbstract && !type.ContainsGenericParameters &&
                    marker.IsAssignableFrom(type) &&
                    typeof(MenuDrawerItemView).IsAssignableFrom(type)).Distinct().ToArray();
                if (candidates.Length != 1 || candidates[0].GetConstructor(Type.EmptyTypes) is null)
                {
                    if (_missingItemTemplates.Add(marker))
                        Trace.TraceWarning("Drawer item contract {0} requires one constructible native presentation; found {1}. Using its retained button.",
                            marker.FullName, candidates.Length);
                    return button;
                }
                var view = (MenuDrawerItemView?)Activator.CreateInstance(candidates[0]);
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
