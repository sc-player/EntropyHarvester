using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.lib.BreakEternity;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;
using System.Text.Json.Serialization;

namespace EntropyHarvester.Code.Autobuyer
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(SymbioteAutobuyerAmount), "SymbioteAutobuyerAmount")]
    public abstract class AutobuyerAmount : GameAmount
    {
        public bool AutobuyerCreated { get; set; } = false;
        public bool AutobuyerEnabled { get; set; } = false;

        public BigDouble TimeSinceLastBought { get; set; } = BigDouble.dZero;

        [JsonIgnore]
        public abstract GameAmount AmountToBuy { get; }

        public abstract BigDouble CalculateRate(GameStateContainer state);

        public override UpgradeTemplate.UpgradeState GetUpgradeBGState(GameStateContainer state) => AutobuyerCreated ? 
            (AutobuyerEnabled ? UpgradeTemplate.UpgradeState.AutobuyerEnabled : UpgradeTemplate.UpgradeState.AutobuyerDisabled) : 
            (state.Resources.CanSpendResources(CalculateCost(state)) ? UpgradeTemplate.UpgradeState.CanAfford : UpgradeTemplate.UpgradeState.CantAfford);

        public override bool ButtonClicked(GameStateContainer state)
        {
            if (!AutobuyerCreated)
            {
                if (!base.ButtonClicked(state))
                {
                    return false;
                }
                AutobuyerCreated = true;
                TimeSinceLastBought = CalculateRate(state);
            }
            else if (!AutobuyerEnabled)
            {
                TimeSinceLastBought = BigDouble.min(CalculateRate(state), TimeSinceLastBought);
            }
            AutobuyerEnabled = !AutobuyerEnabled;
            return true;
        }

        public void AutoBuy(GameStateContainer state, double dt)
        {
            TimeSinceLastBought += dt;                         
            if (AutobuyerCreated && AutobuyerEnabled)
            {
                BigDouble times = (TimeSinceLastBought / CalculateRate(state)).floor();
                if (times > 0 && state.Resources.CanSpendResources(CalculateCost(state)))
                {
                    AmountToBuy.BulkBuy(state, times);
                    TimeSinceLastBought = BigDouble.dZero;
                }
            }
        }
    }
}
