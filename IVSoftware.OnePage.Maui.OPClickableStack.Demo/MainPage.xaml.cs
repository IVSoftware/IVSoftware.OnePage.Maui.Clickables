using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Demo.ClickableStack;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.Portable;
using System.Diagnostics;

namespace IVSoftware.OnePage.Maui.OPClickableStack.Demo
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            Loaded += AttachModel;
            _ = InitAsync();
#if DEBUG
            if (Environment.GetEnvironmentVariable("ONEPAGE_VERIFY_CAPTION_REPORT") is { Length: > 0 } captionReport)
            {
                Loaded += (_, _) => VerifyCaptions(captionReport);
            }
            if (Environment.GetEnvironmentVariable("ONEPAGE_VERIFY_FONT_REPORT") is { Length: > 0 } reportPath)
            {
                Loaded += (_, _) => VerifyFontFamily(reportPath);
            }
#endif
        }

        private void AttachModel(object? sender, EventArgs e)
        {
            Loaded -= AttachModel;
            Framework.Model.Add(ModalStack.XOP);
            Framework.Model.Add(CommandStack.XOP);
            Framework.Model.Add(DemoStack.XOP);
        }

        private async Task InitAsync()
        {
            await GlyphProvider.BoostCache();
#if DEBUG
            // Generate one enum definition per config.json discovered in the assembly.
            // Many apps have more than one font kit, and multiple bundles will produce multiple enums.
            string[] prototypes = await GlyphProvider.CreateEnumPrototypes();

            Debug.Assert(
                prototypes.Any(),
                "You should also see prototypes for any additional config.json files " +
                "that you've marked as Embedded Resource. (Note: in WPF, this must be " +
                "EmbeddedResource - not Resource - for discovery to work.)"
            );

            var enumsGen =
                string.Join(
                    $"{Environment.NewLine}{Environment.NewLine}",
                    prototypes);

            { } // < Set a debug break HERE to copy the `enumsGen` from text visualizer to your code.
#endif
        }

        new MainPageBindingContext BindingContext => (MainPageBindingContext)base.BindingContext;
    }
}
