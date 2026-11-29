using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.Portable;
using System.Diagnostics;

namespace IVSoftware.OnePage.Maui.Clickables.Demo;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        // Optionally: warms the glyph lookup/cache.
        _ = GlyphProvider.WaitAsync();
    }

    private void OnPressed(object sender, EventArgs e) => Status.Text = $"{nameof(IOnePageClickable.Pressed)}";

    private void OnLongPressed(object sender, EventArgs e) => Status.Text = $"{nameof(IOnePageClickable.LongPressed)}";

    private void OnReleased(object sender, EventArgs e) => Status.Text = $"{nameof(IOnePageClickable.Released)}";
}
