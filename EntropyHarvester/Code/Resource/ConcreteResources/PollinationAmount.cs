using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Resource.ConcreteResources;

[method: JsonConstructor]
public class PollinationAmount(BigDouble amount = default) : ResourceAmount(amount)
{
    public const string KEY = "Pollination Charge";
    public override string Name => KEY;
    protected override string DisplayNamePlural => Name;
    public override string Key => KEY;
    public override double DecimalPlaces => 2;
    public override string Description => KEY;
    public override bool IsVisible { get; set; } = false;

    public override void CalculateResourceGain(GameStateContainer state, double dt)
    {
        Amount += state.Upgrades[PollinationUpgradeAmount.KEY].Level > 0 ?
            state.Resources[ProducerAmount.KEY].Amount.times(dt) :
            BigDouble.dZero;

        BigDouble cap = BigDouble.fromDouble(5000) + 
            state.Upgrades[FloralAttractionUpgradeAmount.KEY].GetMultiplier(state) * BigDouble.fromDouble(100);

        if (Amount >= cap)
        {
            Amount = cap;
        }
    }

    protected override ResourceList CalculateResourceBought(GameStateContainer state) => throw new NotImplementedException();

    public override ResourceList CalculateCost(GameStateContainer state) => throw new NotImplementedException();
}
