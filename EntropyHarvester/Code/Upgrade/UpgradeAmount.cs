using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.lib.BreakEternity;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade;

public abstract class UpgradeAmount : GameAmount
{
    public BigDouble Level { get; set; }

    public override bool IsChildrenVisible => Level > 0;

    public override bool ShowCost(GameStateContainer state) => !IsMaxLevel(state);

    public override bool ButtonClicked(GameStateContainer state)
    {
        if (IsMaxLevel(state) || !base.ButtonClicked(state))
        {
            return false;
        }
        Level++;
        return true;
    }

    public virtual bool IsMaxLevel(GameStateContainer state)
    {
        return Level >= GetMaxLevel(state);
    }

    public virtual BigDouble GetMaxLevel(GameStateContainer state)
    {
        return BigDouble.dInf;
    }

    public abstract BigDouble GetMultiplier(GameStateContainer state);

    public override UpgradeTemplateModel.UpgradeState GetUpgradeBGState(GameStateContainer state) => 
        IsMaxLevel(state) ? UpgradeTemplateModel.UpgradeState.MaxLevel :
            (state.Resources.CanSpendResources(CalculateCost(state)) ? UpgradeTemplateModel.UpgradeState.CanAfford : UpgradeTemplateModel.UpgradeState.CantAfford);

    public override BigDouble BulkBuy(GameStateContainer state, BigDouble maxAmount)
    {
        for(BigDouble i = BigDouble.dZero; i < maxAmount; i += BigDouble.dOne)
        {
            if (!ButtonClicked(state))
            {
                return i;
            }
        }
        return BigDouble.dZero;
    }

    protected BigDouble GetSoftCap(BigDouble amt) => 
        Level > 200 ? amt.pow(BigDouble.dOne + (Level - 200) / 1000) : BigDouble.dOne;
}