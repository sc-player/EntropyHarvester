using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;
using EntropyHarvester.Pages.Models.ReusableControls;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Prestige.ConcretePrestiges;

public class CellTreePrestige : PrestigeAmount
{
    public override UpgradeTemplateModel GetUpgrades(GameStateContainer state, PrestigeTemplateModel prestige)
    {
        UpgradeTemplateModel root = new(state.GetGameAmountByKey(SymbioteAmount.KEY), state, prestige);
            root.Add(new (state.GetGameAmountByKey(SymbioteAutobuyerAmount.KEY), state, prestige))
                .Add(new (state.GetGameAmountByKey(SymbioteAutobuyerUpgradeAmount.KEY), state, prestige))
                    .Add(new (state.GetGameAmountByKey(MetabolismUpgradeAmount.KEY), state, prestige))
                        .Add(new (state.GetGameAmountByKey(BiologicalMembraneUpgradeAmount.KEY), state, prestige))
                            .Add(new (state.GetGameAmountByKey(GeneticDriftUpgradeAmount.KEY), state, prestige))
                                .Add(new (state.GetGameAmountByKey(PreviousGenerationsUpgradeAmount.KEY), state, prestige))
                                    .Add(new (state.GetGameAmountByKey(AdvGeneticCodeUpgradeAmount.KEY), state, prestige))
                                        .Add(new (state.GetGameAmountByKey(PunnetSquareUpgradeAmount.KEY), state, prestige));
        return root;
    }

    public static string KEY => "Cell Tree";
    public override string Key => KEY;
    public override string Name => "Protean Life";
    public override string Description => "The Origin of Life Started Slowly";

    public override ResourceList CalculateCost(GameStateContainer state) => throw new NotImplementedException();

    public override ResourceList GetPrestigeAmount(GameStateContainer state) => new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(10) },
            { SymbioteAmount.KEY, new SymbioteAmount(state.Upgrades[PreviousGenerationsUpgradeAmount.KEY].Level >= 1 ? 10 : 0) }
        });

    public override UpgradeTemplateModel.UpgradeState GetUpgradeBGState(GameStateContainer state) => throw new NotImplementedException();
}
