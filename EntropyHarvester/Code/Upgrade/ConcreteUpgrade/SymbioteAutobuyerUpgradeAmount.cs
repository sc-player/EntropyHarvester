using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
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
    public class SymbioteAutobuyerUpgradeAmount : UpgradeAmount
    {
        public const string KEY = "Nutrient Absorption";
        public override string Name => KEY;
        public override string Key => KEY;
        public override string Description => "Double Symbiote Autobuy Speed";

        private PrestigeAmount? _prestige;
        [JsonIgnore]
        public override PrestigeAmount? Prestige => _prestige;

        public SymbioteAutobuyerUpgradeAmount()
        {
            MaxLevel = -1;
        }

        public override void InitGameState(GameStateContainer state)
        {
            _prestige = state.Prestiges[CellTreePrestige.KEY];
        }

        public override UpgradeEnabledEvent? GetEnableEvent()
        {
            return new UpgradeEnabledEvent()
            {
                Key = SymbioteAutobuyerAmount.KEY
            };
        }

        public override ResourceList CalculateCost(GameStateContainer state)
        {
            return new(new Dictionary<string, ResourceAmount>()
            {
                { EntropyAmount.KEY, new EntropyAmount(-1000).Multiplier(BigDouble.fromDouble(10).pow(Level)) }
            });
        }

        public override BigDouble GetMultiplier(GameStateContainer state)
        {
            return Math.Pow(2, Level);
        }
    }
}
