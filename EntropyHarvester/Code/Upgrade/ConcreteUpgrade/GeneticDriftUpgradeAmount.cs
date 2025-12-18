using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade.ConcreteUpgrade;

public class GeneticDriftUpgradeAmount : UpgradeAmount
{
    public const string KEY = "Genetic Drift";
    public override string Name => KEY;
    public override string Key => KEY;
    public override string Description => "Increase Entropy Gain Based on time since last cell tree reset";

    private PrestigeAmount? _prestige;
    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state) => 
        _prestige = state.Prestiges[CellTreePrestige.KEY];

    public override BigDouble GetMaxLevel(GameStateContainer state) =>
        state.Upgrades[PuncuatedEquilibriumUpgradeAmount.KEY].Level > 0 ?
            BigDouble.dInf :
            BigDouble.fromDouble(25);

    public override ResourceList CalculateCost(GameStateContainer state) => 
        new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(BigDouble.fromDouble(1e5)).Multiplier(BigDouble.fromDouble(1e3).pow(Level)) }
        });

    public override BigDouble GetMultiplier(GameStateContainer state)
    {
        BigDouble time = state.Prestiges[CellTreePrestige.KEY].TimeInPrestige;
        return time > 0 || Level <= 0 ? BigDouble.fromDouble(1) + (time / time.pow(BigDouble.fromDouble(1) / (BigDouble.fromDouble(1) + Level))).div(BigDouble.fromDouble(10)) : BigDouble.fromDouble(1);
    }
}
