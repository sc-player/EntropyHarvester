using CommunityToolkit.Maui.Extensions;
using EntropyHarvester.Code;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.IO;
using EntropyHarvester.Pages.Controls.SimulatePopup;
using EntropyHarvester.Pages.Saves;

namespace EntropyHarvester.MainPage
{
    public partial class MainPage : ContentPage, IQueryAttributable
    {
        public string? NewSaveName { get; set; }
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

            string? fileName = lastFile?.SaveName ?? NewSaveName;

            if (fileName == null)
            {
                await Task.Delay(100);
                await Shell.Current.GoToAsync(nameof(Saves), true);
                return;
            }

            if (_main == null || _main._saveFileName != fileName)
            {
                _main = new GameMain(Model, fileName);
            }

            TimeSpan timeToSimulate = lastFile?.GetTimeSinceLastLoad() ?? TimeSpan.Zero;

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

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("NewSave", out object? q))
            {
                NewSaveName = q as string;
            }
        }
    }
}
