using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade.ConcreteUpgrade;

public class PreviousGenerationsUpgradeAmount : UpgradeAmount
{
    public const string KEY = "Previous Generations";
    public override string Name => KEY;
    public override string Key => KEY;
    public override string Description => "Start with symbiotes";

    private PrestigeAmount? _prestige;

    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state) => _prestige = state.Prestiges[CellTreePrestige.KEY];

    public override BigDouble GetMaxLevel(GameStateContainer state) => BigDouble.fromDouble(1);

    public override ResourceList CalculateCost(GameStateContainer state) => 
        new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(BigDouble.fromDouble(3e6)) }
        });

    public override BigDouble GetMultiplier(GameStateContainer state) => BigDouble.fromDouble(10) * (BigDouble.dOne + ( 
        state.Upgrades[GeneticArmsRaceUpgradeAmount.KEY].IsMaxLevel(state) ?
            state.Resources[HarvestedEntropyAmount.KEY].Amount.log(BigDouble.fromDouble(5)) * BigDouble.fromBigDouble(10) : BigDouble.dZero));

    public override bool ButtonClicked(GameStateContainer state)
    {
        if (base.ButtonClicked(state))
        {
            state.Resources[SymbioteAmount.KEY].Add(GetMultiplier(state));
            return true;
        }
        return false;
    }
}
