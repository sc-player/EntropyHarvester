using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade;

[method: JsonConstructor]
[JsonObject]
public partial class UpgradeState(Dictionary<string, UpgradeAmount>? ItemsSerialize = null) : GameState<UpgradeAmount>(ItemsSerialize)
{
    [JsonIgnore]
    public override Dictionary<string, UpgradeAmount> BASE_ITEMS => new()
    {
        { SymbioteAutobuyerUpgradeAmount.KEY, new SymbioteAutobuyerUpgradeAmount() },
        { MetabolismUpgradeAmount.KEY, new MetabolismUpgradeAmount() },
        { BiologicalMembraneUpgradeAmount.KEY, new BiologicalMembraneUpgradeAmount() },
        { GeneticDriftUpgradeAmount.KEY, new GeneticDriftUpgradeAmount() },
        { PreviousGenerationsUpgradeAmount.KEY, new PreviousGenerationsUpgradeAmount() },
        { AdvGeneticCodeUpgradeAmount.KEY, new AdvGeneticCodeUpgradeAmount() },
        { PunnetSquareUpgradeAmount.KEY, new PunnetSquareUpgradeAmount() },
        { GeneticArmsRaceUgradeAmount.KEY, new GeneticArmsRaceUgradeAmount() },
        { EpigeneticModificationUpgradeAmount.KEY, new EpigeneticModificationUpgradeAmount() },
        { PuncuatedEquilibriumUpgradeAmount.KEY, new PuncuatedEquilibriumUpgradeAmount() },
    };
}
