using CommunityToolkit.Mvvm.ComponentModel;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;

namespace EntropyHarvester.Pages.MainPage.Upgrades.Template;

public partial class PrestigeTemplateModel : ObservableObject
{
    public readonly string Key;
    
    public UpgradeTemplateModel BaseUpgrade { get; set; }

    public PrestigeAmount? NextPrestige { get; set; }

    public bool Enabled => BaseUpgrade.Enabled;

    public PrestigeTemplateModel(GameStateContainer state, string key)
    {
        Key = key;
        BaseUpgrade = state
            .Prestiges[Key]
            .GetUpgrades(state, this);
        NextPrestige = state.Prestiges.FirstOrDefault(p => p.PreviousPrestige?.Key == Key);
        BaseUpgrade.Enabled = state.Prestiges[key].IsVisible;
    }

    public void UpdateUpgradeTemplates()
    {
        foreach(UpgradeTemplateModel u in BaseUpgrade)
        {
            u.UpdateTemplateValues();
        }
    }
}
