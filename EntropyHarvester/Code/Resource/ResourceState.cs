using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Interface;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Resource.ConcreteResources;
using Newtonsoft.Json;


namespace EntropyHarvester.Code.Resource;

[method: JsonConstructor]
[JsonObject]
public partial class ResourceState(Dictionary<string, ResourceAmount>? ItemsSerialize = null) : GameState<ResourceAmount>(ItemsSerialize), ITickable
{
    [JsonIgnore]
    public override Dictionary<string, ResourceAmount> BASE_ITEMS => new()
    {
        { EntropyAmount.KEY, new EntropyAmount(10) },
        { HarvestedEntropyAmount.KEY, new HarvestedEntropyAmount() },
        { SymbioteAmount.KEY, new SymbioteAmount() },
        { ProducerAmount.KEY, new ProducerAmount() },
        { PollinationAmount.KEY, new PollinationAmount() },
    };

    public ResourceList ToResourceList() => new (Items);

    public string Display() => ToResourceList().Display(true);

    public void Tick(GameStateContainer state, double dt)
    {
        foreach (ResourceAmount resource in this)
        {
            resource.CalculateResourceGain(state, dt);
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

    public void SetAmount(ResourceList prestigeAmount, GameStateContainer state)
    {
        foreach (ResourceAmount r in prestigeAmount)
        {
            Items[r.Key].Set(r.Amount, state);
        }
    }
}
