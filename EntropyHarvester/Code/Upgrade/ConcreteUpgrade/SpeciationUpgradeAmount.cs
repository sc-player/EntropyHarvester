using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade.ConcreteUpgrade;

public class SpeciationUpgradeAmount : UpgradeAmount
{
    public const string KEY = "Speciation";
    public override string Name => KEY;
    public override string Key => KEY;
    public override string Description => "Genetic drift improves Advanced Genetic Code";

    private PrestigeAmount? _prestige;
    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state) => 
        _prestige = state.Prestiges[ComplexLifePrestige.KEY];

    public override BigDouble GetMaxLevel(GameStateContainer state) => BigDouble.fromDouble(1);

    public override ResourceList CalculateCost(GameStateContainer state) => new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(BigDouble.fromDouble(1e50)) }
        });

    public override BigDouble GetMultiplier(GameStateContainer state)
    {
        UpgradeAmount geneticDriftUpgrade = state.Upgrades[GeneticDriftUpgradeAmount.KEY];
        return BigDouble.dOne + (Level > 0 ? geneticDriftUpgrade.GetMultiplier(state).log2() : BigDouble.dZero);
    }
}
