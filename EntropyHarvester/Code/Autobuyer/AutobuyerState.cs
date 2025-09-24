using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Interface;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.Code.Upgrade;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EntropyHarvester.Code.Autobuyer
{
    [method: JsonConstructor]
    public class AutobuyerState(Dictionary<string, AutobuyerAmount>? ItemsSerialize = null) : GameState<AutobuyerAmount>(ItemsSerialize), ITickable
    {
        [JsonIgnore]
        public override Dictionary<string, AutobuyerAmount> BASE_ITEMS => new ()
        {
            { SymbioteAutobuyerAmount.KEY, new SymbioteAutobuyerAmount() }
        };

        public void Tick(GameStateContainer state, double dt)
        {
            foreach(AutobuyerAmount amount in List().Where(u => u.AutobuyerCreated && u.AutobuyerEnabled))
            {
                amount.AutoBuy(state, dt);
            }
        }
    }
}
