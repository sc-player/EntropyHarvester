using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade.ConcreteUpgrade;

public class AdvGeneticCodeUpgradeAmount : UpgradeAmount
{
    public const string KEY = "Advanced Genetic Code";
    public override string Name => KEY;
    public override string Key => KEY;
    public override string Description => "Gain extra symbiotes when buying";

    private PrestigeAmount? _prestige;
    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state) => _prestige = state.Prestiges[CellTreePrestige.KEY];

    public override BigDouble GetMaxLevel(GameStateContainer state) => 
        state.Upgrades[PuncuatedEquilibriumUpgradeAmount.KEY].GetMultiplier(state);

    public override ResourceList CalculateCost(GameStateContainer state) => 
        new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(GetSoftCap(BigDouble.fromDouble(1e7) * BigDouble.fromDouble(5e3).pow(Level))) }
        });

    public override BigDouble GetMultiplier(GameStateContainer state)
    {
        UpgradeAmount speciationUpgrade = state.Upgrades[SpeciationUpgradeAmount.KEY];
        UpgradeAmount ecologyUpgrade = state.Upgrades[EcologyUpgradeAmount.KEY];
        return (BigDouble.fromDouble(1.5) * 
            (speciationUpgrade.GetMultiplier(state)) *
            (ecologyUpgrade.GetMultiplier(state))).pow(Level);
    }

    public override bool ButtonClicked(GameStateContainer state)
    {
        if (base.ButtonClicked(state))
        {
            state.Prestiges[ComplexLifePrestige.KEY].IsVisible = true;
            return true;
        }
        return false;
    }
}
