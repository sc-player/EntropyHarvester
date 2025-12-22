using EntropyHarvester.lib.BreakEternity;
using System.Collections;

namespace EntropyHarvester.Code.Resource;

public partial class ResourceList(Dictionary<string, ResourceAmount> resources) : IEnumerable<ResourceAmount>
{
    private Dictionary<string, ResourceAmount> Resources { get; set; } = resources;
    public Dictionary<string, ResourceAmount> GetResources => Resources;

    public ResourceList(ResourceList old) : this(old.Resources) {}

    public string Display(bool checkVisibility = false) => string.Join(", ", Resources.Values
        .Where(r => (r.IsVisible || !checkVisibility) && r.Amount != BigDouble.dZero)
        .Select(r => r.Display()));

    public ResourceAmount this[string key] => Resources.TryGetValue(key, out ResourceAmount? value) ? value : ResourceAmount.GetNewResourceAmountByKey(key, 0);

    public IEnumerator<ResourceAmount> GetEnumerator() => Resources.Values.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)Resources.Values).GetEnumerator();

    public ResourceList Add(ResourceList amt)
    {
        foreach (ResourceAmount r in amt)
        {
            if(Resources.TryGetValue(r.Key, out ResourceAmount? value))
            {
                value.Add(r.Amount);
            }
            else
            {
                Resources[r.Key] = r;
            }
        }
        return this;
    }

    public ResourceList Multiplier(BigDouble factor)
    {
        foreach(ResourceAmount r in Resources.Values)
        {
            r.Multiplier(factor);
        }
        return this;
    }

    public BigDouble MinTimesAffordable(ResourceList singleCost) => 
        this.Where(a => singleCost[a.Key] is not null && singleCost[a.Key].Amount != 0)
            .Select(a => a.Amount.div(singleCost[a.Key].Amount)
            .floor())
            .Min()
            .abs();
}
