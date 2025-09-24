using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Events;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.lib.BreakEternity;

namespace EntropyHarvester.Code.Resource.ConcreteResources
{
    public class SymbioteAmount(BigDouble amount = default) : ResourceAmount(amount)
    {
        public const string KEY = "Symbiote";
        public override string Name => KEY;
        protected override string DisplayNamePlural => Name + "s";
        public override string Key => KEY;
        public override double DecimalPlaces => 0;
        public override string Description => "";
        public override bool Enabled { get; set; } = true;

        public override void CalculateResourceGain(GameStateContainer state, double dt)
        {
        }

        public override ResourceList CalculateCost(GameStateContainer state)
        {
            EntropyAmount cost = new (-10);
            if (Amount >= 1e4)
            {
                cost.ChangeAmount(-(Amount.pow(1.5)/1e4 - 100));
            }
            return new(new Dictionary<string, ResourceAmount>()
            {
                { EntropyAmount.KEY, cost }
            });
        }

        protected override ResourceList CalculateResourceBought(GameStateContainer state)
        {
            return new(new Dictionary<string, ResourceAmount>()
            {
                {Key, new SymbioteAmount(BigDouble.fromDouble(1.5).pow(BigDouble.fromDouble(state.Upgrades[AdvGeneticCodeUpgradeAmount.KEY].Level))) }
            });
        }

        public override UpgradeDisabledEvent? GetDisableEvent()
        {
            return new UpgradeDisabledEvent()
            {
                Key = SymbioteAutobuyerAmount.KEY
            };
        }
    }
}
