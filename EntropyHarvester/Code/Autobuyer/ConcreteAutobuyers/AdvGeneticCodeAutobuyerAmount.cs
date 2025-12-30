using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;

public class AdvGeneticCodeAutobuyerAmount : AutobuyerAmount
{
    public const string KEY = "Advanced Genetic Code Automation";
    public override string Name => KEY;
    public override string Description => "Autobuy Advanced Genetic Code";
    public override string Key => KEY;

    private GameAmount? _amountToBuy;
    [JsonIgnore]
    public override GameAmount AmountToBuy => _amountToBuy ?? throw new ArgumentNullException(nameof(_amountToBuy));

    private PrestigeAmount? _prestige;
    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state)
    {
        _amountToBuy = state.GetGameAmountByKey(AdvGeneticCodeUpgradeAmount.KEY);
        _prestige = state.Prestiges[ComplexLifePrestige.KEY];
    }

    public override ResourceList CalculateCost(GameStateContainer state) => AutobuyerCreated ?
        state.Upgrades[AdvGeneticCodeUpgradeAmount.KEY].CalculateCost(state) :
        new(new Dictionary<string, ResourceAmount>()
        {
            { PollinationAmount.KEY, new PollinationAmount(-2500) }
        });

    public override BigDouble CalculateRate(GameStateContainer state) => BigDouble.fromDouble(.1);
}
