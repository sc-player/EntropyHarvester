using EntropyHarvester.Code;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.IO;
using EntropyHarvester.Pages.Saves;

namespace EntropyHarvester.MainPage
{
    [QueryProperty(nameof(LoadFileName), "LoadFileName")]
    public partial class MainPage : ContentPage
    {
        public string? LoadFileName { get; set; }

        public readonly MainPageModel Model = new();

        private GameMain? _main;

        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            FileInfo? lastFile = GameStateLoader.GetSaveFiles().FirstOrDefault();

            if (lastFile == null)
            {
                await Task.Delay(100);
                await Shell.Current.GoToAsync(nameof(Saves), true);
                return;
            }

            string fileName = LoadFileName ?? Path.GetFileNameWithoutExtension(lastFile.Name);

            if (_main == null || _main._saveFileName != LoadFileName)
            {
                Load(fileName);
            }
        }

        private void Load(string lastFile)
        {
            _main = new GameMain(Model, lastFile);
            BindingContext = Model;

            var timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromMilliseconds(5);
            timer.Tick += async (s, e) => await _main.Loop();

            _main.RestartTimer();
            timer.Start();
        }
    }
}
