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
            // A named app button style can be supplied independently of the sentinel.
            if (resources.TryGetValue(ButtonStyleKey, out _))
            {
                defaults.Remove(ButtonStyleKey);
            }
            resources.MergedDictionaries.Add(defaults);
        }
    }
}