using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Resource.ConcreteResources;

[method: JsonConstructor]
public class ProducerAmount(BigDouble amount = default) : ResourceAmount(amount)
{
    public const string KEY = "Producer";
    public override string Name => KEY;
    protected override string DisplayNamePlural => Name + "s";
    public override string Key => KEY;
    public override double DecimalPlaces => 0;
    public override string Description => "";

    public override ResourceList CalculateCost(GameStateContainer state) =>
        new(new Dictionary<string, ResourceAmount>()
        {
            { SymbioteAmount.KEY, new SymbioteAmount(BigDouble.fromDouble(-1e6) * BigDouble.fromDouble(10).pow(Amount)) }
        });
    
    protected override ResourceList CalculateResourceBought(GameStateContainer state) => 
        new(new Dictionary<string, ResourceAmount>()
        {
            { Key, new ProducerAmount(BigDouble.dOne) }
        });
}
