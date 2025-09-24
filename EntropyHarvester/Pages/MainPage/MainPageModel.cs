using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.MainPage.Templates;
using EntropyHarvester.Pages.Models;
using EntropyHarvester.Pages.Models.ReusableControls;
using EntropyHarvester.Pages.Options;
using EntropyHarvester.Pages.Saves;
using System.Collections.ObjectModel;

namespace EntropyHarvester.MainPage
{
    public partial class MainPageModel : BaseModel
    {
        public static List<string> Buttons =
        [
            SymbioteAmount.KEY,
            SymbioteAutobuyerAmount.KEY,
            SymbioteAutobuyerUpgradeAmount.KEY,
            MetabolismUpgradeAmount.KEY,
            BiologicalMembraneUpgradeAmount.KEY,
            GeneticDriftUpgradeAmount.KEY,
            PreviousGenerationsUpgradeAmount.KEY,
            AdvGeneticCodeUpgradeAmount.KEY,
            PunnetSquareUpgradeAmount.KEY
        ];


        private string _resourceDisplayString = "";
        public string ResourceDisplayString 
        { 
            get => _resourceDisplayString;
            set
            {
                if (_resourceDisplayString != value)
                {
                    _resourceDisplayString = value;
                    OnPropertyChanged();
                }
            }
        }
        public ObservableCollection<TabItem> Tabs =>
        [
            new TabItem("Protean Life",GoToPrestige),
            new TabItem("Instances", GoToLoadPage),
            new TabItem("Options", GoToOptionsPage),
            new TabItem("Exit", Exit)
        ];

        private List<UpgradeTemplate> Upgrades { get; set; } = [];
        public ObservableCollection<UpgradeTemplate> EnabledUpgrades { get; set; } = [];

        public Command GoToPrestige => new(() =>
        {
            
        });

        public Command GoToLoadPage => new(async () =>
        {
            await Shell.Current.GoToAsync(nameof(Instances), true);
        });

        public Command GoToOptionsPage => new(async () =>
        {
            await Shell.Current.GoToAsync(nameof(Options), true);
        });

        private Command? _exitCommand;
        public Command Exit => _exitCommand ??= new Command(() => Application.Current?.Quit());

        public void InitializeUpgrades(GameStateContainer state)
        {
            EnabledUpgrades.Clear();
            IEnumerable<GameAmount> buttons = Buttons.Select(state.GetGameAmountByKey);
            Upgrades = [.. buttons.Select(b => new UpgradeTemplate(b, state))];

            List<string> enabledKeys = [.. buttons.Where(b => b.Enabled).Select(b => b.Key)];
            foreach (UpgradeTemplate u in Upgrades.Where(b => enabledKeys.Contains(b.Key)))
            {
                EnabledUpgrades.Add(u);
            }
        }

        public void EnableUpgrade(string key)
        {
            UpgradeTemplate? template = Upgrades?.FirstOrDefault(u => u.Key == key);
            if(template == null) 
            { 
                return; 
            }
            EnabledUpgrades?.Add(template);
            template.Enable(true);
        }

        public void DisableUpgrade(string key)
        {
            UpgradeTemplate template = EnabledUpgrades.First(u => u.Key == key);
            EnabledUpgrades.Remove(template);
            template.Enable(false);
        }

        public void UpdateUpgradeTemplates()
        {
            foreach(UpgradeTemplate template in Upgrades)
            {
                template.UpdateTemplateValues();
                if (!EnabledUpgrades.Any(u => u.Key == template.Key))
                {
                    if (template.CheckEnableTrigger())
                    {
                        EnableUpgrade(template.Key);
                    }
                }
                else
                {
                    if (template.CheckDisableTrigger())
                    {
                        DisableUpgrade(template.Key);
                    }
                }
            }
        }
    }
}
