using CommunityToolkit.Mvvm.ComponentModel;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;
using EntropyHarvester.Pages.Models.ReusableControls;
using System.Collections.ObjectModel;

namespace EntropyHarvester.Pages.MainPage.Upgrades;

public partial class UpgradePageModel : ObservableObject
{
    private readonly List<string> _prestiges = [
        CellTreePrestige.KEY,  
        ComplexLifePrestige.KEY,
    ];

    public ObservableCollection<PrestigeTemplateModel> EnabledTemplates { get; set; } = [];

    public void UpdateUpgradeTemplates(GameStateContainer state)
    {
        foreach (string template in _prestiges.Where(p => state.Prestiges[p].IsVisible))
        {
            PrestigeTemplateModel prestige = EnabledTemplates.FirstOrDefault(t => t.Key == template) ?? 
                AddNewPrestigeTemplate(state, template);

            prestige.UpdateUpgradeTemplates();
        }
    }

    private PrestigeTemplateModel AddNewPrestigeTemplate(GameStateContainer state, string key)
    {
        PrestigeTemplateModel template = new (state, key);
        EnabledTemplates.Add(template);
        return template;
    }
}