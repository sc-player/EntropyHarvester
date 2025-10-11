using CommunityToolkit.Mvvm.ComponentModel;
using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;
using System.Collections.ObjectModel;

namespace EntropyHarvester.Pages.MainPage.Upgrades
{
    public partial class UpgradePageModel : ObservableObject
    {
        private static readonly List<string> Buttons =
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

        [ObservableProperty]
        public partial string ResourceDisplayString { get; set; } = "";

        private List<UpgradeTemplate> Upgrades { get; set; } = [];
        public ObservableCollection<UpgradeTemplate> EnabledUpgrades { get; set; } = [];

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
        public void UpdateModel(GameStateContainer state)
        {
            ResourceDisplayString = state.Resources.Display();
            UpdateUpgradeTemplates();
        }

        public void EnableUpgrade(string key)
        {
            UpgradeTemplate? template = Upgrades?.FirstOrDefault(u => u.Key == key);
            if (template == null)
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
            foreach (UpgradeTemplate template in Upgrades)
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