using CommunityToolkit.Mvvm.ComponentModel;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Pages.MainPage.Nav;
using EntropyHarvester.Pages.MainPage.Upgrades;

namespace EntropyHarvester.Pages.MainPage;

public partial class MainPageModel(MainNavModel nav, UpgradePageModel upg) : ObservableObject
{
    [ObservableProperty]
    public partial string ResourceDisplayString { get; set; } = "";

    private readonly MainNavModel _navModel = nav;
    public MainNavModel NavModel => _navModel;

    private readonly UpgradePageModel _upgradeModel = upg;
    public UpgradePageModel UpgradeModel => _upgradeModel;

    public void UpdateModel(GameStateContainer state)
    {
        ResourceDisplayString = state.Resources.Display();
        UpgradeModel.UpdateUpgradeTemplates(state);
    }
}
