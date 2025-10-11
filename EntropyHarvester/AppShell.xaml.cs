using EntropyHarvester.Pages.MainPage;
using EntropyHarvester.Pages.Options;
using EntropyHarvester.Pages.Saves;

namespace EntropyHarvester
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(Saves), typeof(Saves));
            Routing.RegisterRoute(nameof(Instances), typeof(Instances));
            Routing.RegisterRoute(nameof(Options), typeof(Options));
        }
    }
}
