using CommunityToolkit.Mvvm.ComponentModel;
using EntropyHarvester.Code;
using EntropyHarvester.Pages.Models;

namespace EntropyHarvester.Pages.Controls.SimulatePopup
{
    public partial class SimulatePopupModel(TimeSpan startingTimeSpan, GameMain main) : ObservableObject
    {
        private const string BASE_TITLE = "Simulating";
        private const int MAX_DOTS = 3;
        private const int SIMULATION_DIVISOR = 15; 

        private readonly GameMain _main = main;
        private readonly TimeSpan _totalTimeSpan = startingTimeSpan;

        [ObservableProperty]
        public partial string Title { get; set; } = BASE_TITLE;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(SimulationTimeDisplay))]
        [NotifyPropertyChangedFor(nameof(Progress))]
        public partial TimeSpan SimulationTimeSpanLeft { get; set; } = startingTimeSpan;

        [ObservableProperty]
        public partial double Speed { get; set; } = .5;

        public string SimulationTimeDisplay => $"{SimulationTimeSpanLeft:hh\\:mm\\:ss}" + 
            (SimulationTimeSpanLeft.TotalDays >= 1 ? $" ({(int)SimulationTimeSpanLeft.TotalDays} Days)" : "") + " / " + TotalTimeSpan;

        public string TotalTimeSpan => $"{_totalTimeSpan:hh\\:mm\\:ss}" + (_totalTimeSpan.TotalDays > 0 ? $" ({(int)_totalTimeSpan.TotalDays} Days)" : "");

        public double Progress => (_totalTimeSpan - SimulationTimeSpanLeft).TotalSeconds / _totalTimeSpan.TotalSeconds;

        public void Simulate()
        {
            Title = Title.Length >= BASE_TITLE.Length + MAX_DOTS ? BASE_TITLE : Title + ".";

            TimeSpan dt = _totalTimeSpan.Divide(SIMULATION_DIVISOR / Speed);

            TimeSpan timeLeft = SimulationTimeSpanLeft - dt;

            if (timeLeft <= TimeSpan.Zero)
            {
                OnSimulationEnded();
            }

            _main.Tick(dt.TotalSeconds);
            SimulationTimeSpanLeft = timeLeft + TimeSpan.FromSeconds(0.5);
        }

        public Command SkipCommand => new(OnSimulationEnded);

        private async void OnSimulationEnded()
        {
            await _main.Loop(SimulationTimeSpanLeft.TotalSeconds);
            SimulationEnded?.Invoke(this, EventArgs.Empty);
        }

        public delegate void SimulationEndedEventHandler(object sender, EventArgs e);
        public event EventHandler? SimulationEnded;
    }
}
