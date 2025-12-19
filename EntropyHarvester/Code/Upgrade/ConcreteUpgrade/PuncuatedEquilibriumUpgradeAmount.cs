using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade.ConcreteUpgrade;

public class PuncuatedEquilibriumUpgradeAmount : UpgradeAmount
{
    public const string KEY = "Punctuated Equilibrium";
    public override string Name => KEY;
    public override string Key => KEY;
    public override string Description => "Increase Level Caps";

    private PrestigeAmount? _prestige;
    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state) => _prestige = state.Prestiges[CellTreePrestige.KEY];

    public override BigDouble GetMaxLevel(GameStateContainer state) => BigDouble.fromDouble(1);

    public override ResourceList CalculateCost(GameStateContainer state) => 
        new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(BigDouble.fromDouble(1e33)) }
        });

    public override BigDouble GetMultiplier(GameStateContainer state) => BigDouble.fromDouble(Level > 0 ? 2 : 1);

    public override bool ButtonClicked(GameStateContainer state)
    {
        if (base.ButtonClicked(state))
        {
            state.Prestiges[ComplexLifePrestige.KEY].IsVisible = true;
            return true;
        }
        return false;
    }
}
