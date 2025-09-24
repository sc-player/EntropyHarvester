using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.lib.BreakEternity;
using EntropyHarvester.MainPage.Templates;
using System.Text.Json.Serialization;

namespace EntropyHarvester.Code.Autobuyer
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(SymbioteAutobuyerAmount), "SymbioteAutobuyerAmount")]
    public abstract class AutobuyerAmount : GameAmount
    {
        public bool AutobuyerCreated { get; set; } = false;
        public bool AutobuyerEnabled { get; set; } = false;
        public DateTime LastBought { get; set; }

        [JsonIgnore]
        public abstract GameAmount AmountToBuy { get; }

        public abstract BigDouble CalculateRate(GameStateContainer state);
        public override bool ShowCost() => !AutobuyerCreated;

        public override UpgradeTemplate.UpgradeState GetUpgradeBGState(GameStateContainer state)
        {
            return AutobuyerCreated ? (
                AutobuyerEnabled ?
                    UpgradeTemplate.UpgradeState.AutobuyerEnabled :
                    UpgradeTemplate.UpgradeState.AutobuyerDisabled
                    ) : (
                        state.Resources.CanSpendResources(CalculateCost(state)) ?
                            UpgradeTemplate.UpgradeState.CanAfford :
                            UpgradeTemplate.UpgradeState.CantAfford);
        }

        public override bool ButtonClicked(GameStateContainer state)
        {
            if (!AutobuyerCreated)
            {
                if (!base.ButtonClicked(state))
                {
                    return false;
                }
                AutobuyerCreated = true;
            }
            AutobuyerEnabled = !AutobuyerEnabled;
            return true;
        }

        public void AutoBuy(GameStateContainer state, double dt)
        {
            DateTime now = DateTime.Now;
            if ((now - LastBought).TotalSeconds > CalculateRate(state))
            {
                if (AmountToBuy.ButtonClicked(state))
                {
                    LastBought = now;
                }
            }
        }
    }
}
