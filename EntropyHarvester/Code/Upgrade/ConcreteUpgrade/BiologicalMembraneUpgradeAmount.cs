using EntropyHarvester.Code.Events;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EntropyHarvester.Code.Upgrade.ConcreteUpgrade
{
    public class BiologicalMembraneUpgradeAmount : UpgradeAmount
    {
        public const string KEY = "Biological Membrane";
        public override string Name => KEY;
        public override string Key => KEY;
        public override string Description => "Double Symbiote Entropy Production";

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
                Key = MetabolismUpgradeAmount.KEY,
                UpgradeLevel = 1
            };
        }

        public override ResourceList CalculateCost(GameStateContainer state)
        {
            return new(new Dictionary<string, ResourceAmount>()
            {
                { EntropyAmount.KEY, new EntropyAmount(BigDouble.fromDouble(1.5e4)).Multiplier(BigDouble.fromDouble(20).pow(Level)) }
            });
        }

        public override BigDouble GetMultiplier(GameStateContainer state)
        {
            return Math.Pow(2, Level);
        }
    }
}
