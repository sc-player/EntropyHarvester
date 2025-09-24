using EntropyHarvester.Code.Events;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using System.Text.Json.Serialization;

namespace EntropyHarvester.Code.Upgrade.ConcreteUpgrade
{
    public class GeneticDriftUpgradeAmount() : UpgradeAmount
    {
        public const string KEY = "Genetic Drift";
        public override string Name => KEY;
        public override string Key => KEY;
        public override string Description => "Increase Entropy Gain Based on time since last cell tree reset";

        private PrestigeAmount _prestige = new CellTreePrestige();
        [JsonIgnore]
        public override PrestigeAmount? Prestige => _prestige;

        public override void InitGameState(GameStateContainer state)
        {
            _prestige = state.Prestiges[CellTreePrestige.KEY];
        }

        public override UpgradeEnabledEvent? GetEnableEvent()
        {
            return new UpgradeEnabledEvent()
            {
                Key = BiologicalMembraneUpgradeAmount.KEY,
                UpgradeLevel = 1
            };
        }

        public override ResourceList CalculateCost(GameStateContainer state)
        {
            return new(new Dictionary<string, ResourceAmount>()
            {
                { EntropyAmount.KEY, new EntropyAmount(BigDouble.fromDouble(1e5)).Multiplier(BigDouble.fromDouble(1e3).pow(Level)) }
            });
        }

        public override BigDouble GetMultiplier(GameStateContainer state)
        {
            if(Level <= 0)
            {
                return BigDouble.fromDouble(1);
            }
            BigDouble time = state.Prestiges[CellTreePrestige.KEY].TimeInPrestige;
            return time > 0 ? BigDouble.fromDouble(1) + (time / time.pow(BigDouble.fromDouble(1) / (BigDouble.fromDouble(1) + Level))).div(BigDouble.fromDouble(10)) : 1;
        }
    }
}
