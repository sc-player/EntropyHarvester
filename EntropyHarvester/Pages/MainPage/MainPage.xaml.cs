using CommunityToolkit.Maui.Extensions;
using EntropyHarvester.Code;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.IO;
using EntropyHarvester.Pages.Controls.SimulatePopup;
using EntropyHarvester.Pages.Saves;

namespace EntropyHarvester.MainPage
{
    public partial class MainPage : ContentPage
    {
        private static TimeSpan MIN_TIME_TO_SIMULATE => TimeSpan.FromMinutes(1);

        public readonly MainPageModel Model = new();

        private GameMain? _main;

        private readonly IDispatcherTimer _timer;

        public MainPage()
        {
            InitializeComponent();
            BindingContext = Model;

            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(5);
        }

        private async void Loop(object? sender, EventArgs e)
        {
            if (_main != null)
            {
                await _main.Loop();
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            SaveFile? lastFile = GameStateLoader.GetSaveFiles().FirstOrDefault();

            if (lastFile == null)
            {
                await Task.Delay(100);
                await Shell.Current.GoToAsync(nameof(Saves), true);
                return;
            }

            if (_main == null || _main._saveFileName != lastFile.SaveName)
            {
                _main = new GameMain(Model, lastFile.SaveName);
            }

            TimeSpan timeToSimulate = lastFile.GetTimeSinceLastLoad();

            if (timeToSimulate > MIN_TIME_TO_SIMULATE)
            {
                await this.ShowPopupAsync(new SimulatePopup(timeToSimulate, _main));
            }
            else
            {
                _main.Tick(timeToSimulate.TotalSeconds);
            }

            _main.RestartTimer();
            _timer.Tick += Loop;
            _timer.Start();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _timer.Stop();
            _timer.Tick -= Loop;
        }
    }
}
