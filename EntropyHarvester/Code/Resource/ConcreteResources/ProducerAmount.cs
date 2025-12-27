using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Upgrade;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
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
    private BigDouble _lastCurrentAvailableCalc = BigDouble.dZero;
    private BigDouble LastCurrentAvailable => _lastCurrentAvailableCalc.max(1);

    public override ResourceList CalculateCost(GameStateContainer state) => 
        state.Upgrades[SeedingUpgradeAmount.KEY].Level > 0
            ? new(new Dictionary<string, ResourceAmount>()
            {
                { PollinationAmount.KEY, new PollinationAmount(GetCurrentAvailToBuy(state).times(-500)) }
            })
            : new(new Dictionary<string, ResourceAmount>()
            {
                { SymbioteAmount.KEY, new SymbioteAmount(BigDouble.fromDouble(-1e6) * BigDouble.fromDouble(10).pow(Amount)) }
            });

    protected override ResourceList CalculateResourceBought(GameStateContainer state)
    {
        UpgradeAmount seedingEfficiency = state.Upgrades[SeedingEfficiencyUpgradeAmount.KEY];
        return new(new Dictionary<string, ResourceAmount>()
        {
            { Key, new ProducerAmount(LastCurrentAvailable
                .plus(LastCurrentAvailable
                    .div(seedingEfficiency.GetMultiplier(state))
                    .floor())) }
        });
    }

    private BigDouble GetCurrentAvailToBuy(GameStateContainer state)
    {
        _lastCurrentAvailableCalc = state.Upgrades[SeedingUpgradeAmount.KEY].Level > 0 ?
            state.Resources[PollinationAmount.KEY].Amount.div(500).floor() :
            BigDouble.dOne;
        return LastCurrentAvailable;
    }
}
