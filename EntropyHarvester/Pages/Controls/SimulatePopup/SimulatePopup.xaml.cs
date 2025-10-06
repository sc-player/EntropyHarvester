using CommunityToolkit.Maui.Views;
using EntropyHarvester.Code;

namespace EntropyHarvester.Pages.Controls.SimulatePopup;

public partial class SimulatePopup : Popup
{
    private readonly IDispatcherTimer _timer;
    private readonly SimulatePopupModel _model;

    public SimulatePopup(TimeSpan startingTimeSpan, GameMain main)
	{
		InitializeComponent();

        _model = new(startingTimeSpan, main);
        BindingContext = _model;

        _model.SimulationEnded += Close;

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(0.5);
        _timer.Tick += Simulate;

        _timer.Start();
    }

    private async void Close(object? sender, EventArgs e)
    {
        _timer.Stop();
        _timer.Tick -= Simulate;
        await CloseAsync();
    }

    private void Simulate(object? s, EventArgs e)
    {
        _model.Simulate();
    }
}