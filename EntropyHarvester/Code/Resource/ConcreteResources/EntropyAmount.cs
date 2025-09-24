using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.lib.BreakEternity;

namespace EntropyHarvester.Code.Resource.ConcreteResources
{
    public class EntropyAmount(BigDouble amount = default) : ResourceAmount(amount)
    {
        public const string KEY = "Entropy";
        public override string Name => KEY;
        protected override string DisplayNamePlural => Name;
        public override string Key => KEY;
        public override double DecimalPlaces => 2;
        public override string Description => "Entropy";
        public override bool Enabled { get; set; } = true;

        public override void CalculateResourceGain(GameStateContainer state, double dt)
        {
            BigDouble multiplier = (state.Upgrades[MetabolismUpgradeAmount.KEY].GetMultiplier(state) *
                state.Upgrades[BiologicalMembraneUpgradeAmount.KEY].GetMultiplier(state) *
                state.Upgrades[GeneticDriftUpgradeAmount.KEY].GetMultiplier(state)
                ).pow(state.Upgrades[PunnetSquareUpgradeAmount.KEY].GetMultiplier(state));
            Amount += state.Resources[SymbioteAmount.KEY].Amount * 
                multiplier *
                dt;
        }

        public override void CheckAmountEvents()
        {
            
        }

        protected override ResourceList CalculateResourceBought(GameStateContainer state)
        {
            throw new NotImplementedException();
        }

        public override ResourceList CalculateCost(GameStateContainer state)
        {
            throw new NotImplementedException();
        }
    }
}
