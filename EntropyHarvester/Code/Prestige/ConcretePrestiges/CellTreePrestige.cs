using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;

namespace EntropyHarvester.Code.Prestige.ConcretePrestiges
{
    public class CellTreePrestige : PrestigeAmount
    {
        public static string KEY => "Cell Tree";
        public override string Key => KEY;
        public override string Name => "Protean Life";
        public override string Description => "The Origin of Life Started Slowly";

        public override ResourceList CalculateCost(GameStateContainer state)
        {
            throw new NotImplementedException();
        }

        public override ResourceList GetPrestigeAmount(GameStateContainer state) 
        {
            return new(new Dictionary<string, ResourceAmount>()
            {
                { EntropyAmount.KEY, new EntropyAmount(10) },
                { SymbioteAmount.KEY, new SymbioteAmount(state.Upgrades[PreviousGenerationsUpgradeAmount.KEY].Level >= 1 ? 10 : 0) }
            });
        }

        public override UpgradeTemplate.UpgradeState GetUpgradeBGState(GameStateContainer state)
        {
            throw new NotImplementedException();
        }
    }
}
