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
        { GeneticArmsRaceUpgradeAmount.KEY, new GeneticArmsRaceUpgradeAmount() },
        { EpigeneticModificationUpgradeAmount.KEY, new EpigeneticModificationUpgradeAmount() },
        { PuncuatedEquilibriumUpgradeAmount.KEY, new PuncuatedEquilibriumUpgradeAmount() },
        { SpeciationUpgradeAmount.KEY, new SpeciationUpgradeAmount() },
        { PollinationUpgradeAmount.KEY, new PollinationUpgradeAmount() },
        { FloralAttractionUpgradeAmount.KEY, new FloralAttractionUpgradeAmount() },
        { SeedingUpgradeAmount.KEY, new SeedingUpgradeAmount() },
        { PermanentGenerationsUpgradeAmount.KEY, new PermanentGenerationsUpgradeAmount() },
        { SeedingEfficiencyUpgradeAmount.KEY, new SeedingEfficiencyUpgradeAmount() },
        { EcologyUpgradeAmount.KEY, new EcologyUpgradeAmount() },
        { FloralSymbiosisUpgradeAmount.KEY, new FloralSymbiosisUpgradeAmount()  },
        { MitochondriaUpgradeAmount.KEY, new MitochondriaUpgradeAmount()  },
        { GradualismUpgradeAmount.KEY, new GradualismUpgradeAmount()  },
        { PolymorphismUpgradeAmount.KEY, new PolymorphismUpgradeAmount()  },
        { SymbioteProducerUpgradeAmount.KEY, new SymbioteProducerUpgradeAmount()  },
    };

    public void SetUpgrades(IEnumerable<string> upgradeKeys)
    {
        foreach(string key in upgradeKeys)
        {
            this[key].Level = 0;
        }
    }
}
