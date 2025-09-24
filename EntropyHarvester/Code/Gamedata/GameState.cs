using EntropyHarvester.Code.Autobuyer;
using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Interface;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.Code.Upgrade;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EntropyHarvester.Code.Gamedata
{
    [method: JsonConstructor]
    public abstract class GameState<TAmount>(Dictionary<string, TAmount>? items) where TAmount : GameAmount
    {
        [JsonInclude]
        public Dictionary<string, TAmount> ItemsSerialize => Items;
        protected Dictionary<string, TAmount> Items { get; set; } = items ?? [];
        public TAmount this[string key] => Items[key];
        public virtual List<TAmount> List() => [.. Items.Values];

        public abstract Dictionary<string, TAmount> BASE_ITEMS { get; }

        public void Initialize()
        {
            foreach(TAmount amount in BASE_ITEMS.Values)
            {
                if(!Items.ContainsKey(amount.Key))
                {
                    Items[amount.Key] = amount;
                }
            }
        }
    }
}
