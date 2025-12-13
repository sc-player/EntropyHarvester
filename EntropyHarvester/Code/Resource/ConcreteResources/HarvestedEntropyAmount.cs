using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Resource.ConcreteResources;

[method: JsonConstructor]
public class HarvestedEntropyAmount(BigDouble amount = default) : ResourceAmount(amount)
{
    public const string KEY = "HarvestedEntropy";
    public override string Name => KEY;
    protected override string DisplayNamePlural => Name;
    public override string Key => KEY;
    public override double DecimalPlaces => 2;
    public override string Description => "Harvested Entropy";
    public override bool IsVisible => false;

    public override void CalculateResourceGain(GameStateContainer state, double dt)
    {
        
    }

    protected override ResourceList CalculateResourceBought(GameStateContainer state)
    {
        throw new NotImplementedException();
    }

    public override ResourceList CalculateCost(GameStateContainer state)
    {
        throw new NotImplementedException();
    }
}
