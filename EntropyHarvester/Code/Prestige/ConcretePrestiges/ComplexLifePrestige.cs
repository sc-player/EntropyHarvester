using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.Code.Upgrade;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;

namespace EntropyHarvester.Code.Prestige.ConcretePrestiges;

public class ComplexLifePrestige : PrestigeAmount
{
    public override UpgradeTemplateModel GetUpgrades(GameStateContainer state, PrestigeTemplateModel prestige) =>
        new(state.GetGameAmountByKey(PunnetSquareUpgradeAmount.KEY), state, prestige) 
        {
            ChildNode = new(state.GetGameAmountByKey(GeneticArmsRaceUpgradeAmount.KEY), state, prestige)
            {
                ChildNode = new(state.GetGameAmountByKey(EpigeneticModificationUpgradeAmount.KEY), state, prestige)
                {
                    ChildNode = new(state.GetGameAmountByKey(PuncuatedEquilibriumUpgradeAmount.KEY), state, prestige)
                    {
                        ChildNode = new(state.GetGameAmountByKey(PermanentGenerationsUpgradeAmount.KEY), state, prestige) 
                        {
                            ChildNode = new(state.GetGameAmountByKey(BiologicalMembraneAutobuyerAmount.KEY), state, prestige)
                            {
                                ChildNode = new(state.GetGameAmountByKey(GeneticDriftAutobuyerAmount.KEY), state, prestige) 
                                { 
                                    ChildNode = new(state.GetGameAmountByKey(GradualismUpgradeAmount.KEY), state, prestige)
                                }
                            },
                        }
                    }
                }
            },
            LeftBranch = new(state.GetGameAmountByKey(ProducerAmount.KEY), state, prestige)
            {
                ChildNode = new(state.GetGameAmountByKey(PollinationUpgradeAmount.KEY), state, prestige)
                {
                    ChildNode = new(state.GetGameAmountByKey(FloralAttractionUpgradeAmount.KEY), state, prestige)
                    {
                        ChildNode = new(state.GetGameAmountByKey(SeedingEfficiencyUpgradeAmount.KEY), state, prestige)
                        {
                            ChildNode = new(state.GetGameAmountByKey(FloralSymbiosisUpgradeAmount.KEY), state, prestige)
                            {
                                ChildNode = new(state.GetGameAmountByKey(MitochondriaUpgradeAmount.KEY), state, prestige)
                                {
                                    ChildNode = new(state.GetGameAmountByKey(PolymorphismUpgradeAmount.KEY), state, prestige)
                                    {
                                        ChildNode = new(state.GetGameAmountByKey(SymbioteProducerUpgradeAmount.KEY), state, prestige)
                                    }
                                }
                            }
                        },
                        LeftBranch = new(state.GetGameAmountByKey(SeedingUpgradeAmount.KEY), state, prestige)
                        {
                            ChildNode = new(state.GetGameAmountByKey(EcologyUpgradeAmount.KEY), state, prestige) 
                            { 
                                ChildNode = new(state.GetGameAmountByKey(NutrientAbsorptionAutobuyerAmount.KEY), state, prestige)
                                {
                                    ChildNode = new(state.GetGameAmountByKey(AdvGeneticCodeAutobuyerAmount.KEY), state, prestige)
                                }
                            }
                        }
                    }
                }
            }
        };

    public static string KEY => "Complex Life";
    public override string Key => KEY;
    public override string Name => "Complex Life";
    public override string Description => "Multi-cellular life is in full swing";

    public override ResourceList GetPrestigeResources(GameStateContainer state)
    {
        UpgradeAmount amt = state.Upgrades[PreviousGenerationsUpgradeAmount.KEY];
        return new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(10) },
            { SymbioteAmount.KEY, new SymbioteAmount(amt.Level >= 1 ? amt.GetMultiplier(state) : 0) },
            { PollinationAmount.KEY, new PollinationAmount() }
        });
    }

    public override List<string> GetPrestigeUpgrades(GameStateContainer state)
    {
        List<string> res = [
            SymbioteAutobuyerUpgradeAmount.KEY,
            BiologicalMembraneUpgradeAmount.KEY,
            GeneticDriftUpgradeAmount.KEY,
            AdvGeneticCodeUpgradeAmount.KEY,
        ];

        if (state.Upgrades[PermanentGenerationsUpgradeAmount.KEY].Level <= 0)
        {
            res.Add(PreviousGenerationsUpgradeAmount.KEY);
            res.Add(MetabolismUpgradeAmount.KEY);
        }
        return res;
    }
}
