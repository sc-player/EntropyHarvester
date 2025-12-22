using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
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
                }
            },
            LeftBranch = new(state.GetGameAmountByKey(ProducerAmount.KEY), state, prestige)
        };

    public static string KEY => "Complex Life";
    public override string Key => KEY;
    public override string Name => "Complex Life";
    public override string Description => "Multi-cellular life is in full swing";

    public override void InitGameState(GameStateContainer state)
    {
        PreviousPrestige = state.Prestiges[CellTreePrestige.KEY];
    }

    public override ResourceList CalculateCost(GameStateContainer state) => throw new NotImplementedException();

    public override List<string> GetPrestigeUpgrades(GameStateContainer state) => [
        SymbioteAutobuyerUpgradeAmount.KEY,
        MetabolismUpgradeAmount.KEY,
        BiologicalMembraneUpgradeAmount.KEY,
        GeneticDriftUpgradeAmount.KEY,
        PreviousGenerationsUpgradeAmount.KEY,
        AdvGeneticCodeUpgradeAmount.KEY,
    ];

    public override UpgradeTemplateModel.UpgradeState GetUpgradeBGState(GameStateContainer state) => throw new NotImplementedException();
}
