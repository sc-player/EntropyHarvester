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
    public class PunnetSquareUpgradeAmount : UpgradeAmount
    {
        public const string KEY = "Punnet Square";
        public override string Name => KEY;
        public override string Key => KEY;
        public override string Description => "Entropy gain is squared";

        private PrestigeAmount? _prestige;
        [JsonIgnore]
        public override PrestigeAmount? Prestige => _prestige;

        public PunnetSquareUpgradeAmount()
        {
            MaxLevel = 1;
        }

        public override void InitGameState(GameStateContainer state)
        {
            _prestige = state.Prestiges[CellTreePrestige.KEY];
        }

        public override UpgradeEnabledEvent? GetEnableEvent()
        {
            return new UpgradeEnabledEvent()
            {
                Key = AdvGeneticCodeUpgradeAmount.KEY,
                UpgradeLevel = 1
            };
        }

        public override ResourceList CalculateCost(GameStateContainer state)
        {
            return new(new Dictionary<string, ResourceAmount>()
            {
                { EntropyAmount.KEY, new EntropyAmount(BigDouble.fromDouble(1e15)) }
            });
        }

        public override BigDouble GetMultiplier(GameStateContainer state)
        {
            return BigDouble.fromDouble(Level > 0 ? 2 : 1);
        }
    }
}
