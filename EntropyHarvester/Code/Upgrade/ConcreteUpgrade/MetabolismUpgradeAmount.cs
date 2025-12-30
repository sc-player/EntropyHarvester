using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade.ConcreteUpgrade;

public class MetabolismUpgradeAmount : UpgradeAmount
{
    public const string KEY = "Metabolism";
    public override string Name => KEY;
    public override string Key => KEY;
    public override string Description => "Increase symbiote entropy production based on bought upgrades";

    private PrestigeAmount? _prestige;
    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state) => 
        _prestige = state.Prestiges[CellTreePrestige.KEY];

    public override BigDouble GetMaxLevel(GameStateContainer state)
    {
        return BigDouble.fromDouble(1);
    }

    public override ResourceList CalculateCost(GameStateContainer state) => 
        new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(-5000) }
        });

    public override BigDouble GetMultiplier(GameStateContainer state) => 
        Level > 0 ?
            BigDouble.fromDouble(1) + (state.AutoBuyers.Count(a => a.AutobuyerCreated) +
                    state.Upgrades.Select(u => u.Level).Sum()) *
                BigDouble.fromBigDouble(.25) :
            BigDouble.dOne;
}
