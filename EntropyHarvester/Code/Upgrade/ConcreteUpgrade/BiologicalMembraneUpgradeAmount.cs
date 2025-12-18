using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade.ConcreteUpgrade;

public class BiologicalMembraneUpgradeAmount : UpgradeAmount
{
    public const string KEY = "Biological Membrane";
    public override string Name => KEY;
    public override string Key => KEY;
    public override string Description => "Double Symbiote Entropy Production";

    private PrestigeAmount? _prestige;
    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state) => _prestige = state.Prestiges[CellTreePrestige.KEY];

    public override BigDouble GetMaxLevel(GameStateContainer state) =>
        state.Upgrades[PuncuatedEquilibriumUpgradeAmount.KEY].Level > 0 ?
            BigDouble.dInf :
            BigDouble.fromDouble(25);

    public override ResourceList CalculateCost(GameStateContainer state) => 
        new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(BigDouble.fromDouble(1e3)).Multiplier(BigDouble.fromDouble(10).pow(Level)) }
        });

    public override BigDouble GetMultiplier(GameStateContainer state) => Math.Pow(2, Level);
}
