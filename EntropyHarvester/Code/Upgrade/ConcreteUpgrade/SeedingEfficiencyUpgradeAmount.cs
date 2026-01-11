using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade.ConcreteUpgrade;

public class SeedingEfficiencyUpgradeAmount : UpgradeAmount
{
    public const string KEY = "Seeding Efficiency";
    public override string Name => KEY;
    public override string Key => KEY;
    public override string Description => "Increase bonus for seeding multiple producers at once.";

    private PrestigeAmount? _prestige;
    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state) => 
        _prestige = state.Prestiges[ComplexLifePrestige.KEY];

    public override BigDouble GetMaxLevel(GameStateContainer state) => BigDouble.dOne;

    public override ResourceList CalculateCost(GameStateContainer state) => 
        new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(BigDouble.fromDouble(1e80)) }
        });

    public override BigDouble GetMultiplier(GameStateContainer state) => BigDouble.fromDouble(Level > 0 ? 1.02 : 1.01);
}
