using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade.ConcreteUpgrade;

public class EpigeneticModificationUpgradeAmount : UpgradeAmount
{
    public const string KEY = "Epigenetic Modification";
    public override string Name => KEY;
    public override string Key => KEY;
    public override string Description => "Lifetime Entropy slightly increases Entropy gain";

    private PrestigeAmount? _prestige;
    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state) => 
        _prestige = state.Prestiges[ComplexLifePrestige.KEY];

    public override BigDouble GetMaxLevel(GameStateContainer state) =>
        state.Upgrades[PuncuatedEquilibriumUpgradeAmount.KEY].GetMultiplier(state);

    public override ResourceList CalculateCost(GameStateContainer state) => 
        new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(BigDouble.fromDouble(1e33).pow(Level + 1)) }
        });

    public override BigDouble GetMultiplier(GameStateContainer state)
    {
        ResourceAmount lifetimeEntropy = state.Resources[HarvestedEntropyAmount.KEY];
        return Level > 0 ? lifetimeEntropy.Amount.log10().log(BigDouble.dOne + BigDouble.dOne/Level) : BigDouble.dOne;
    }
}
