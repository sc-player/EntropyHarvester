using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade.ConcreteUpgrade;

public class GeneticArmsRaceUpgradeAmount : UpgradeAmount
{
    public const string KEY = "Genetic Arms Race";
    public override string Name => KEY;
    public override string Key => KEY;
    public override string Description => "Lifetime entropy improves Previous Generations";

    private PrestigeAmount? _prestige;
    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state) => 
        _prestige = state.Prestiges[ComplexLifePrestige.KEY];

    public override BigDouble GetMaxLevel(GameStateContainer state) => BigDouble.fromDouble(1);

    public override ResourceList CalculateCost(GameStateContainer state) => new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(BigDouble.fromDouble(1e20)) }
        });

    public override BigDouble GetMultiplier(GameStateContainer state) => BigDouble.dOne + (Level > 0 ? 
        state.Resources[HarvestedEntropyAmount.KEY].Amount.log(BigDouble.fromDouble(5)) * BigDouble.fromBigDouble(10) : 
        BigDouble.dZero);
}
