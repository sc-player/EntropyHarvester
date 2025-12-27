using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.lib.BreakEternity;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Gamedata;

public abstract class GameAmount
{
    [JsonIgnore]
    public abstract string Name { get; }
    [JsonIgnore]
    public abstract string Key { get; }
    [JsonIgnore]
    public abstract string Description { get; }
    [JsonIgnore]
    public virtual PrestigeAmount? Prestige { get; }

    public virtual bool IsVisible { get; set; } = false;

    [JsonIgnore]
    public abstract bool IsChildrenVisible { get; }

    public abstract UpgradeTemplateModel.UpgradeState GetUpgradeBGState(GameStateContainer state);
    public abstract ResourceList CalculateCost(GameStateContainer state);

    public virtual bool ButtonClicked(GameStateContainer state)
    {
        if (state.Resources.CanSpendResources(CalculateCost(state)))
        {
            state.Resources.ChangeAmount(CalculateCost(state));
            Prestige?.ActivatePrestige(state);
            return true;
        }
        return false;
    }

    public virtual void InitGameState(GameStateContainer state) { }
    public virtual bool ShowCost(GameStateContainer state) => true;

    public virtual BigDouble BulkBuy(GameStateContainer state, BigDouble maxAmount)
    {
        ResourceList singleCost = CalculateCost(state);
        ResourceList totalCost = CalculateCost(state).Multiplier(maxAmount);

        if(Prestige != null)
        {
            state.Resources.ChangeAmount(singleCost);
            return BigDouble.dOne;
        }
        else if (state.Resources.CanSpendResources(totalCost))
        {
            state.Resources.ChangeAmount(totalCost);
            return maxAmount;
        }
        else
        {
            BigDouble affordable = state.Resources.ToResourceList().MinTimesAffordable(singleCost);
            state.Resources.ChangeAmount(singleCost.Multiplier(affordable));
            return affordable;
        }
    }
}