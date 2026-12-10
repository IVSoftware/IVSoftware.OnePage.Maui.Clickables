using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using Microsoft.UI.Xaml;
using Microsoft.UI.Windowing;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace IVSoftware.OnePage.Maui.OPClickableStack.Demo.WinUI
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : MauiWinUIApplication
    {
        public App()
        {
            InitializeComponent();
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

        /// <summary>
        /// Centers a DPI-scaled 360 × 640 client viewport on the window's display.
        /// </summary>
        internal static void InitializeWindowPlacement(Microsoft.UI.Xaml.Window window)
        {
            QueueInitialActivationRefresh(window);
            window.Activate();

            IntPtr hWnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
            var winId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd);
            var display = DisplayArea.GetFromWindowId(winId, DisplayAreaFallback.Primary);
            var appWindow = AppWindow.GetFromWindowId(winId);
            var workArea = display.WorkArea;
            const int viewportWidth = 360;
            const int viewportHeight = 640;

            var scale = GetDpiForWindow(hWnd) / (double)USER_DEFAULT_SCREEN_DPI;
            if (scale <= 0)
                scale = 1;

            // MAUI uses device-independent units; AppWindow uses physical pixels.
            var clientWidth = (int)Math.Round(viewportWidth * scale);
            var clientHeight = (int)Math.Round(viewportHeight * scale);

            appWindow.ResizeClient(new(clientWidth, clientHeight));
            appWindow.Move(new(
                workArea.X + (workArea.Width - appWindow.Size.Width) / 2,
                workArea.Y + (workArea.Height - appWindow.Size.Height) / 2));
            appWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "appicon.ico"));
        }

        /// <summary>
        /// Refreshes loaded Windows content once after its first settled activation.
        /// </summary>
        private static void QueueInitialActivationRefresh(Microsoft.UI.Xaml.Window window)
        {
            var isActive = false;
            var refreshQueued = false;
            FrameworkElement? pendingContent = null;
            window.Activated += OnActivated;
            window.Closed += OnClosed;

            void OnActivated(object sender, WindowActivatedEventArgs args)
            {
                isActive = args.WindowActivationState != WindowActivationState.Deactivated;
                if (isActive)
                {
                    QueueRefresh();
                }
            }

            void QueueRefresh()
            {
                if (!refreshQueued)
                {
                    refreshQueued = window.DispatcherQueue.TryEnqueue(
                        Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, Refresh);
                }
            }

            void Refresh()
            {
                refreshQueued = false;
                if (!isActive || window.Content is not FrameworkElement content)
                {
                    return;
                }

                if (!content.IsLoaded)
                {
                    if (pendingContent is null)
                    {
                        pendingContent = content;
                        content.Loaded += OnContentLoaded;
                    }
                    return;
                }

                Detach();
                content.InvalidateArrange();
                content.UpdateLayout();
            }

            void OnContentLoaded(object sender, RoutedEventArgs args)
            {
                if (isActive)
                {
                    QueueRefresh();
                }
            }

            void OnClosed(object sender, WindowEventArgs args)
            {
                isActive = false;
                Detach();
            }

            void Detach()
            {
                window.Activated -= OnActivated;
                window.Closed -= OnClosed;
                if (pendingContent is not null)
                {
                    pendingContent.Loaded -= OnContentLoaded;
                    pendingContent = null;
                }
            }
        }

        private const int USER_DEFAULT_SCREEN_DPI = 96;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr window);
    }

}
