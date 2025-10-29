using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.lib.BreakEternity;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade;

public abstract class UpgradeAmount : GameAmount
{
    public int Level { get; set; }
    public int MaxLevel { get; set; }

    [JsonIgnore]
    public bool LevelMaxed => MaxLevel > 0 && Level >= MaxLevel;

    public override bool IsChildrenVisible => Level > 0;

    public override bool ShowCost() => !LevelMaxed;

    public override bool ButtonClicked(GameStateContainer state)
    {
        if (LevelMaxed || !base.ButtonClicked(state))
        {
            return false;
        }
        Level++;
        return true;
    }

    public abstract BigDouble GetMultiplier(GameStateContainer state);

    public override UpgradeTemplateModel.UpgradeState GetUpgradeBGState(GameStateContainer state) => 
        LevelMaxed ? UpgradeTemplateModel.UpgradeState.MaxLevel :
            (state.Resources.CanSpendResources(CalculateCost(state)) ? UpgradeTemplateModel.UpgradeState.CanAfford : UpgradeTemplateModel.UpgradeState.CantAfford);
}