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
    public override double DecimalPlaces => 0;
    public override string Description => KEY;
    public override bool IsVisible { get; set; } = false;

    private BigDouble _extra;

    public override void CalculateResourceGain(GameStateContainer state, double dt)
    {
        Amount += state.Upgrades[PollinationUpgradeAmount.KEY].Level > 0 ?
            state.Resources[ProducerAmount.KEY].Amount.div(100).times(dt) :
            BigDouble.dZero;

        BigDouble cap = BigDouble.fromDouble(50) + 
            state.Upgrades[FloralAttractionUpgradeAmount.KEY].GetMultiplier(state);

        if (Amount > cap)
        {
            _extra += Amount - cap;
            Amount = cap;
            if (state.Upgrades[FloralSymbiosisUpgradeAmount.KEY].Level > 0 && _extra.floor() > 0)
            {
                state.Resources[ProducerAmount.KEY].Add(_extra.floor());
                _extra -= _extra.floor();
            }
        }
    }

    protected override ResourceList CalculateResourceBought(GameStateContainer state) => throw new NotImplementedException();

    public override ResourceList CalculateCost(GameStateContainer state) => throw new NotImplementedException();
}
