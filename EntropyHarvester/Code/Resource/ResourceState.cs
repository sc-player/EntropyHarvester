using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Interface;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Resource.ConcreteResources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EntropyHarvester.Code.Resource
{
    [method: JsonConstructor]
    public class ResourceState(Dictionary<string, ResourceAmount>? ItemsSerialize = null) : GameState<ResourceAmount>(ItemsSerialize), ITickable
    {
        [JsonIgnore]
        public override Dictionary<string, ResourceAmount> BASE_ITEMS => new()
        {
            { EntropyAmount.KEY, new EntropyAmount(10) },
            { SymbioteAmount.KEY, new SymbioteAmount() },
        };

        public ResourceList ToResourceList() => new (Items);

        public string Display() => ToResourceList().Display();

        public void Tick(GameStateContainer state, double dt)
        {
            foreach (ResourceAmount resource in List())
            {
                resource.CalculateResourceGain(state, dt);
                resource.CheckAmountEvents();
            }
        }

        public void ChangeAmount(ResourceList amounts)
        {
            foreach(ResourceAmount r in amounts)
            {
                Items[r.Key].ChangeAmount(r.Amount);
            }
        }

        public bool CanSpendResources(ResourceList cost)
        {
            return !cost.Any(c => c.Amount.abs() > Items[c.Key].Amount);
        }

        internal void SetAmount(ResourceList prestigeAmount)
        {
            foreach (ResourceAmount r in prestigeAmount)
            {
                Items[r.Key].Set(r.Amount);
            }
        }
    }
}
