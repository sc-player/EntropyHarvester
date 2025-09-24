using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;

namespace EntropyHarvester
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
//                .ConfigureLifecycleEvents(lifecycle =>
//                {
//#if WINDOWS
//                    lifecycle.AddWindows(windowsLifecycleBuilder =>
//                    {
//                        windowsLifecycleBuilder.OnWindowCreated(window =>
//                        {
//                            var presenter = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(
//                                Microsoft.UI.Win32Interop.GetWindowIdFromWindow(
//                                    WinRT.Interop.WindowNative.GetWindowHandle(window)));

//                            presenter.SetPresenter(Microsoft.UI.Windowing.AppWindowPresenterKind.FullScreen);
//                        });
//                    });
//#endif
//                })
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            return builder.Build();
        }
    }
}
