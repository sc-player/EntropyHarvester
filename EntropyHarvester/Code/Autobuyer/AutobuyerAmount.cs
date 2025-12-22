using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.lib.BreakEternity;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;
using Newtonsoft.Json;   

namespace EntropyHarvester.Code.Autobuyer;

public abstract class AutobuyerAmount : GameAmount
{
    public bool AutobuyerCreated { get; set; } = false;
    public bool AutobuyerEnabled { get; set; } = false;

    public override bool IsChildrenVisible => AutobuyerCreated;

    public BigDouble TimeSinceLastBought { get; set; } = BigDouble.dZero;

    [JsonIgnore]
    public abstract GameAmount AmountToBuy { get; }

    public abstract BigDouble CalculateRate(GameStateContainer state);

    public virtual BigDouble GetBulkBuyAmount(GameStateContainer state) => BigDouble.fromDouble(1);

    public override UpgradeTemplateModel.UpgradeState GetUpgradeBGState(GameStateContainer state) => AutobuyerCreated ? 
        (AutobuyerEnabled ? UpgradeTemplateModel.UpgradeState.AutobuyerEnabled : UpgradeTemplateModel.UpgradeState.AutobuyerDisabled) : 
        (state.Resources.CanSpendResources(CalculateCost(state)) ? UpgradeTemplateModel.UpgradeState.CanAfford : UpgradeTemplateModel.UpgradeState.CantAfford);

    public override bool ButtonClicked(GameStateContainer state)
    {
        if (!AutobuyerCreated)
        {
            if (!base.ButtonClicked(state))
            {
                return false;
            }
            AutobuyerCreated = true;
            AutobuyerEnabled = true;
            TimeSinceLastBought = CalculateRate(state);
            return true;
        }
        else if (!AutobuyerEnabled)
        {
            TimeSinceLastBought = BigDouble.min(CalculateRate(state), TimeSinceLastBought);
        }
        AutobuyerEnabled = !AutobuyerEnabled;
        return false;
    }

    public void AutoBuy(GameStateContainer state, double dt)
    {
        TimeSinceLastBought += dt;                         
        if (AutobuyerCreated && AutobuyerEnabled)
        {
            BigDouble times = (TimeSinceLastBought / CalculateRate(state)).floor();
            if (times > 0 && state.Resources.CanSpendResources(CalculateCost(state)))
            {
                AmountToBuy.BulkBuy(state, times.times(GetBulkBuyAmount(state)));
                TimeSinceLastBought = BigDouble.dZero;
            }
        }
    }
}
