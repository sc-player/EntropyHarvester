using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade.ConcreteUpgrade;

public class SymbioteAutobuyerUpgradeAmount : UpgradeAmount
{
    public const string KEY = "Nutrient Absorption";
    public override string Name => KEY;
    public override string Key => KEY;
    public override string Description => "Double Symbiote Autobuy Speed";

    private PrestigeAmount? _prestige;
    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state) => _prestige = state.Prestiges[CellTreePrestige.KEY];

    public override BigDouble GetMaxLevel(GameStateContainer state) =>
        state.Upgrades[PuncuatedEquilibriumUpgradeAmount.KEY].GetMultiplier(state);

    public override ResourceList CalculateCost(GameStateContainer state) => 
        new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(GetSoftCap(BigDouble.fromDouble(1.5e4) * BigDouble.fromDouble(25).pow(Level))) }
        });

    public override BigDouble GetMultiplier(GameStateContainer state) => 
        BigDouble.fromDouble(2).plus(state.Upgrades[PollinationUpgradeAmount.KEY].GetMultiplier(state)).pow(Level);
}
