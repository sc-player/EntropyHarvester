using EntropyHarvester.Code.Resource.ConcreteResources;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EntropyHarvester.Code.Resource
{
    public class ResourceList(Dictionary<string, ResourceAmount> resources) : IEnumerable<ResourceAmount>
    {
        private Dictionary<string, ResourceAmount> Resources { get; set; } = resources;
        public Dictionary<string, ResourceAmount> GetResources => Resources;

        public ResourceList(ResourceList old) : this(old.Resources) {}

        public string Display() => string.Join(", ", Resources.Values.Select(r => r.Display()).Where(r => !string.IsNullOrWhiteSpace(r)));

        public void ApplyAmountChange(Dictionary<string, ResourceAmount> items)
        {
            foreach(ResourceAmount r in items.Values)
            {
                if (Resources.TryGetValue(r.Key, out ResourceAmount? amount))
                {
                    amount.ChangeAmount(r.Amount);
                }
                else
                {
                    Resources.Add(r.Key, r);
                }
            }
        }

        public ResourceAmount this[string key] => Resources.TryGetValue(key, out ResourceAmount? value) ? value : ResourceAmount.GetNewResourceAmountByKey(key, 0);

        public IEnumerator<ResourceAmount> GetEnumerator() => Resources.Values.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)Resources.Values).GetEnumerator();
    }
}
