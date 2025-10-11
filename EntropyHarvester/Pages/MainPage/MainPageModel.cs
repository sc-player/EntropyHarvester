using CommunityToolkit.Mvvm.ComponentModel;
using EntropyHarvester.Pages.MainPage.Nav;
using EntropyHarvester.Pages.MainPage.Upgrades;

namespace EntropyHarvester.Pages.MainPage
{
    public partial class MainPageModel(MainNavModel nav, UpgradePageModel upg) : ObservableObject
    {
        private readonly MainNavModel _navModel = nav;
        public MainNavModel NavModel => _navModel;

        private readonly UpgradePageModel _upgradeModel = upg;
        public UpgradePageModel UpgradeModel => _upgradeModel;
    }
}
