using CommunityToolkit.Mvvm.ComponentModel;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;

namespace EntropyHarvester.Pages.MainPage.Upgrades.Template;

public partial class PrestigeTemplateModel : ObservableObject
{
    public readonly string Key;
    
    public UpgradeTemplateModel BaseUpgrade { get; set; }

    public PrestigeAmount? NextPrestige { get; set; }

    public PrestigeTemplateModel(GameStateContainer state, string key)
    {
        PrestigeAmount thisPrestige = state.Prestiges[key];
        Key = key;

        BaseUpgrade = thisPrestige.GetUpgrades(state, this);
        BaseUpgrade.Enabled = true;

        if (thisPrestige.NextPrestige is not null)
        {
            NextPrestige = state.Prestiges[thisPrestige.NextPrestige];
        }

    }

    public void UpdateUpgradeTemplates()
    {
        foreach(UpgradeTemplateModel u in BaseUpgrade)
        {
            u.UpdateTemplateValues();
        }
    }
}
