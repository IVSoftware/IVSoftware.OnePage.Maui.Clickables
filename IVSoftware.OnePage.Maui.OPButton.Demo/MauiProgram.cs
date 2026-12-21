using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable.Common;
using Microsoft.Extensions.Logging;

using Microsoft.Maui.LifecycleEvents;

namespace IVSoftware.OnePage.Maui.OPButton.Demo
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseOnePage()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("onepage-icons.ttf", "onepage-icons");
                    fonts.AddFont("icon-basics.ttf", "icon-basics");
                });

#if WINDOWS
            builder.ConfigureLifecycleEvents(events => events.AddWindows(windows =>
                windows.OnWindowCreated(WinUI.App.InitializeWindowPlacement)));
#endif

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
