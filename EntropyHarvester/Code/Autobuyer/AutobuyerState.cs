using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Interface;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Autobuyer;

[method: JsonConstructor]
[JsonObject]
public partial class AutobuyerState(Dictionary<string, AutobuyerAmount>? ItemsSerialize = null) : GameState<AutobuyerAmount>(ItemsSerialize), ITickable
{
    [JsonIgnore]
    public override Dictionary<string, AutobuyerAmount> BASE_ITEMS => new ()
    {
        { SymbioteAutobuyerAmount.KEY, new SymbioteAutobuyerAmount() },
        { BiologicalMembraneAutobuyerAmount.KEY, new BiologicalMembraneAutobuyerAmount() },
        { GeneticDriftAutobuyerAmount.KEY, new GeneticDriftAutobuyerAmount() },
        { NutrientAbsorptionAutobuyerAmount.KEY, new NutrientAbsorptionAutobuyerAmount() },
        { AdvGeneticCodeAutobuyerAmount.KEY, new AdvGeneticCodeAutobuyerAmount() }
    };

    public void Tick(GameStateContainer state, double dt)
    {
        foreach(AutobuyerAmount amount in this)
        {
            amount.AutoBuy(state, dt);
        }
    }

    public void ResetAllAutoBuyers(GameStateContainer state)
    {
        foreach(AutobuyerAmount amt in this)
        {
            amt.TimeSinceLastBought = amt.CalculateRate(state);
        }
    }
}
