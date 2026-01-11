using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;

public class SymbioteAutobuyerAmount : AutobuyerAmount
{
    public const string KEY = "Self Replicating Genetic Code";
    public override string Name => KEY;
    public override string Description => "Autobuy Symbiotes";
    public override string Key => KEY;

    private GameAmount? _amountToBuy;
    [JsonIgnore]
    public override GameAmount AmountToBuy => _amountToBuy ?? throw new ArgumentNullException(nameof(_amountToBuy));

    private PrestigeAmount? _prestige;
    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state)
    {
        _amountToBuy = state.GetGameAmountByKey(SymbioteAmount.KEY);
        _prestige = state.Prestiges[CellTreePrestige.KEY];
    }

    public override ResourceList CalculateCost(GameStateContainer state) => AutobuyerCreated ?
        state.Resources[SymbioteAmount.KEY].CalculateCost(state) :
        new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(-500) }
        });

    public override BigDouble CalculateRate(GameStateContainer state) => 
        BigDouble.fromDouble(1) / state.Upgrades[SymbioteAutobuyerUpgradeAmount.KEY].GetMultiplier(state);

    public override BigDouble GetBulkBuyAmount(GameStateContainer state)
    {
        BigDouble producer = state.Resources[ProducerAmount.KEY].Amount *
            state.Upgrades[SymbioteProducerUpgradeAmount.KEY].GetMultiplier(state) + BigDouble.dOne;
        return BigDouble.fromDouble(1) * producer * state.Upgrades[MitochondriaUpgradeAmount.KEY].GetMultiplier(state);
    }
}
