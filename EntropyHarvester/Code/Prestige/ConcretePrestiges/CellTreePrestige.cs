using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.Code.Upgrade;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;

namespace EntropyHarvester.Code.Prestige.ConcretePrestiges;

public class CellTreePrestige : PrestigeAmount
{
    public override UpgradeTemplateModel GetUpgrades(GameStateContainer state, PrestigeTemplateModel prestige) => 
        new(state.GetGameAmountByKey(SymbioteAmount.KEY), state, prestige)
        {
            ChildNode = new(state.GetGameAmountByKey(SymbioteAutobuyerAmount.KEY), state, prestige)
            {
                ChildNode = new(state.GetGameAmountByKey(BiologicalMembraneUpgradeAmount.KEY), state, prestige)
                {
                    ChildNode = new(state.GetGameAmountByKey(MetabolismUpgradeAmount.KEY), state, prestige)
                    {
                        ChildNode = new(state.GetGameAmountByKey(SymbioteAutobuyerUpgradeAmount.KEY), state, prestige)
                        {
                            ChildNode = new(state.GetGameAmountByKey(GeneticDriftUpgradeAmount.KEY), state, prestige)
                            {
                                ChildNode = new(state.GetGameAmountByKey(PreviousGenerationsUpgradeAmount.KEY), state, prestige)
                                {
                                    ChildNode = new(state.GetGameAmountByKey(AdvGeneticCodeUpgradeAmount.KEY), state, prestige)
                                }
                            }
                        }
                    }
                }
            }
        };

    public static string KEY => "Cell Tree";
    public override string Key => KEY;
    public override string Name => "Protean Life";
    public override string Description => "The Origin of Life Started Slowly";
    
    public override string? NextPrestige => ComplexLifePrestige.KEY;

    public override void InitGameState(GameStateContainer state) => IsVisible = true;

    public override ResourceList GetPrestigeResources(GameStateContainer state)
    {
        UpgradeAmount prevGenerations = state.Upgrades[PreviousGenerationsUpgradeAmount.KEY];
        UpgradeAmount gradualism = state.Upgrades[GradualismUpgradeAmount.KEY];

        return gradualism.Level > 0 ? new(new Dictionary<string, ResourceAmount>()) : new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(10) },
            { SymbioteAmount.KEY, new SymbioteAmount(prevGenerations.Level >= 1 ? prevGenerations.GetMultiplier(state) : 0) }
        });
    }
}
