using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Upgrade;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Resource.ConcreteResources;

[method: JsonConstructor]
public class PollinationAmount(BigDouble amount = default) : ResourceAmount(amount)
{
    public const string KEY = "Pollination Charge";
    public override string Name => KEY;
    public override string Key => KEY;
    public override double DecimalPlaces => 0;
    public override string Description => KEY;
    public override bool IsVisible { get; set; } = false;

    private BigDouble _extra = 0;

    public override void CalculateResourceGain(GameStateContainer state, double dt)
    {
        if(state.Upgrades[PollinationUpgradeAmount.KEY].Level <= 0)
        {
            return;
        }

        Amount += state.Resources[ProducerAmount.KEY].Amount.times(dt) / 60;

        BigDouble cap = BigDouble.fromDouble(50) +
            state.Upgrades[FloralAttractionUpgradeAmount.KEY].GetMultiplier(state);

        if (Amount > cap)
        {
            if (state.Upgrades[FloralSymbiosisUpgradeAmount.KEY].Level > 0)
            {
                _extra += Amount - cap;
                if (_extra.floor() > 0)
                {
                    state.Resources[ProducerAmount.KEY].Add(_extra.pow(state.Upgrades[SeedingEfficiencyUpgradeAmount.KEY].GetMultiplier(state)).floor());
                    _extra -= _extra.floor();
                }
            }
            Amount = cap;
        }
    }

    protected override ResourceList CalculateResourceBought(GameStateContainer state) => throw new NotImplementedException();

    public override ResourceList CalculateCost(GameStateContainer state) => throw new NotImplementedException();
}
