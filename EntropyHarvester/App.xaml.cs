using CommunityToolkit.Maui.Extensions;
using EntropyHarvester.Pages.Controls;

namespace EntropyHarvester
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // .NET Unhandled exceptions (non-UI threads)
            AppDomain.CurrentDomain.UnhandledException += async (s, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                {
                    await ShowExceptionPopupAsync(ex);
                }
            };

            // Unobserved task exceptions
            TaskScheduler.UnobservedTaskException += async (s, e) =>
            {
                await ShowExceptionPopupAsync(e.Exception);
                e.SetObserved();
            };
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        private static async Task ShowExceptionPopupAsync(Exception ex)
        {
            // Ensure this runs on the main thread
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await Shell.Current.ShowPopupAsync(new ExceptionPopup(ex));
            });
        }
    }
}