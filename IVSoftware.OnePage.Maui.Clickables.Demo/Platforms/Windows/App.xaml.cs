using Microsoft.UI.Windowing;
using Windows.Graphics;

namespace IVSoftware.OnePage.Maui.Clickables.Demo.WinUI;

public partial class App : MauiWinUIApplication
{
    public App()
    {
        InitializeComponent();
    }

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

    /// <summary>
    /// Matches the Prisma demo's 390 × 700 client size plus its native frame.
    /// </summary>
    internal static void InitializeWindowPlacement(Microsoft.UI.Xaml.Window window)
    {
        var appWindow = window.AppWindow;
        var display = DisplayArea.GetFromWindowId(appWindow.Id, DisplayAreaFallback.Primary);
        var workArea = display.WorkArea;
        var dpi = GetDpiForWindow(WinRT.Interop.WindowNative.GetWindowHandle(window));
        // WinForms specifies its client size in pixels. Add the standard Windows
        // resize frame and caption rather than scaling the client size a second time.
        var frameWidth = GetSystemMetricsForDpi(32, dpi) + GetSystemMetricsForDpi(92, dpi);
        var frameHeight = GetSystemMetricsForDpi(33, dpi) + GetSystemMetricsForDpi(92, dpi);
        var captionHeight = GetSystemMetricsForDpi(4, dpi);
        var width = Math.Min(390 + 2 * frameWidth, workArea.Width);
        var height = Math.Min(700 + 2 * frameHeight + captionHeight, workArea.Height);

        appWindow.MoveAndResize(new RectInt32(
            workArea.X + (workArea.Width - width) / 2,
            workArea.Y + (workArea.Height - height) / 2,
            width, height));
        appWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "appicon.ico"));
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(IntPtr window);

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern int GetSystemMetricsForDpi(int index, uint dpi);
}
