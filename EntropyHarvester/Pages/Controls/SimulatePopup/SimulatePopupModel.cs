using EntropyHarvester.Code;
using EntropyHarvester.Pages.Models;

namespace EntropyHarvester.Pages.Controls.SimulatePopup
{
    public partial class SimulatePopupModel(TimeSpan startingTimeSpan, GameMain main) : BaseModel
    {
        private const string BASE_TITLE = "Simulating";
        private const int MAX_DOTS = 3;
        private const int SIMULATION_DIVISOR = 15; 

        private string _title = BASE_TITLE;
        private readonly GameMain _main = main;

        public string Title
        {
            get => _title;
            set
            {
                if (_title != value)
                {
                    _title = value;
                    OnPropertyChanged();
                }
            }
        }

        private readonly TimeSpan _totalTimeSpan = startingTimeSpan;
        public string TotalTimeSpan => $"{_totalTimeSpan:hh\\:mm\\:ss}" +
            (_totalTimeSpan.TotalDays > 0 ? $" ({(int)_totalTimeSpan.TotalDays} Days)" : "");

        private TimeSpan _simulationTimeSpanLeft = startingTimeSpan;
        public TimeSpan SimulationTimeSpanLeft 
        { 
            get => _simulationTimeSpanLeft;
            private set
            {
                if (_simulationTimeSpanLeft != value)
                {
                    _simulationTimeSpanLeft = value < TimeSpan.Zero ? TimeSpan.Zero : value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(SimulationTimeDisplay));
                    OnPropertyChanged(nameof(Progress));
                }
            }
        } 

        public string SimulationTimeDisplay => $"{SimulationTimeSpanLeft:hh\\:mm\\:ss}" + 
            (SimulationTimeSpanLeft.TotalDays >= 1 ? $" ({(int)SimulationTimeSpanLeft.TotalDays} Days)" : "") + " / " + TotalTimeSpan;

        public double Progress => (_totalTimeSpan - SimulationTimeSpanLeft).TotalSeconds / _totalTimeSpan.TotalSeconds;


        private double _speed = .5;
        public double Speed 
        { 
            get => _speed;
            set
            {
                if (_speed != value)
                {
                    _speed = value;
                    OnPropertyChanged();
                }
            }
        }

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

        private void OnSimulationEnded()
        {
            _main.Tick(SimulationTimeSpanLeft.TotalSeconds);
            SimulationEnded?.Invoke(this, EventArgs.Empty);
        }

        public delegate void SimulationEndedEventHandler(object sender, EventArgs e);
        public event EventHandler? SimulationEnded;
    }
}
