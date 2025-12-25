using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade.ConcreteUpgrade;

public class SeedingUpgradeAmount : UpgradeAmount
{
    public const string KEY = "Seeding";
    public override string Name => KEY;
    public override string Key => KEY;
    public override string Description => "You can now convert pollination charges into producers.";

    private PrestigeAmount? _prestige;
    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state) => 
        _prestige = state.Prestiges[ComplexLifePrestige.KEY];

    public override BigDouble GetMaxLevel(GameStateContainer state) => BigDouble.dOne;

    public override ResourceList CalculateCost(GameStateContainer state) => 
        new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(BigDouble.fromDouble(1e45)) }
        });

    public override BigDouble GetMultiplier(GameStateContainer state) => BigDouble.dOne;
}
