using EntropyHarvester.Pages.MainPage.Upgrades.Template;

namespace EntropyHarvester.Pages.MainPage.Upgrades;

public partial class UpgradePage : ContentView
{
    public UpgradePageModel Model => _model;
    private readonly UpgradePageModel _model = new();

    public UpgradePage()
	{
		InitializeComponent();
        BindingContext = _model;
    }
}