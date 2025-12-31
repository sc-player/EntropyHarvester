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
        state.Upgrades[PuncuatedEquilibriumUpgradeAmount.KEY].GetMultiplier(state);

    public override ResourceList CalculateCost(GameStateContainer state) => 
        new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(GetSoftCap(BigDouble.fromDouble(1e5) * BigDouble.fromDouble(1e3).pow(Level))) }
        });

    public override BigDouble GetMultiplier(GameStateContainer state)
    {
        BigDouble time = state.Prestiges[CellTreePrestige.KEY].TimeInPrestige;
        return time > 0 && Level > 0 ? 
            Level + (time / time.pow(BigDouble.dOne / (BigDouble.dOne + Level))).div(BigDouble.dTwo) : 
            BigDouble.dOne;
    }
}
