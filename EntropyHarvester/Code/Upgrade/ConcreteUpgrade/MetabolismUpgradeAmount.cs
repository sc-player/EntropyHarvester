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

    public override BigDouble GetMultiplier(GameStateContainer state)
    {
        if(Level <= 0)
        {
            return BigDouble.fromDouble(1);
        }
        IEnumerable<string> metabolismAutoBuyerKeys = state.AutoBuyers.Select(x => x.Key);
        IEnumerable<string> metabolismUpgradeKeys = state.Upgrades.Select(x => x.Key);
        int autobuyers = metabolismAutoBuyerKeys.Count(a => state.AutoBuyers[a].AutobuyerCreated);
        int upgrades = metabolismUpgradeKeys.Sum(u => state.Upgrades[u].Level);
        return BigDouble.fromDouble(1) + BigDouble.fromDouble(autobuyers + upgrades) * BigDouble.fromBigDouble(.25);
    }
}
