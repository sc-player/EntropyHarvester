using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade.ConcreteUpgrade;

public class MitochondriaUpgradeAmount : UpgradeAmount
{
    public const string KEY = "Mitochondria";
    public override string Name => KEY;
    public override string Key => KEY;
    public override string Description => "Metabolism affects producers";

    private PrestigeAmount? _prestige;
    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state) => 
        _prestige = state.Prestiges[ComplexLifePrestige.KEY];

    public override BigDouble GetMaxLevel(GameStateContainer state)
    {
        return BigDouble.fromDouble(1);
    }

    public override ResourceList CalculateCost(GameStateContainer state) => 
        new(new Dictionary<string, ResourceAmount>()
        {
            { PollinationAmount.KEY, new PollinationAmount(-500) }
        });

    public override BigDouble GetMultiplier(GameStateContainer state) => 
        Level > 0 ? 
            state.Upgrades[MetabolismUpgradeAmount.KEY].GetMultiplier(state) : 
            BigDouble.dOne;
}
