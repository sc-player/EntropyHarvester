using EntropyHarvester.Code.Events;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.Code.Upgrade;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.lib.BreakEternity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers
{
    internal class SymbioteAutobuyerAmount : AutobuyerAmount
    {
        public const string KEY = "Self Replicating Genetic Code";
        public override string Name => KEY;
        public override string Description => "Autobuy Symbiotes";
        public override string Key => KEY;

        private GameAmount _amountToBuy = new SymbioteAmount();
        [JsonIgnore]
        public override GameAmount AmountToBuy => _amountToBuy;

        private PrestigeAmount _prestige = new CellTreePrestige();
        [JsonIgnore]
        public override PrestigeAmount? Prestige => _prestige;

        public override void InitGameState(GameStateContainer state)
        {
            _amountToBuy = state.GetGameAmountByKey(SymbioteAmount.KEY);
            _prestige = state.Prestiges[CellTreePrestige.KEY];
        }

        public override UpgradeEnabledEvent GetEnableEvent()
        {
            return new UpgradeEnabledEvent()
            {
                ResourceTrigger = new ResourceList(new Dictionary<string, ResourceAmount>()
                {
                    { EntropyAmount.KEY, new EntropyAmount(100) }
                })
            };
        }

        public override ResourceList CalculateCost(GameStateContainer state)
        {
            return new(new Dictionary<string, ResourceAmount>()
            {
                { EntropyAmount.KEY, new EntropyAmount(-500) }
            });
        }

        public override BigDouble CalculateRate(GameStateContainer state)
        {
            return BigDouble.fromDouble(1) / state.Upgrades[SymbioteAutobuyerUpgradeAmount.KEY].GetMultiplier(state);
        }
    }
}
