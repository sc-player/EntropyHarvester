using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;

public class BiologicalMembraneAutobuyerAmount : AutobuyerAmount
{
    public const string KEY = "Membrane Automation";
    public override string Name => KEY;
    public override string Description => "Autobuy Biological Membrane";
    public override string Key => KEY;

    private GameAmount? _amountToBuy;
    [JsonIgnore]
    public override GameAmount AmountToBuy => _amountToBuy ?? throw new ArgumentNullException(nameof(_amountToBuy));

    private PrestigeAmount? _prestige;
    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state)
    {
        _amountToBuy = state.GetGameAmountByKey(BiologicalMembraneUpgradeAmount.KEY);
        _prestige = state.Prestiges[ComplexLifePrestige.KEY];
    }

    public override ResourceList CalculateCost(GameStateContainer state) => AutobuyerCreated ?
        state.Upgrades[BiologicalMembraneUpgradeAmount.KEY].CalculateCost(state) :
        new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(-1e150) }
        });

    public override BigDouble CalculateRate(GameStateContainer state) => BigDouble.fromDouble(.1);
}
