using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
namespace IVSoftware.OnePage.Maui.Clickables
{
    /// <summary>
    /// Supplies the package's themed clickable styles without app resource dependencies.
    /// </summary>
    public partial class ClickableStyles : ResourceDictionary
    {
        internal const string ButtonStyleKey = "OPButtonStyle";

        public ClickableStyles()
        {
            InitializeComponent();
#if WINDOWS
            // WinUI owns PointerOver; changing BackgroundColor here would refresh the
            // native theme resources on pointer entry and destabilize hover tracking.
            ((Style)this["OPStackHoverStyle"]).Setters.Add(new Setter
            {
                Property = WindowsHoverEnabledProperty,
                Value = true,
            });
            ((Style)this["OPVerticalLinkStyle"]).Setters.Add(new Setter
            {
                Property = WindowsLinkFeedbackProperty,
                Value = true,
            });
#endif
        }

        /// <summary>
        /// Installs defaults once unless the app supplies the implicit stack sentinel.
        /// </summary>
        internal static void EnsureDefaults()
        {
            if (Application.Current?.Resources is not { } resources ||
                resources.TryGetValue(typeof(OPClickableStack).FullName!, out _))
            {
                return;
            }

            var defaults = new ClickableStyles();
            // Keep app overrides, including keys supplied by earlier merged dictionaries.
            foreach (var key in defaults.Keys.ToArray())
            {
                if (resources.TryGetValue(key, out _))
                {
                    defaults.Remove(key);
                }
            }
            resources.MergedDictionaries.Add(defaults);
        }
    }
}
