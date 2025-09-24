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
    public class MetabolismUpgradeAmount : UpgradeAmount
    {
        public const string KEY = "Metabolism";
        public override string Name => KEY;
        public override string Key => KEY;
        public override string Description => "Increase symbiote entropy production based on bought upgrades";

        private PrestigeAmount _prestige = new CellTreePrestige();
        [JsonIgnore]
        public override PrestigeAmount? Prestige => _prestige;

        private readonly string[] metabolismAutobuyerKeys = [SymbioteAutobuyerAmount.KEY];
        private readonly string[] metabolismUpgradeKeys = [SymbioteAutobuyerUpgradeAmount.KEY, KEY];

        public MetabolismUpgradeAmount()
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
                Key = SymbioteAutobuyerUpgradeAmount.KEY,
                UpgradeLevel = 1
            };
        }

        public override ResourceList CalculateCost(GameStateContainer state)
        {
            return new(new Dictionary<string, ResourceAmount>()
            {
                { EntropyAmount.KEY, new EntropyAmount(-5000) }
            });
        }

        public override BigDouble GetMultiplier(GameStateContainer state)
        {
            if(Level <= 0)
            {
                return BigDouble.fromDouble(1);
            }
            int autobuyers = metabolismAutobuyerKeys.Count(a => state.AutoBuyers[a].AutobuyerCreated);
            int upgrades = metabolismUpgradeKeys.Sum(u => state.Upgrades[u].Level);
            return BigDouble.fromDouble(1) + BigDouble.fromDouble(autobuyers + upgrades) * BigDouble.fromBigDouble(.25);
        }
    }
}
