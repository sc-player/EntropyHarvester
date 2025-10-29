using CommunityToolkit.Mvvm.ComponentModel;
using EntropyHarvester.Code.Gamedata;

namespace EntropyHarvester.Pages.MainPage.Upgrades.Template;

public partial class PrestigeTemplateModel : ObservableObject
{
    public readonly string Key;
    
    public UpgradeTemplateModel BaseUpgrade { get; set; }

    public bool Enabled => BaseUpgrade.Enabled;

    public PrestigeTemplateModel(GameStateContainer state, string key)
    {
        Key = key;
        BaseUpgrade = state
            .Prestiges[Key]
            .GetUpgrades(state, this);
    }

    public void UpdateUpgradeTemplates()
    {
        foreach(UpgradeTemplateModel u in BaseUpgrade)
        {
            u.UpdateTemplateValues();
        }
    }

    internal void DisableUpgrade(string key)
    {
        BaseUpgrade.FirstOrDefault(u => u.Key == key)?.Enabled = false;
    }
}
